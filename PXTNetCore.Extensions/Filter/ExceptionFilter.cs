using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using PXTNetCore.Common;
using PXTNetCore.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PXTNetCore.Extensions
{
    public class ExceptionFilter : IAsyncExceptionFilter
    {
        private readonly ILogger<ExceptionFilter> _logger;

        /// <summary>
        /// 构造注入
        /// </summary>
        /// <param name="response"></param>
        /// <param name="securityAesUtil"></param>
        /// <param name="logger"></param>
        public ExceptionFilter(ILogger<ExceptionFilter> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 重写OnExceptionAsync方法，定义自己的处理逻辑
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public Task OnExceptionAsync(ExceptionContext context)
        {
            ApiResult result = new ApiResult();
            if (context.ExceptionHandled == false)
            {
                string contentType = "application/json;charset=utf-8";

                result.Data = string.Empty;

                if (context.Exception is MessageException)
                {
                    result.Status = EnumApiStatus.BizError;
                    result.Msg = context.Exception.Message;
                }
                else if (context.Exception is AuthException)
                {
                    result.Status = EnumApiStatus.ApiUserUnauthorized;
                    result.Msg = context.Exception.Message;
                }
                else if (context.Exception is AuthSupplantException)
                {
                    result.Status = EnumApiStatus.ApiParamTokenError;
                    result.Msg = context.Exception.Message;
                }
                else
                {
                    result = EnumApiStatus.BizError.ToApiResultForApiStatus();
                    _logger.LogError($"错误：{context.Exception.ToString()}");
                }

                var jsonSetting = new JsonSerializerSettings
                {
                    ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver(),
                };

                string json = JsonConvert.SerializeObject(result, Formatting.None, jsonSetting);

                context.Result = new ContentResult
                {
                    // 返回状态码设置为200，表示成功
                    StatusCode = StatusCodes.Status200OK,
                    // 设置返回格式
                    ContentType = contentType,
                    Content = json
                };
            }

            // 设置为true，表示异常已经被处理了
            context.ExceptionHandled = true;
            return Task.CompletedTask;
        }
    }
}
