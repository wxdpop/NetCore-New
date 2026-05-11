namespace PXTNetCore.Host.Webapi
{
    using Cps.Jods.ToHangfire;
    using CSRedis;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Diagnostics;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.AspNetCore.StaticFiles;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.FileProviders;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using PXTNetCore.Auth;
    using PXTNetCore.Biz.Application;
    using PXTNetCore.Biz.Services;
    using PXTNetCore.CommFramework;
    using PXTNetCore.DBUtility;
    using PXTNetCore.Extensions;
    using PXTNetCore.Kingdee;
    using PXTNetCore.Logger;
    using PXTNetCore.Services;
    using rongshu.cps.jobs;
    using rongshu.DataWarehouse;
    using System.IO;
    using System.Runtime.InteropServices;
    using Yitter.IdGenerator;

    public class Startup
    {
        public IConfiguration Configuration { get; }
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            var mysqlHost = Environment.GetEnvironmentVariable("mysql", EnvironmentVariableTarget.Process);
            var mysqlschema = Environment.GetEnvironmentVariable("mysql.schema", EnvironmentVariableTarget.Process);
            var mysqlPwd = Environment.GetEnvironmentVariable("mysql.Pwd", EnvironmentVariableTarget.Process);
            var DbConnection = string.Format(ConfigurationHelper.Configuration["DataBase:cps_management"], mysqlHost, mysqlschema, mysqlPwd);
            DBFactory.AddDataBase("cps_management", DbType.MySql, DbConnection);
            //当前操作用户id
            DapperDB.Config(() => SecurityHelper.CurrentUser.saasId);
            var redisHost = Environment.GetEnvironmentVariable("redis", EnvironmentVariableTarget.Process);
            var rediswriteBuffer = Environment.GetEnvironmentVariable("redis.writeBuffer", EnvironmentVariableTarget.Process);
            var redisPwd = Environment.GetEnvironmentVariable("redis.Pwd", EnvironmentVariableTarget.Process);
            var redisConnectionString = string.Format(ConfigurationHelper.Configuration["Redis:RedisService"], redisHost, redisPwd, rediswriteBuffer);
            //配置redis
            RedisHelper.Initialization(csredis: new CSRedisClient(redisConnectionString));
        }
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCommonDependency(Configuration);
            services.AddMSLoggerService().WithNLogger(config =>
            {
                //config.NetAddress = Configuration["Log:NetAddress"];
                //config.LogLevel = Configuration["Log:LogLevel"];
            });
            services.AddApplicationDependency(Configuration);
            services.AddServiceDependency(Configuration);
            services.AddDataWarehouseDependency(Configuration);
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
            var K3Config = ConfigurationHelper.Configuration.GetSection("K3Cloud").Get<K3Config>();
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                K3Config.ServerHost = Environment.GetEnvironmentVariable("K3Cloud.ServerHost", EnvironmentVariableTarget.Process);
                var K3CloudTokenArr = Environment.GetEnvironmentVariable("K3Cloud.Token", EnvironmentVariableTarget.Process)?.Split('|');
                K3Config.AcctId = K3CloudTokenArr?[0];
                K3Config.UserName = K3CloudTokenArr?[1];
                K3Config.Password = K3CloudTokenArr?[2];
                K3Config.LCID = K3CloudTokenArr?[3];
            }
            services.AddK3Sugar(K3Config);
            services.AddJobsDependency();
            services.AddHostedService<BackgroundJobs>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IServiceProvider serviceProvider,
            IHostApplicationLifetime lifetime,
            ILogger<Startup> logger)
        {
            app.AddCommonUse(env);
            app.UsePlatformLogger();
            app.AddHangfireUse(env, serviceProvider);
            if (env.IsDevelopment())
            {
                //env.EnvironmentName;
                //app.UseDeveloperExceptionPage();
            }
            var provider = new FileExtensionContentTypeProvider();
            provider.Mappings[".apk"] = "application/vnd.android.package-archive";
            provider.Mappings[".log"] = "text/plain";
            var staticDirs = new string[] { "UploadFiles", "logs" };//上传目录，
            foreach (var dir in staticDirs)
            {
                var fullDir = Path.Combine(Path.GetDirectoryName(typeof(Program).Assembly.Location), dir);
                if (Directory.Exists(fullDir) == false)
                {
                    Directory.CreateDirectory(fullDir);//创建静态文件路径
                }
                app.UseFileServer(new FileServerOptions()
                {
                    FileProvider = new PhysicalFileProvider(fullDir),
                    RequestPath = new PathString("/" + dir),
                    EnableDirectoryBrowsing = true
                    //EnableDirectoryBrowsing = env.IsDevelopment() ? true : false
                });
                app.UseStaticFiles(new StaticFileOptions()
                {
                    FileProvider = new PhysicalFileProvider(fullDir),
                    RequestPath = new PathString("/" + dir),
                    //ServeUnknownFileTypes = true,
                    ContentTypeProvider = provider
                });
                //app.Map("/" + dir, delegate (IApplicationBuilder x)
                //{
                //    x.UseDirectoryBrowsingBuilding("/" + dir, new DashboardOptions
                //    {
                //        Authorization = new[]
                //    {
                //        new BasicAuthAuthorizationFilter(new BasicAuthAuthorizationFilterOptions
                //{
                //    RequireSsl = false,
                //    SslRedirect = false,
                //    LoginCaseSensitive = true,
                //    Users = new []
                //    {
                //        new BasicAuthAuthorizationUser
                //        {
                //            Login = ConfigurationHelper.Configuration["hangfire:UserName"],
                //            PasswordClear =  ConfigurationHelper.Configuration["hangfire:Pwd"]
                //        }
                //    }
                //     })}
                //    });
                //});
            }
            //var options = new IdGeneratorOptions(1);
            // options.WorkerIdBitLength = 10; // 默认值6，限定 WorkerId 最大值为2^6-1，即默认最多支持64个节点。
            // options.SeqBitLength = 6; // 默认值6，限制每毫秒生成的ID个数。若生成速度超过5万个/秒，建议加大 SeqBitLength 到 10。
            // options.BaseTime = Your_Base_Time; // 如果要兼容老系统的雪花算法，此处应设置为老系统的BaseTime。
            //YitIdHelper.SetIdGenerator(new IdGeneratorOptions(1));
        }
    }
}
