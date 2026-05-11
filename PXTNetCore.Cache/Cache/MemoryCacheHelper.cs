using System;
using Microsoft.Extensions.Caching.Memory;

namespace PXTNetCore.Cache
{
    /// <summary>
    /// 缓存帮助类
    /// </summary>
    public static class MemoryCacheHelper
    {
        private static MemoryCache cache = new MemoryCache(new MemoryCacheOptions());

        /// <summary>
        /// 获取缓存值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="funSet"></param>
        /// <param name="expirationSeconds"></param>
        /// <returns></returns>
        public static T FromCache<T>(this string key, Func<T> funSet = null, double expirationSeconds = 3600)
        {
            T value = default(T);
            if(key != null)
            {
                if (cache.TryGetValue(key, out value))
                {
                    return value;
                }
                else if(funSet != null)
                {
                    value = funSet();
                    ToCache(value, key, DateTime.Now.AddSeconds(expirationSeconds));
                }
            }
            return value;
        }

        /// <summary>
        /// 设置缓存值
        /// </summary>
        /// <param name="value"></param>
        /// <param name="key"></param>
        /// <param name="expirationSeconds"></param>
        public static void ToCache(this object value, string key, double expirationSeconds = 3600)
        {
            ToCache(value, key, DateTime.Now.AddSeconds(expirationSeconds));
            //cache.Set(key, value, new MemoryCacheEntryOptions
            //{
            //    SlidingExpiration = TimeSpan.FromSeconds(expirationSeconds)
            //});
        }
        /// <summary>
        /// 设置缓存值
        /// </summary>
        /// <param name="value"></param>
        /// <param name="key"></param>
        /// <param name="expirationAt"></param>
        public static void ToCache(this object value, string key, DateTime expirationAt)
        {
            cache.Set(key, value, new MemoryCacheEntryOptions
            {
                AbsoluteExpiration = expirationAt
            });
        }

        /// <summary>
        /// 修改缓存时间
        /// </summary>
        /// <param name="key"></param>
        /// <param name="expirationSeconds"></param>
        public static void KeyExpire(this string key, double expirationSeconds = 3600)
        {
            var value = FromCache<object>(key);
            ToCache(value, key, expirationSeconds);
        }

        /// <summary>
        /// 删除缓存
        /// </summary>
        /// <param name="key"></param>
        public static void RemoveCache(this string key)
        {
            cache.Remove(key);
        }
        
    }

}
