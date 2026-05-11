using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NPOI.SS.Formula.Functions;
using PXTNetCore.Biz.Services.ImpI;
using PXTNetCore.Biz.Services.Interface;

namespace PXTNetCore.Services
{
    public static class BizServicesDependency
    {
        /// <summary>
        /// Service层依赖注入
        /// </summary>
        /// <param name="services"></param>
        public static void AddServiceDependency(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<IFileinfo_recordService, Fileinfo_recordService>(); //文件
        }
    }
}