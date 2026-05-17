using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection; // هذا الـ using يختصر علينا الكثير!
using Online_Store;
using Online_Store.Handlers; // مسار الـ JwtAuthHandler
using QuestPDF.Infrastructure;
using System;
using System.Windows.Forms;

namespace OnlineStore.WinForms
{
    static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {

            QuestPDF.Settings.License = LicenseType.Community;


            ApplicationConfiguration.Initialize();

            // 1. بناء إعدادات المشروع (قراءة appsettings.json)
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var services = new ServiceCollection();

            // 2. تسجيل الإعدادات لكي نتمكن من حقنها في أي مكان (مثل الـ JwtAuthHandler)
            services.AddSingleton<IConfiguration>(configuration);

            // 3. تسجيل الحارس (مفتش الجمارك)
            services.AddTransient<JwtAuthHandler>();

            // 4. تسجيل الـ HttpClient (مرة واحدة فقط!) وربطه بالحارس
            services.AddHttpClient("OnlineStoreApi", client =>
            {
                client.BaseAddress = new Uri(configuration["ApiSettings:BaseUrl"]);
            })
            .AddHttpMessageHandler<JwtAuthHandler>(); // 👈 ربطنا الحارس هنا

            // 5. استخدام Scrutor السحري لتسجيل كل شيء تلقائياً
            services.Scan(scan => scan
                .FromAssemblyOf<frmMainScreen>()

                // أ: تسجيل كل الفورمات (الشاشات)
                .AddClasses(classes => classes.AssignableTo<Form>())
                .AsSelf()
                .WithTransientLifetime()

                // ب: تسجيل كل الخدمات (Services) تلقائياً
                .AddClasses(classes => classes.Where(type => type.Name.EndsWith("Service")))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            );

            // 6. بناء الـ Service Provider (المدير)
            ServiceProvider = services.BuildServiceProvider();

            // ------------------------------------------------------------------
            // 7. تشغيل البرنامج عبر الـ Dependency Injection
            // ------------------------------------------------------------------

            var loginForm = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<frmLoginScreen>(ServiceProvider);

            Application.Run(loginForm);


        }
    }
}