using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.Contradictions.Jobs.IssueDocForPasargadToPod
{
    public class IssueDocForPasargadToPodContradictionSingleThreadLogicProcessor : SingleThreadProcessor<IssueDocForPasargadToPodContradictionJobOptions>
    {
        public IssueDocForPasargadToPodContradictionSingleThreadLogicProcessor(IServiceProvider services,
            ILogger<IssueDocForPasargadToPodContradictionLogicProcessor> logger, Options options)
                   : base(services, logger)
        {
            ServiceOptions = new IssueDocForPasargadToPodContradictionJobOptions
            {
                JobEnabled = options.Job.IssueDocForPasargadToPodContradiction.Enabled,
                JobName = IssueDocForPasargadToPodContradictionManagerJob.JobName,
                Interval = options.Job.IssueDocForPasargadToPodContradiction.Interval,
            };

            JobName = IssueDocForPasargadToPodContradictionManagerJob.JobName;
        }
    }
}
