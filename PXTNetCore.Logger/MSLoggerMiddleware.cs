using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PXTNetCore.Logger
{
    /// <summary>
    /// 封装错误信息，自动发送给日志服务器
    /// 需要定义的格式为：layout={#${longdate}#${nodeName}#${logger}#${uppercase:${level}}#${callsite}#${callsite-linenumber}#${aspnet-request-url}#${aspnet-request-method}#${aspnet-mvc-controller}#${aspnet-mvc-action}#${message}#${exception:format=ToString}#${elapsedTime}#}
    /// </summary>
    public class MSLoggerMiddleware
    {
        public readonly RequestDelegate _next;
        private readonly NLog.Logger _logger;
        public MSLoggerMiddleware(RequestDelegate next, ILoggerFactory loggerFactory, IHttpContextAccessor accessor, IHostApplicationLifetime lifetime)
        {
            _next = next;
            loggerFactory.AddMSLogger(accessor);
            _logger = LogManager.GetLogger(nameof(MSLoggerMiddleware));
            SafeStopLogger(lifetime);
        }

        private void SafeStopLogger(IHostApplicationLifetime lifetime)
        {
            lifetime.ApplicationStopped.Register(() =>
            {
                LogManager.Shutdown();
            });
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var start = DateTimeOffset.Now.Ticks;
            try
            {
                context.Items.Add("ElapsedTime", start);
                //LogContext.Push(new AspNetRequestEnricher(context));
                await _next(context);
            }
            catch (Exception ex)
            {
                var end = DateTimeOffset.Now.Ticks;
                var timespan = new TimeSpan(end - start);
                _logger.WithProperty("elapsedTime", timespan.TotalMilliseconds + "ms")
                    .Error(ex, ex.Message);
                //Log
                    //.ForContext("ElapsedTime", timespan.TotalMilliseconds + "ms")
                    //.Error(ex, "发生错误，错误消息 {exception} ", ex.Message);
            }
            finally
            {

            }
        }
    }


    public static class PlatformLoggingApplicationBuilderExtensions
    {
        public static void UsePlatformLogger(this IApplicationBuilder builder)
        {
            var lifetime = builder.ApplicationServices.GetService<IHostApplicationLifetime>();
            //停止时注销
            lifetime.ApplicationStopped.Register(() =>
            {
                //Nlog 确保在应用程序退出之前刷新并停止内部计时器/线程（避免Linux上出现分段错误）
                LogManager.Shutdown();
            });
            //builder.UseSerilogRequestLogging();
            builder.UseMiddleware<MSLoggerMiddleware>();
        }
    }
}