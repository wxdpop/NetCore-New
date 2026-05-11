using Hangfire;
using Hangfire.Annotations;
using Microsoft.Extensions.Caching.Distributed;
using NPOI.SS.Formula.Functions;
using PXTNetCore.Cache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Cps.Jods.ToHangfire
{
    public static class JobsProvider
    {
        /// <summary>
        /// 
        /// </summary>
        private static string JobIdKey = "JobIdKey:";
        /// <summary>
        /// 通过Key删除旧Job
        /// </summary>
        /// <param name="key">Redis Key</param>
        /// <returns></returns>
        public static async Task RemoveOldJob(string job_id_cacheKey)
        {
            var key = JobIdKey + job_id_cacheKey;
            var jobId = await RedisCacheManager.GetStringAsync<string>(key);
            if (!string.IsNullOrWhiteSpace(jobId))
                BackgroundJob.Delete(jobId); 
            await RedisCacheManager.DelStringAsync(key);
        }
        /// <summary>
        ///  添加延时Job （延迟任务执行：不是马上调用方法，而是设定一个未来时间点再来执行）
        /// </summary>
        /// <param name="methodCall"></param>
        /// <param name="next_trigger">下次执行时间</param>
        /// <param name="job_id_cacheKey">自定义key用来缓存jobID</param>
        /// <returns></returns>
        public static async void AddJobByScheduleAsync<T>([InstantHandle][NotNull] Expression<Action<T>> methodCall, DateTimeOffset next_trigger, string job_id_cacheKey)
        {
            var jobId = BackgroundJob.Schedule<T>(methodCall, next_trigger);
            await RedisCacheManager.SetStringAsync(JobIdKey + job_id_cacheKey, jobId);
        }
        /// <summary>
        /// 添加延时Job （延迟任务执行：不是马上调用方法，而是设定一个未来时间点再来执行）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="methodCall"></param>
        /// <param name="next_trigger"></param>
        /// <param name="job_id_cacheKey"></param>
        /// <returns></returns>
        public static async Task AddJobByScheduleAsync<T>([InstantHandle][NotNull] Expression<Func<T, Task>> methodCall, DateTimeOffset next_trigger, string job_id_cacheKey)
        {
            var jobId = BackgroundJob.Schedule<T>(methodCall, next_trigger);
            await RedisCacheManager.SetStringAsync(JobIdKey + job_id_cacheKey, jobId);
        }
        /// <summary>
        /// 即时job（即发即弃作业仅执行一次，并且几乎在创建后 立即执行。）
        /// </summary>
        /// <param name="methodCall"></param>
        /// <param name="job_id_cacheKey"></param>
        /// <returns></returns>
        public static async Task AddJobByEnqueue<T>([InstantHandle][NotNull] Expression<Action<T>> methodCall, string job_id_cacheKey)
        {
            var jobId = BackgroundJob.Enqueue<T>(methodCall);
            await RedisCacheManager.SetStringAsync(JobIdKey + job_id_cacheKey, jobId);
        }
        /// <summary>
        /// 重复作业任务 在指定的CRON 计划中触发多次。
        /// </summary>
        /// <param name="recurringJobId">自定义JobId</param>
        /// <param name="methodCall"></param>
        /// <param name="cronExpression">Cron.Daily (Cron表达式 默认可传Cron.Daily)</param>
        /// <returns></returns>
        public static void AddJobByRecurringJob([NotNull] string recurringJobId, [InstantHandle][NotNull] Expression<Action> methodCall, [NotNull] Func<string> cronExpression)
        {
            RecurringJob.AddOrUpdate(recurringJobId, methodCall, cronExpression);
        }
        /// <summary>
        /// 删除重复作业任务 
        /// </summary>
        /// <param name="recurringJobId">自定义JobId</param>
        public static void DelRecurringJob([NotNull] string recurringJobId)
        {
            RecurringJob.RemoveIfExists(recurringJobId);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="job_id_cacheKey">自定义key用来缓存jobID</param>
        /// <param name="ParentJobId">父任务Id</param>
        /// <param name="methodCall"></param>
        /// <returns></returns>
        public static async Task AddJobByContinueJobWith([NotNull]string job_id_cacheKey,[NotNull] string ParentJobId, [InstantHandle][NotNull] Expression<Action> methodCall)
        {
            var jobId = BackgroundJob.ContinueJobWith(ParentJobId, methodCall);
            await RedisCacheManager.SetStringAsync(JobIdKey + job_id_cacheKey, jobId);
        }
    }
}
