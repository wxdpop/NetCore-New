using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PXTNetCore.CommFramework;
using PXTNetCore.Common;
using PXTNetCore.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PXTNetCore.Extensions
{
    /// <summary>
    /// 公共中间件配置
    /// </summary>
    public static class CommonUse
    {
        private static NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();
        public static void AddCommonUse(this IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseHttpContextHelper();
            app.UseCors(AllowSpecificOrigins.MyAllowSpecificOrigins); // 设置全局跨域
            app.UseRouting();
            app.UseExceptionHandler(builder => builder.Run(async context =>
            {
                context.Response.ContentType = "application/json;charset=utf-8";
                Exception ex = context.Features.Get<IExceptionHandlerPathFeature>().Error;
                var result = JsonConvert.SerializeObject(new ApiResult(EnumApiStatus.BizError, ex.Message));
                logger.Error(ex.ToString());
                await context.Response.WriteAsync(result);
            }));            
            //if (env.IsDevelopment())
            {
                //启用 Swagger
                app.UseSwagger(opt =>
                {
                    opt.SerializeAsV2 = true;
                });
                app.UseSwaggerUI(s =>
                {
                    s.SwaggerEndpoint("/swagger/v1/swagger.json", "Cps API 1.0.0");
                    //s.RoutePrefix = string.Empty; //默认值是 "swagger" ,需要这样请求:https://localhost:44384/swagger
                });
            }
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller}/{action}/{id?}");
            });
        }
    }
}
