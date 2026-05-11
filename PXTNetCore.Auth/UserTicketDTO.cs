using System;
using System.Collections.Generic;

namespace PXTNetCore.Auth
{
    public class UserTicketDTO
    {
        //public object id { get; set; }
        //public object corporationId { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string salt { get; set; }
        public string nickName { get; set; }
        /// <summary>
        /// userSource+phone
        /// </summary>
        public string accountId { get; set; }
        public string accountPassword { get; set; }
        public string phone { get; set; }
        /// <summary>
        /// 手机号对应的国家号
        /// </summary>
        public string stateCode { get; set; }
        public string email { get; set; }
        /// <summary>
        /// 用户来源1:钉钉h5
        /// </summary>
        public int? userSource { get; set; }
        public string openId { get; set; }
        /// <summary>
        /// 钉钉unionId
        /// </summary>
        public string unionId { get; set; }
        /// <summary>
        /// 钉钉UserId
        /// </summary>
        public string userId { get; set; }
        /// <summary>
        /// saasUserID
        /// </summary>
        public string saasId { get; set; }
        public bool? isDelete { get; set; }
        /// <summary>
        /// 是否是部门的主管
        /// </summary>
        public bool? leader { get; set; }
        public string createDate { get; set; }
        public string updateDate { get; set; }
        /// <summary>
        /// 用户状态:1启用,2禁用,
        /// </summary>
        public int? accountStatus { get; set; }
        /// <summary>
        /// 登录token
        /// </summary>
        public string token { get; set; }
        //public object userInfo { get; set; }
        //public object roles { get; set; }
    }

}
