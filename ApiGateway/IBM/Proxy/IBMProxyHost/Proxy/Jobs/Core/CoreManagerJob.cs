using IBMProxy.JobBases;
using IBMProxy.JobBases.Timer;
using Microsoft.Extensions.Logging;

namespace IBMProxy.Jobs.Core
{
    public class CoreManagerJob : Job<CoreManagerJob, CoreJobOptions>
    {
        public new const string JobName = "CoreMgrSrv";
        public CoreManagerJob(ILogger<Job<CoreManagerJob, CoreJobOptions>> logger,
            ITimerRunner<CoreJobOptions> timerProcessRunner, CoreJobOptions jobOptions)
            : base(logger,
                  timerProcessRunner,
				  "CoreMgrSrv",
				  jobOptions.StartTime,
				  jobOptions.Interval)
        { }
    }
}
