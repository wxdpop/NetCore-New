using Microsoft.AspNetCore.Http;
using NPOI.HPSF;
using PXTNetCore.CommFramework;
using System;

namespace PXTNetCore.Auth
{
    public class SecurityHelper
    {

        /// <summary>
        /// 登录用户信息
        /// </summary>
        public static UserTicketDTO? CurrentUser
        {
            get
            {
                var user = new UserTicketDTO() { saasId = "auto" };
                if (HttpContextHelper.HttpContext != null)
                {
                    var userInfo = HttpContextHelper.HttpContext.Request.Headers["userInfo"].ToString();
                    if (!string.IsNullOrEmpty(userInfo))
                    {
                        user = System.Web.HttpUtility.UrlDecode(userInfo).FromJson<UserTicketDTO>();
                        if (user == null)
                            user = new UserTicketDTO() { saasId = "auto" };
                        return user;
                    }
                }
                return user;
            }
            set
            {
                //HttpContextHelper.HttpContext.Items["CurrentUser"] = value;
                //if(value != null)
                //{
                //    if(!string.IsNullOrEmpty(value.UserToken))
                //    {
                //        value.ExpirationAt = DateTime.Now.AddSeconds(TokenCacheSeconds);
                //        value.ToCache(GetUserTicketCacheKey(value.UserToken), TokenCacheSeconds);
                //    }
                //}
                //else
                //{
                //    var userTokenStr = HttpContextHelper.HttpContext.Request.Headers["usertoken"];
                //    if (!string.IsNullOrEmpty(userTokenStr))
                //    {
                //        var CacheKey = GetUserTicketCacheKey(userTokenStr);
                //        CacheKey.RemoveCache();
                //    }
                //}
            }
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}

