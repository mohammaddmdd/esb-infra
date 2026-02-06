using Microsoft.Extensions.Logging;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using System;


namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocument
{
    public class IssueDocumentContradictionSingleThreadLogicProcessor : SingleThreadProcessor<IssueDocumentContradictionJobOptions>
    {
        public IssueDocumentContradictionSingleThreadLogicProcessor(IServiceProvider services,
            ILogger<IssueDocumentContradictionSingleThreadLogicProcessor> logger, Options options)
                   : base(services, logger)
        {
            ServiceOptions = new IssueDocumentContradictionJobOptions
            {
                JobEnabled = options.Job.IssueDocumentContradiction.Enabled,
                JobName = IssueDocumentContradictionManagerJob.JobName,
                Interval = options.Job.IssueDocumentContradiction.Interval,
            };

            JobName = IssueDocumentContradictionManagerJob.JobName;
        }
    }
}
