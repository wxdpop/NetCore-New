using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using PXTNetCore.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PXTNetCore.Extensions
{
    public static class CommonDependency
    {
        /// <summary>
        /// 公共服务注入
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        public static void AddCommonDependency(this IServiceCollection services,IConfiguration configuration)
        {
            // 缓存服务
            //services.AddMemoryCache();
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
                    options.SerializerSettings.DefaultValueHandling = DefaultValueHandling.Ignore;//忽略默认值
                });

            #endregion

            #region 添加跨域策略
            //允许跨域
            services.AddCors(options =>
            {
                options.AddPolicy(name: AllowSpecificOrigins.MyAllowSpecificOrigins, builder =>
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
                opt.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Cps API",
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
        }
    }
}
