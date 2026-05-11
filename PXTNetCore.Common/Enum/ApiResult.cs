using System;
using System.ComponentModel;

namespace PXTNetCore.Common
{
    /// <summary>
    /// API返回消息基类
    /// </summary>
    public class ApiResult<T>
    {
        /// <summary>
        /// 接口业务状态
        /// </summary>
        public EnumApiStatus Status { get; set; }

        /// <summary>
        /// 消息状态说明
        /// </summary>
        public string Msg { get; set; }

        public T Data { get; set; }
    }
    /// <summary>
    /// API返回消息基类
    /// </summary>
    public class ApiResult : ApiResult<object>
    {
        public ApiResult()
        {

        }
        public ApiResult(EnumApiStatus status, string msg)
        {
            this.Status = status;
            this.Msg = msg;
        }

        public ApiResult(Exception ex)
        {
            this.Status = EnumApiStatus.BizError;
            this.Msg = ex.Message;
        }
    }
    public static class ApiResultExtend
    {
        public static ApiResult ToApiResultForApiStatus(this EnumApiStatus status, string Msg = "")
        {
            return new ApiResult
            {
                Msg = string.IsNullOrEmpty(Msg) ? status.GetEnumDescription() : Msg,
                Status = status
            };
        }
        public static ApiResult ToApiResult(this EnumApiStatus status, object data, string Msg = "")
        {
            return new ApiResult
            {
                Msg = string.IsNullOrEmpty(Msg) ? status.GetEnumDescription() : Msg,
                Status = status,
                Data = data
            };
        }

        public static ApiResult ToApiResultForBoolean(this bool obj, string Msg = "")
        {
            var Status = obj ? EnumApiStatus.BizOK : EnumApiStatus.BizError;
            return new ApiResult
            {
                Data = obj ? true : false,
                Msg = Msg == "" ? Status.GetEnumDescription(): Msg,
                Status = Status,
            };
        }
    }


    public enum EnumApiStatus
    {
        /// <summary>
        /// 操作成功
        /// </summary>
        [Description("EnumApiStatus.BizOK")]
        BizOK = 1,

        /// <summary>
        /// 操作失败
        /// </summary>
        [Description("EnumApiStatus.BizError")]
        BizError = -1,

        /// <summary>
        /// 接口参数Sign错误
        /// </summary>
        [Description("EnumApiStatus.ApiParamSignError")]
        ApiParamSignError = -2,

        /// <summary>
        /// 非法请求
        /// </summary>
        [Description("EnumApiStatus.ApiParamTokenError")]
        ApiParamTokenError = -3,

        /// <summary>
        /// 接口参数数据验证失败
        /// </summary>
        [Description("EnumApiStatus.ApiParamModelValidateError")]
        ApiParamModelValidateError = -4,

        /// <summary>
        /// 接口参数AppToken过期或不存在
        /// </summary>
        [Description("EnumApiStatus.ApiParamAppTokenExpire")]
        ApiParamAppTokenExpire = -5,

        /// <summary>
        /// 重复请求
        /// </summary>
        [Description("EnumApiStatus.ApiRepeatedAccess")]
        ApiRepeatedAccess = -6,

        /// <summary>
        /// 用户无权限访问
        /// </summary>
        [Description("EnumApiStatus.ApiUserUnauthorized")]
        ApiUserUnauthorized = -7,
        /// <summary>
        /// AppClient无权限访问
        /// </summary>
        [Description("EnumApiStatus.ApiAppClientUnauthorized")]
        ApiAppClientUnauthorized = -8,

        /// <summary>
        /// 用户未登录
        /// </summary>
        [Description("EnumApiStatus.ApiUserNotLogin")]
        ApiUserNotLogin = -9,

        /// <summary>
        /// 接口时间戳参数错误
        /// </summary>
        [Description("EnumApiStatus.ApiParamTimestampError")]
        ApiParamTimestampError = -10,
    }

}