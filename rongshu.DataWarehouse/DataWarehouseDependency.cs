using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PXTNetCore.CommFramework;
using rongshu.DataWarehouse.ImpI;
using rongshu.DataWarehouse.Interface;
using System;
using System.Runtime.InteropServices;
using Yitter.IdGenerator;

namespace rongshu.DataWarehouse
{
    public static class DataWarehouseDependency
    {
        /// <summary>
        /// 数据仓库Service层依赖注入
        /// </summary>
        /// <param name="services"></param>
        public static void AddDataWarehouseDependency(this IServiceCollection services, IConfiguration configuration)
        {
            string serverHost = ConfigurationHelper.Configuration["DataWarehouse:ServerHost"];
            string token = ConfigurationHelper.Configuration["DataWarehouse:Token"];
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                serverHost = Environment.GetEnvironmentVariable("DataWarehouse.ServerHost", EnvironmentVariableTarget.Process);
                token = Environment.GetEnvironmentVariable("DataWarehouse.Token", EnvironmentVariableTarget.Process);
            }


            services.AddSingleton<IScopedProcessingService>(x =>
            {
                var instance = ActivatorUtilities.CreateInstance<ScopedProcessingService>(x, serverHost, token);
                return instance;
            }); //数仓接口服务
        }
    }
}