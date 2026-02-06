using IBMProxy.JobBases.SingleThreadProcessors;
using Microsoft.Extensions.Logging;

namespace IBMProxy.Jobs.ESB
{
    public class ESBSingleThreadLogicProcessor : SingleThreadProcessor<ESBJobOptions>
    {
        public ESBSingleThreadLogicProcessor(IServiceProvider services, ILogger<ESBSingleThreadLogicProcessor> logger, ESBJobOptions jobOptions)
           : base(services, logger)
        {
            ServiceOptions = jobOptions; 
            JobName = ESBManagerJob.JobName;
        }
	}
}
