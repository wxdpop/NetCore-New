using NLog;
using System;
using System.Threading.Tasks;

namespace PXTNetCore.Cache
{
    public static class RedisCacheManager
    {
        private static NLog.Logger logger = NLog.LogManager.GetCurrentClassLogger();

        /// <summary>
        /// 缓存默认 一周
        /// </summary>
        public const int CacheDefaultExpired = 604800;

        /// <summary>
        /// key单独存放
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cacheKey"></param>
        /// <param name="dataGetter"></param>
        /// <param name="expiredSeconds"></param>
        /// <returns></returns>
        public static T GetRedisCache<T>(this string cacheKey, Func<T> dataGetter, int expiredSeconds = 0)
        {
            T data = default(T);
            expiredSeconds = expiredSeconds <= 0 ? CacheDefaultExpired : expiredSeconds;
            try
            {
                data = RedisHelper.CacheShell<T>(cacheKey, expiredSeconds, dataGetter);
            }
            catch (Exception ex)
            {
                logger.Error($"【CSRedis】CacheShell出错！Key:{cacheKey}错误:{ex.ToString()}");
                data = dataGetter();
            }
            return data;
        }

        /// <summary>
        /// key单独存放
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cacheKey"></param>
        /// <param name="dataGetter"></param>
        /// <param name="expiredSeconds"></param>
        /// <returns></returns>
        public async static Task<T> GetRedisCacheAsync<T>(this string cacheKey, Func<Task<T>> dataGetter, int expiredSeconds = 0)
        {
            T data = default(T);
            expiredSeconds = expiredSeconds <= 0 ? CacheDefaultExpired : expiredSeconds;
            try
            {
                data = await RedisHelper.CacheShellAsync<T>(cacheKey, expiredSeconds, dataGetter);
            }
            catch (Exception ex)
            {
                logger.Error($"【CSRedis】CacheShellAsync Key:{cacheKey}错误:{ex.ToString()}");
                data = await dataGetter();
            }
            return data;
        }

        /// <summary>
        /// 通过 key  field 存贮到hash集合中 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cacheKey"></param>
        /// <param name="dataGetter"></param>
        /// <param name="expiredSeconds"></param>
        /// <returns></returns>
        public static T GetRedisHashCache<T>(string cacheKey, string field, Func<T> dataGetter, int expiredSeconds = 0)
        {
            T data = default(T);
            expiredSeconds = expiredSeconds <= 0 ? CacheDefaultExpired : expiredSeconds;
            try
            {
                data = RedisHelper.CacheShell<T>(cacheKey, field, expiredSeconds, dataGetter);
            }
            catch (Exception ex)
            {
                logger.Error($"【CSRedis】CacheShell Hash > Key:{cacheKey} field:{field}错误:{ex.ToString()}");
                data = dataGetter();
            }
            return data;
        }

        /// <summary>
        /// 通过 key  field 存贮到hash集合中  异步方法
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="cacheKey"></param>
        /// <param name="field"></param>
        /// <param name="dataGetter"></param>
        /// <param name="expiredSeconds"></param>
        /// <returns></returns>
        public async static Task<T> GetRedisHashCacheAsync<T>(string cacheKey, string field, Func<Task<T>> dataGetter, int expiredSeconds = 0)
        {
            T data = default(T);
            expiredSeconds = expiredSeconds <= 0 ? CacheDefaultExpired : expiredSeconds;
            try
            {
                data = await RedisHelper.CacheShellAsync(cacheKey, field, expiredSeconds, dataGetter);
            }
            catch (Exception ex)
            {
                logger.Error($"【CSRedis】CacheShell Hash > Key:{cacheKey} field:{field}错误:{ex.ToString()}");
                data = await dataGetter();
            }
            return data;
        }


        /// <summary>
        /// 添加字符串类型 缓存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="t"></param>
        /// <param name="expiredSeconds"></param>
        /// <returns></returns>
        public async static Task SetStringAsync<T>(string key, T t, int expiredSeconds = 0)
        {
            expiredSeconds = expiredSeconds <= 0 ? CacheDefaultExpired : expiredSeconds;
            await RedisHelper.SetAsync(key, t, expiredSeconds);
        }


        /// <summary>
        /// 获取单个字符串类型 缓存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public async static Task<T> GetStringAsync<T>(string key)
        {
            return await RedisHelper.GetAsync<T>(key);
        }


        /// <summary>
        /// 删除单个字符串类型 缓存
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public async static Task DelStringAsync(string key)
        {
            await RedisHelper.DelAsync(key);
        }

    }
}
