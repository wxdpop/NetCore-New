using System;
using System.Collections.Generic;
using System.Text;

namespace PXTNetCore.Cache
{
    /// <summary>
    /// Redis缓存过期时间（单位：秒）
    /// </summary>
    public class RedisExpireConst
    {
        /// <summary>
        /// 1月
        /// </summary>
        public const int OneMonth = 2592000;

        /// <summary>
        /// 一周
        /// </summary>
        public const int OneWeek = 604800;

        /// <summary>
        /// 1天
        /// </summary>
        public const int OneDay = 86400;

        /// <summary>
        /// 半天
        /// </summary>
        public const int HalfDay = 43200;

        /// <summary>
        /// 2小时
        /// </summary>
        public const int TwoHour = 7200;

        /// <summary>
        /// 1小时
        /// </summary>
        public const int OneHour = 3600;

        /// <summary>
        /// 半小时
        /// </summary>
        public const int HalfHour = 1800;

        /// <summary>
        /// 5分钟
        /// </summary>
        public const int FiveMinute = 300;



    }
}
