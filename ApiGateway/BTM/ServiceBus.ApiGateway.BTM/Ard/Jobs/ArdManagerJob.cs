using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators.JobEnrollment;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Ard.Jobs
{
    public class ArdManagerJob : Job<ArdManagerJob, ArdJobOptions>, INodeJob
    {
        public new const string JobName = "ArdMgrSrv";
        public ArdManagerJob(ILogger<Job<ArdManagerJob, ArdJobOptions>> logger,
            ITimerRunner<ArdJobOptions> timerProcessRunner, Options options) 
            : base(logger,
                  timerProcessRunner,
                  "ArdMgrSrv",
                  options.Job.Ard.StartTime,
                  options.Job.Ard.Interval) { }
       


        //private async Task<bool> RemoveTransactionFromCache(Transaction transaction)
        //{
        //    try
        //    {
        //        var result = await _redis.Db0.RemoveAsync($"ArdToken:{transaction.ClientId}:{transaction.TransactionId.ToLowerInvariant()}");
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, ex.Message);
        //        return false;
        //    }
        //}
    }
}
