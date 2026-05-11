using PXTNetCore.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.DataProtection.KeyManagement;

namespace PXTNetCore.Extensions
{
    public class ActionTrackingFilter : ActionFilterAttribute
	{
        private static NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();
        private const string Key = "__action_start__time__";

		public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            context.ActionDescriptor.Properties[Key] = DateTime.Now;
            var desc = (ControllerActionDescriptor)context.ActionDescriptor;
			if(ValidateParams(context, desc))
            {
                var resultContext = await next();
                await ValidateResult(context, resultContext, desc);
            }
		}

		private static bool ValidateParams(ActionExecutingContext context, ControllerActionDescriptor desc)
		{
			string actionName = context.ActionDescriptor.DisplayName;
			if (!context.ModelState.IsValid)
			{
				// 在响应体中返回验证错误
				string error = string.Empty;
                ApiResult result = EnumApiStatus.ApiParamModelValidateError.ToApiResultForApiStatus();
				string controllerName = desc.ControllerName;
				error = context.ModelState.Where(keyValue => keyValue.Value.Errors.Count > 0).Aggregate(error, (current, keyValue) => current + $"{keyValue.Key}:{keyValue.Value.Errors[0].ErrorMessage};");
				//var modelState = context.ModelState.FirstOrDefault(f => f.Value.Errors.Any());
				//string errorMsg = modelState.Value.Errors.First().ErrorMessage;
				if (!string.IsNullOrWhiteSpace(error))
				{
					result.Msg = error.Remove(error.LastIndexOf(";", StringComparison.Ordinal));
					//error = string.Format($"Request:{controllerName}Controller.{actionName} Failed, Message:{error}");
                    logger.Error(result.Msg);
				}

				context.Result = new JsonResult(result);
                return false;
			}
			return true;
		}

		private static async Task ValidateResult(ActionExecutingContext context, ActionExecutedContext resultContext, ControllerActionDescriptor desc)
		{
			string error = string.Empty;
			string actionName = desc.ActionName;
			string controllerName = desc.ControllerName;
			string httpMethod = context.HttpContext.Request.Method;
            var startTime = (DateTime)context.ActionDescriptor.Properties[Key];
			double useTime = DateTime.Now.Subtract(startTime).TotalMilliseconds;
			string requestHeader = context.HttpContext.Request.Headers.ToString();

            //string callstring = string.Format("InvokeMethod:{0}Controller.{1},Used Time:{2},Status:{3}", controllerName, actionName, useTime, resultContext.HttpContext.Response.StatusCode);
            //         logger.Info(callstring);
            var paramReq = await GetRequestParameter(context);
            context.HttpContext.Request.Headers.TryGetValue("userInfo", out var val);
            if (resultContext.Exception != null)//异常处理
			{
                ApiResult result = EnumApiStatus.BizError.ToApiResultForApiStatus(error);
                if (resultContext.Exception is MessageException)
                {
                    result.Status = EnumApiStatus.BizError;
                }
                else if (resultContext.Exception is AuthException)
                {
                    result.Status = EnumApiStatus.ApiUserUnauthorized;
                }
                else if (resultContext.Exception is AuthSupplantException)
                {
                    result.Status = EnumApiStatus.ApiParamTokenError;
                }                
                var errmsg= @$"
Reqest: {paramReq} ,HttpMethod:{httpMethod} ,Exception:{resultContext.Exception.Message},Used Time:{useTime},Status:{resultContext.HttpContext.Response.StatusCode}
,UserInfo:{System.Web.HttpUtility.UrlDecode(val)}";
                logger.Error(resultContext.Exception, errmsg);

                result.Msg = resultContext.Exception.InnerException != null && !string.IsNullOrWhiteSpace(resultContext.Exception.InnerException.Message)
					? resultContext.Exception.InnerException.Message : resultContext.Exception.Message;

                resultContext.Result = new JsonResult(result);
                resultContext.ExceptionHandled = true;
			}
            else
            {
                // 规避文件内空和空内容
                if (resultContext.Result is FileResult || resultContext.Result is EmptyResult)
                {
                    resultContext.HttpContext.Response.Headers.AccessControlExposeHeaders = "Content-Disposition";
                    return;
                }
                else if (resultContext.Result is UnauthorizedResult)
                {
                    ApiResult result = EnumApiStatus.ApiUserUnauthorized.ToApiResultForApiStatus();
                    // 结果转为自定义消息格式并重新封装回传格式
                    resultContext.Result = new JsonResult(result);
                }
                else
                {
                    var ignore = desc.MethodInfo.GetCustomAttributes(typeof(IgnoreApiResultWrapAttribute), true);
                    if(ignore == null || ignore.Length == 0)
                    {
                        ignore = desc.ControllerTypeInfo.GetCustomAttributes(typeof(IgnoreApiResultWrapAttribute), true);
                    }
                    if (ignore == null || ignore.Length == 0)
                    {
                        ApiResult result = EnumApiStatus.BizOK.ToApiResultForApiStatus();
                        result.Data = GetResponeContent(resultContext); // 取得由 API 返回的资料

                        // 结果转为自定义消息格式并重新封装回传格式
                        resultContext.Result = new JsonResult(result);
                        var msg = @$"
Reqest: {paramReq} ,HttpMethod:{httpMethod} ,Response:{result},Used Time:{useTime},Status:{resultContext.HttpContext.Response.StatusCode}
,UserInfo:{System.Web.HttpUtility.UrlDecode(val)}";
                        logger.Info(msg);
                    }
                }
            }
		}
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        private static dynamic GetResponeContent(ActionExecutedContext context)
		{
			// 排除不是自己定义路由
			if (context.HttpContext.Request.Path.Value.ToLower().IndexOf(".inside.", StringComparison.Ordinal) < 0)
			{
				if (context.Result is ObjectResult)
				{
					var result = context.Result as ObjectResult;

					return result.Value;
				}
			}

			return null;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="context"></param>
		/// <returns></returns>
		private static async Task<string> GetRequestParameter(ActionExecutingContext context)
		{
			try
			{
				var dic = context.ActionArguments;
				//var model = (dic.Count < 1 || dic.Values.Count < 1)
				//	? string.Empty : dic.Keys.Aggregate(string.Empty, (total, key) => total += (string.Format("{0}:{1};", key, dic[key])));
				//model = model.EndsWith(";") ? model.Remove(model.Length - 1) : model;
				string content = JsonConvert.SerializeObject(dic);
                //var value = dic.FirstOrDefault(d => string.Compare(d.Key, "Id", StringComparison.OrdinalIgnoreCase) == 0).Value;
                //var result = string.IsNullOrWhiteSpace(content) ? (value != null ? "Id=" + value : string.Empty) : content;
                var result = string.IsNullOrEmpty(content) ? "" : content;

                return await Task.FromResult(result);
			}
			catch (Exception ex)
			{
                logger.Error(ex.Message); ;
			}

			return await Task.FromResult(string.Empty);
		}

        //在执行Result之前由 MVC 框架调用。
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            base.OnResultExecuting(filterContext);
        }

        //在执行Result之后由 MVC 框架调用。
        public override void OnResultExecuted(ResultExecutedContext filterContext)
        {
            base.OnResultExecuted(filterContext);
        }

    }

}
