using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;

namespace ServiceBus.ApiGateway.BTM.Notifications.Jobs
{
    public class AsyncReqSingleThreadLogicProcessor : SingleThreadProcessor<AsyncReqOptions>
    {
        public AsyncReqSingleThreadLogicProcessor(IServiceProvider services, ILogger<AsyncReqSingleThreadLogicProcessor> logger, Options options)
           : base(services, logger)
        {
            ServiceOptions = new AsyncReqOptions
            {
                JobEnabled = options.Job.AsyncReq.Enabled,
                JobName = AsyncReqJob.JobName,
                SymmetricKey = options.Esb.SymmetricKey,
                Interval = options.Job.AsyncReq.Interval,                  
                MaxTransactionsPerJob = options.Job.AsyncReq.MaxTransactionsPerJob, 
                CareTime = options.Job.AsyncReq.CareTime, 
                CareDate = options.Job.AsyncReq.CareDate, 
                AsyncCareDate = options.Job.AsyncReq.AsyncCareDate,

            };

            JobName = AsyncReqJob.JobName;
        }
    }
}