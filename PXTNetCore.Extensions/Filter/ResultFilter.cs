//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;
//using Newtonsoft.Json;
//using System;
//using System.Text;
//using System.Threading.Tasks;
//using System.Web;

//namespace PXTNetCore.Extensions
//{
//    /// <summary>
//    /// 返回结果处理
//    /// </summary>
//    public class ResultFilter : ResultFilterAttribute
//    {
//        private ResponseModel _response;

//        private readonly SecurityAesUtil _securityAesUtil;

//        /// <summary>
//        /// 构造注入
//        /// </summary>
//        /// <param name="response"></param>
//        public ResultFilter(
//            ResponseModel response,
//            SecurityAesUtil securityAesUtil
//        )
//        {
//            this._response = response;
//            _securityAesUtil = securityAesUtil;
//        }

//        /// <summary>
//        /// 对Action结果进行封装返回
//        /// </summary>
//        /// <param name="context"></param>
//        public override void OnResultExecuting(ResultExecutingContext context)
//        {
//            Handle(context);
//        }

//        /// <summary>
//        /// 对Action结果进行封装返回(异步)
//        /// </summary>
//        /// <param name="context"></param>
//        /// <param name="next"></param>
//        /// <returns></returns>
//        public override async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
//        {
//            Handle(context);
//            await next();
//        }

//        /// <summary>
//        /// 结果处理
//        /// </summary>
//        /// <param name="context"></param>
//        private void Handle(ResultExecutingContext context)
//        {
//            int funWay = CommonUtil.ToInt(context.HttpContext.Request.Headers["FunWay"]);

//            if (context.Result == null)
//            {
//                _response.Data = string.Empty;
//            }
//            else if (context.Result is ContentResult)
//            {
//                _response.Data = (context.Result as ContentResult).Content;
//            }
//            else if (context.Result is JsonResult)
//            {
//                dynamic value = (context.Result as JsonResult).Value;
//                if (value.GetType() == typeof(ResponseModel))
//                {
//                    ResponseModel response = value;
//                    _response.Code = response.Code;
//                    _response.Data = response.Data;
//                    _response.Message = response.Message;
//                }
//                else
//                {
//                    _response.Data = (context.Result as JsonResult).Value;
//                }
//            }
//            else if (context.Result is ObjectResult)
//            {
//                ObjectResult objResult = (context.Result as ObjectResult);
//                _response.Data = objResult.Value;
//            }
//            else if (context.Result is FileContentResult)
//            {
//                // 文件下载
//                FileContentResult fcr = (context.Result as FileContentResult);
//                if (fcr.FileContents.Length > 0)
//                {
//                    if (!string.IsNullOrWhiteSpace(fcr.ContentType))
//                    {
//                        context.HttpContext.Response.ContentType = fcr.ContentType;
//                    }
//                    else
//                    {
//                        context.HttpContext.Response.ContentType = "application/octet-stream";
//                    }
//                    context.Result = null;
//                    context.HttpContext.Response.Headers.Add("Content-Length", fcr.FileContents.Length.ToString());
//                    context.HttpContext.Response.Headers.Add("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(fcr.FileDownloadName, Encoding.UTF8));
//                    context.HttpContext.Response.Headers.Add("Content-Transfer-Encoding", "binary");
//                    context.HttpContext.Response.Body.WriteAsync(fcr.FileContents);
//                    return;
//                }
//                else
//                {
//                    context.Result = null;
//                    context.HttpContext.Response.ContentType = "text/html;charset=utf-8";
//                    context.HttpContext.Response.WriteAsync("空");
//                    return;
//                }
//            }

//            context.Result = null;
//            context.HttpContext.Response.ContentType = "application/json;charset=utf-8";

//            var jsonSetting = new JsonSerializerSettings
//            {
//                ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver(),
//            };

//            jsonSetting.Converters.Add(new JsonLongConverter());


//            var json = JsonConvert.SerializeObject(_response, Formatting.None, jsonSetting);

//            if (funWay == (int)FunWayEnum.Encrypt)
//            {
//                var securityResult = _securityAesUtil.AesEncrypt(json);
//                json = JsonConvert.SerializeObject(securityResult, Formatting.None, jsonSetting);
//            }

//            context.HttpContext.Response.WriteAsync(json);
//        }
//    }
//}
