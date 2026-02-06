using IBMProxy.JobBases;
using IBMProxy.JobBases.Timer;
using Microsoft.Extensions.Logging;

namespace IBMProxy.Jobs.ESB
{
    public class ESBManagerJob : Job<ESBManagerJob, ESBJobOptions>
    {
        public new const string JobName = "ESBMgrSrv";
        public ESBManagerJob(ILogger<Job<ESBManagerJob, ESBJobOptions>> logger,
            ITimerRunner<ESBJobOptions> timerProcessRunner, ESBJobOptions jobOptions)
            : base(logger,
                  timerProcessRunner,
                  "ESBMgrSrv",
				  jobOptions.StartTime,
				  jobOptions.Interval)
        { }
    }
}
