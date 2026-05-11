using PXTNetCore.CommFramework;
using PXTNetCore.Logger;

namespace PXTNetCore.FileApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var ASPNETCORE_ENVIRONMENT = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", EnvironmentVariableTarget.Process);
            if (string.IsNullOrEmpty(ASPNETCORE_ENVIRONMENT))
                ConfigurationHelper.Config(new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                    .AddJsonFile("appsettings.Development.json", optional: false, reloadOnChange: true).Build());
            else
                ConfigurationHelper.Config(new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                    .AddJsonFile($"appsettings.{ASPNETCORE_ENVIRONMENT}.json", optional: false, reloadOnChange: true).Build());
            var webhost = CreateHostBuilder(args).Build();
            webhost.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.ConfigureKestrel(serverOptions =>
                {
                })
                //.UseUrls(ConfigurationHelper.Configuration["Urls"])
                .UseStartup<Startup>()
                .UseKestrel(options =>
                {
                    options.Limits.MaxRequestBodySize = 729145600;//单个文件上传限制620M;;
                }).UseIIS();
            }).ConfigurePlatformLogging(configure =>
            {
                configure.NLogConfiguration();
            });
    }
}
