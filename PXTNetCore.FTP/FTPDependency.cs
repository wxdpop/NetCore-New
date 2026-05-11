using Microsoft.Extensions.DependencyInjection;
using System;

namespace PXTNetCore.FTP
{
    public static class RegistrarServices
    {
        /// <summary>
        /// ftp依赖注入
        /// </summary>
        /// <typeparam name="TOption"></typeparam>
        /// <param name="services"></param>
        /// <param name="settings"></param>
        public static void AddFTPHelper<TOption>(this IServiceCollection services, Action<TOption> settings) where TOption : class
        {
            services.Configure<TOption>(settings);  
            services.AddSingleton<IFTPFileHelpers, FTPFileHelpers>(); 
        }


        //services.AddFTPHelper<FTPSettings>(options =>
        //{
        //    options.FTPAddress = "ftp://ftp.xxxx.com";
        //    options.FTPUsername = "admin";
        //    options.FTPPassword = "admin";
        //});
    }
}
