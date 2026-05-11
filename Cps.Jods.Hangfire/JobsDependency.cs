using Hangfire;
using Hangfire.Dashboard.BasicAuthorization;
using Hangfire.HttpJob;
using Hangfire.MySql;
using Hangfire.Redis;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PXTNetCore.CommFramework;
using StackExchange.Redis;
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Transactions;

namespace Cps.Jods.ToHangfire
{
    public static class JobsDependency
    {
        private static NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();
        public static void AddJobsDependency(this IServiceCollection services)
        {
            //var MySqlStorage = new MySqlStorage(
            //     ConfigurationHelper.Configuration["hangfire:hangfiredb"],
            //     new MySqlStorageOptions
            //     {
            //         TransactionIsolationLevel = IsolationLevel.ReadCommitted,
            //         QueuePollInterval = TimeSpan.FromSeconds(15),
            //         JobExpirationCheckInterval = TimeSpan.FromHours(1),
            //         CountersAggregateInterval = TimeSpan.FromMinutes(5),
            //         PrepareSchemaIfNecessary = true,
            //         DashboardJobListLimit = 50000,
            //         TransactionTimeout = TimeSpan.FromMinutes(1),
            //         TablesPrefix = "Hangfire"
            //     });
            var Redis_ConfArr = ConfigurationHelper.Configuration["Redis:RedisService"].Split(',');
            var Redis_Conf = "" + Redis_ConfArr[0]+"," + Redis_ConfArr[1];
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Redis_Conf = Environment.GetEnvironmentVariable("redis", EnvironmentVariableTarget.Process);
                Redis_Conf+= ",password=" + Environment.GetEnvironmentVariable("redis.Pwd", EnvironmentVariableTarget.Process);
            }
            var RedisStorage = new RedisStorage($"{Redis_Conf}", new RedisStorageOptions()
            {
                Db = 5
                ,
                Prefix = "Cps:Hangfire:"
            });
            //强制中文
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("zh-CN");
            services.AddHangfire(configuration => configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseNLogLogProvider()
                .UseStorage(RedisStorage)
                //.UseActivator(new HangfireActivator(services.BuildServiceProvider()))//依赖注入
                .UseHangfireHttpJob()
                );
            services.AddHangfireServer(x =>
            {
                x.ServerTimeout = TimeSpan.FromMinutes(4);
                x.SchedulePollingInterval = TimeSpan.FromSeconds(15);//秒级任务需要配置短点，一般任务可以配置默认时间,默认15秒
                x.ShutdownTimeout = TimeSpan.FromMinutes(30);//超时时间
                //x.Queues = new[] { "httpjob", "recurring", "default" };//队列
                x.WorkerCount = Math.Max(Environment.ProcessorCount, 20);//工作线程数，当前允许的最大线程，默认20
            });
        }
        public static void AddHangfireUse(this IApplicationBuilder app, IWebHostEnvironment env, IServiceProvider serviceProvider)
        {
            //GlobalConfiguration.Configuration.UseActivator(new HangfireActivator(serviceProvider));
            app.UseHangfireDashboard("/cpsjobs", new DashboardOptions
            {
                Authorization = new[] { new BasicAuthAuthorizationFilter(new BasicAuthAuthorizationFilterOptions
                {
                RequireSsl = false,
                SslRedirect = false,
                LoginCaseSensitive = true,
                Users = new []
                {
                    new BasicAuthAuthorizationUser
                    {
                        Login = ConfigurationHelper.Configuration["hangfire:UserName"],
                        PasswordClear =  ConfigurationHelper.Configuration["hangfire:Pwd"]
                    }
                }
                })},
                DashboardTitle = "CPS任务调度管理"
            });
            GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute { Attempts = 2 });//设置最大自动重试次数
        }
    }
}