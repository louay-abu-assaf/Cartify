using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

// الآن سيتعرف المترجم على هذه الدالة
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "MyStoreNotificationService";
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();