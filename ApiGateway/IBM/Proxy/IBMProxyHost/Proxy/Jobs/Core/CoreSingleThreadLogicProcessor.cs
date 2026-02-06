using IBMProxy.JobBases.SingleThreadProcessors;
using Microsoft.Extensions.Logging;

namespace IBMProxy.Jobs.Core
{
    public class CoreSingleThreadLogicProcessor : SingleThreadProcessor<CoreJobOptions>
    {
        public CoreSingleThreadLogicProcessor(IServiceProvider services, ILogger<CoreSingleThreadLogicProcessor> logger, CoreJobOptions jobOptions)
           : base(services, logger)
        {
            ServiceOptions = jobOptions; 
            JobName = CoreManagerJob.JobName;
        }
	}
}
