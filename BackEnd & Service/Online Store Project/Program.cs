using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Online_Store_Buisness_Tire.Services;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using Serilog;
using Microsoft.OpenApi.Models;
using Online_Store_DataAccess_Tire.DataAccessClass;


var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 🌟 إعداد Serilog لحفظ اللوج في ملفات
// ==========================================
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .MinimumLevel.Information() // سيسجل الـ Info و Warning و Error
        .WriteTo.Console() // للإبقاء على ظهور اللوج في الشاشة السوداء أيضاً
        .WriteTo.File(
            path: "Logs/SecurityLog-.txt", // مسار واسم الملف
            rollingInterval: RollingInterval.Day, // 🔥 اختراع رهيب: ينشئ ملف جديد لكل يوم تلقائياً!
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}" // شكل النص داخل الملف
        );
});



var secretKey = builder.Configuration["JWT_SECRET_KEY"];

if (string.IsNullOrWhiteSpace(secretKey))
{
    throw new Exception("JWT secret key is not configured.");
}

builder.Services.Scan(scan => scan
    // 1. تسجيل طبقة الـ Data Access (يتعرف على IUserData عبر clsUserData)
    .FromAssemblyOf<clsProductData>()
    .AddClasses(classes => classes.Where(t => t.Name.EndsWith("Data")))
    .AsImplementedInterfaces()
    .WithScopedLifetime()

    // 2. تسجيل طبقة الـ Business Services (يتعرف على IUserService عبر UserService)
    .FromAssemblyOf<UserService>() // تأكد من اسم الكلاس الجديد Stateless
    .AddClasses(classes => classes.Where(t => t.Name.EndsWith("Service")))
    .AsImplementedInterfaces() // هذا السطر هو السر! يربط الـ Interface بالكلاس
    .WithScopedLifetime()
);


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // TokenValidationParameters define how incoming JWTs will be validated.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Ensures the token was issued by a trusted issuer.
            ValidateIssuer = true,


            // Ensures the token is intended for this API (audience check).
            ValidateAudience = true,


            // Ensures the token has not expired.
            ValidateLifetime = true,


            // Ensures the token signature is valid and was signed by the API.
            ValidateIssuerSigningKey = true,


            // The expected issuer value (must match the issuer used when creating the JWT).
            ValidIssuer = "OnlineStoreApi",


            // The expected audience value (must match the audience used when creating the JWT).
            ValidAudience = "OnlineStoreUsers",



            // The secret key used to validate the JWT signature.
            // This must be the same key used when generating the token.
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)),

            ClockSkew = TimeSpan.Zero // Optional: Set clock skew to zero to prevent token expiration issues.
        };
    });


// ===============================
// Policy - Based Authorization
// ===============================


builder.Services.AddSingleton<IAuthorizationHandler, UserOwnerOrAdminHandler>();


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("UserOwnerOrAdmin", policy =>
        policy.Requirements.Add(new UserOwnerOrAdminRequirement()));
});




// ===============================
// Swagger Configuration
// ===============================

builder.Services.AddEndpointsApiExplorer();

// Register Swagger generator and customize its behavior.
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Just paste your valid JWT token here (without the word 'Bearer')."
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});



// ===============================
// Cors Configuration
// ===============================
builder.Services.AddCors(options =>
{
    options.AddPolicy("OnlineStoreCorsPolicy", policy =>
    {
        policy
            .WithOrigins(
                "https://localhost:7145",
                "http://localhost:5262"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});



builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("AuthLimiter", httpContext =>
    {
        var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ip,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            });
    });
});





// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ── تفعيل Static Files عشان الصور تكون accessible ──────────────
// يحتاج يكون قبل app.Run()
app.UseStaticFiles();


app.Use(async (context, next) =>
{
    await next(); // السيرفر يعالج الطلب

    // اصطياد محاولات الدخول الممنوعة (403) وغير المصرح بها (401)
    if (context.Response.StatusCode == StatusCodes.Status403Forbidden ||
        context.Response.StatusCode == StatusCodes.Status401Unauthorized)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous/invalid-token";
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var path = context.Request.Path.ToString();
        var statusCode = context.Response.StatusCode;

        // تسجيل الحدث الأمني
        app.Logger.LogWarning(
            "Security Alert: Blocked Access. StatusCode={StatusCode}, UserId={UserId}, Path={Path}, IP={IP}",
            statusCode,
            userId,
            path,
            ip
        );
    }
});

app.UseHttpsRedirection();

app.UseRateLimiter();


app.UseCors("OnlineStoreCorsPolicy");


app.UseAuthentication();


app.UseAuthorization();

app.MapControllers();

app.Run();
