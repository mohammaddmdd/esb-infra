using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using System;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.LoanSettlement
{
    public class LoanSettlementContradictionSingleThreadLogicProcessor : SingleThreadProcessor<LoanSettlementContradictionJobOptions>
    {
        public LoanSettlementContradictionSingleThreadLogicProcessor(IServiceProvider services,
            ILogger<LoanSettlementContradictionSingleThreadLogicProcessor> logger, Configs.Options options)
                   : base(services, logger)
        {
            ServiceOptions = new LoanSettlementContradictionJobOptions
            {
                JobEnabled = options.Job.LoanSettlementContradiction.Enabled,
                JobName = LoanSettlementContradictionManagerJob.JobName,
                Interval = options.Job.LoanSettlementContradiction.Interval,
            };

            JobName = LoanSettlementContradictionManagerJob.JobName;
        }
    }
}
