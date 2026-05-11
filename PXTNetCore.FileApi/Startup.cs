namespace PXTNetCore.FileApi
{
    using System.Text.Json.Serialization;
    using Microsoft.AspNetCore.Localization;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Server.Kestrel.Core;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using Microsoft.Extensions.Options;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.AspNetCore.Rewrite;
    using Microsoft.Extensions.FileProviders;
    using PXTNetCore.Services;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Google.Protobuf.WellKnownTypes;
    using PXTNetCore.DBUtility;
    using PXTNetCore.CommFramework;
    using Microsoft.AspNetCore.Builder;
    using System.IO;
    using Newtonsoft.Json.Converters;
    using Yitter.IdGenerator;
    using CSRedis;
    using PXTNetCore.Logger;
    using PXTNetCore.Extensions;
    using Microsoft.AspNetCore.Diagnostics;
    using PXTNetCore.Common;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Hosting.Internal;
    using Microsoft.AspNetCore.StaticFiles;
    using PXTNetCore.Auth;
    using PXTNetCore.Biz.Application;

    public class Startup
    {
        public IConfiguration Configuration { get; }
        private string MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
        public IWebHostEnvironment env { get; }
        public Startup(IConfiguration configuration, IWebHostEnvironment HostingEnvironment)
        {
            Configuration = configuration;
            env = HostingEnvironment;           
            DBFactory.AddDataBase("cps_management", DbType.MySql, ConfigurationHelper.Configuration["DataBase:cps_management"]);
            //当前操作用户id
            DapperDB.Config(() => SecurityHelper.CurrentUser.saasId);
            //DapperDB.Config(() => SecurityHelper.CurrentUser.saasId);
        }
        public void ConfigureServices(IServiceCollection services)
        {

            #region 添加全局过滤器和Json格式化
            var settings = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                DateFormatString = "yyyy-MM-dd HH:mm:ss",
                NullValueHandling = NullValueHandling.Include,
                DateTimeZoneHandling = DateTimeZoneHandling.Local,
            };
            //settings.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());
            JsonConvert.DefaultSettings = () => settings;
            services.AddControllers(opt =>
            {
                opt.Filters.Add(typeof(ActionTrackingFilter));
                opt.Filters.Add<ExceptionFilter>();
            }).AddJsonOptions(o =>
                {
                    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                })
                .AddNewtonsoftJson(options =>
             {
                 options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                 options.SerializerSettings.ContractResolver = new DefaultContractResolver();
                 options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
                 //options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                 options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Local;
                 //options.SerializerSettings.Converters.Add(new StringEnumConverter());
             });

            #endregion

            #region 添加跨域策略
            //允许跨域
            services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins, builder =>
                {
                    builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
                });
            });

            #endregion

            #region 注册 Swagger
            services.AddSwaggerGen(opt =>
            {
                //opt.SwaggerDoc("v1", new OpenApiInfo() { Title = "FileService", Version = "v1" });
                opt.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "FileService API",
                    Version = "v1"
                });
                opt.IgnoreObsoleteActions();
                opt.UseInlineDefinitionsForEnums();
                opt.ResolveConflictingActions(desc => desc.First());
                //opt.EnableAnnotations();
                opt.CustomSchemaIds(type => type.FullName); // 解决相同类名会报错的问题
                //opt.OperationFilter<AddAuthTokenHeaderParameter>(); // 添加Token请求头
                string[] files = Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.AllDirectories);
                foreach (var file in files)
                {
                    opt.IncludeXmlComments(file);
                }
            });
            #endregion
            // 缓存服务
            //services.AddMemoryCache();
            //注入redis
            RedisHelper.Initialization(csredis: new CSRedisClient(Configuration["Redis:RedisService"]));
            services.AddMSLoggerService().WithNLogger(config =>
            {
                //config.NetAddress = Configuration["Log:NetAddress"];
                //config.LogLevel = Configuration["Log:LogLevel"];
            });
            services.AddServiceDependency(Configuration);
            services.AddApplicationDependency(Configuration);
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
        }

        public void Configure(IApplicationBuilder app,
            IHostApplicationLifetime lifetime,
            ILogger<Startup> logger)
        {
            app.UseHttpContextHelper();
            app.UseCors(MyAllowSpecificOrigins); // 设置全局跨域
            app.UseRouting();
            app.UseExceptionHandler(builder => builder.Run(async context =>
            {
                context.Response.ContentType = "application/json;charset=utf-8";
                Exception ex = context.Features.Get<IExceptionHandlerPathFeature>().Error;
                var result = JsonConvert.SerializeObject(new ApiResult(EnumApiStatus.BizError, ex.Message));
                logger.LogError(ex.ToString());
                await context.Response.WriteAsync(result);
            }));
            app.UsePlatformLogger();
            if (env.IsDevelopment())
            {
                //app.UseDeveloperExceptionPage();
            }
            //var provider = new FileExtensionContentTypeProvider();
            //provider.Mappings[".apk"] = "application/vnd.android.package-archive";
            //provider.Mappings[".ipa"] = "application/iphone-package-archive";
            app.UseStaticFiles(new StaticFileOptions()
            {
                FileProvider = new PhysicalFileProvider(env.ContentRootPath),
                //ServeUnknownFileTypes = true,//位置文件类型是否开启访问
                //ContentTypeProvider = provider
            });
            //启用 Swagger
            app.UseSwagger(opt =>
            {
                opt.SerializeAsV2 = true;
            });
            app.UseSwaggerUI(s =>
            {
                s.SwaggerEndpoint("/swagger/v1/swagger.json", "FileService API 1.0.0");
                //s.RoutePrefix = string.Empty; //默认值是 "swagger" ,需要这样请求:https://localhost:44384/swagger
            });
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller}/{action}/{id?}");
            });
            var staticDirs = new string[] { "UploadFiles" };//上传目录，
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
                    EnableDirectoryBrowsing = true //目录浏览
                });

            }

            //var options = new IdGeneratorOptions(1);
            // options.WorkerIdBitLength = 10; // 默认值6，限定 WorkerId 最大值为2^6-1，即默认最多支持64个节点。
            // options.SeqBitLength = 6; // 默认值6，限制每毫秒生成的ID个数。若生成速度超过5万个/秒，建议加大 SeqBitLength 到 10。
            // options.BaseTime = Your_Base_Time; // 如果要兼容老系统的雪花算法，此处应设置为老系统的BaseTime。
            YitIdHelper.SetIdGenerator(new IdGeneratorOptions(1));
        }
    }
}
