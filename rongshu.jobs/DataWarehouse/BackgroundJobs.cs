using Hangfire;
using Microsoft.Extensions.Hosting;
using PXTNetCore.Biz.Application.Interface;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rongshu.cps.jobs
{
    public class BackgroundJobs : IHostedService
    {
        private static NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            //job1
            _logger.Info($"Hangfire--------------------------Job:{JobIDConst.Job_Verify_Material_ID}注册开始--------------------------");
            //RecurringJob.AddOrUpdate<IDataWarehouseRedisServices>(JobIDConst.Job_Verify_Material_ID, x => x.ErpMaterialByCps(), Cron.Daily());
            //job2

            _logger.Info($"Hangfire--------------------------Job注册完毕--------------------------");
        }

        Task IHostedService.StopAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
