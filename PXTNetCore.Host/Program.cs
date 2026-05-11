using PXTNetCore.CommFramework;
using PXTNetCore.Logger;
using System.Runtime.InteropServices;

namespace PXTNetCore.Host.Webapi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //string env = string.Empty;
            //env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", EnvironmentVariableTarget.Process)?.ToLower();
            //if (string.IsNullOrWhiteSpace(env)) 
            //    ConfigurationHelper.Config(new Microsoft.Extensions.Configuration.ConfigurationBuilder()
            //        .AddJsonFile("appsettings.development.json", optional: false, reloadOnChange: true).Build());
            //else//配置文件
            //    ConfigurationHelper.Config(new Microsoft.Extensions.Configuration.ConfigurationBuilder().AddEnvironmentVariables()
            //        .AddJsonFile($"appsettings.{env}.json", optional: false, reloadOnChange: true).Build());

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                ConfigurationHelper.Config(new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                .AddJsonFile($"appsettings.windows.json", optional: false, reloadOnChange: true).Build());
            }
            else
            {
                ConfigurationHelper.Config(new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                .AddJsonFile($"appsettings.json", optional: false, reloadOnChange: true).Build());
            }
            var webhost = CreateHostBuilder(args).Build();
            webhost.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args)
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
