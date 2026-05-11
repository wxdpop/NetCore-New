using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PXTNetCore.Biz.Application
{
    public static class BizApplicationDependency
    {
        /// <summary>
        /// Application层依赖注入
        /// </summary>
        /// <param name="services"></param>
        public static void AddApplicationDependency(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<Ifileinfo_RecordApp, fileinfo_RecordApp>();

        }
    }
}