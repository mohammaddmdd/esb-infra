using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.JobBases.Timer;
using ServiceBus.ApiGateway.BTM.Notifications.Jobs;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.AsyncInquiries.Jobs;

public class AsyncInquiryTimerRunner : TimerRunner<AsyncInquiryOptions>
{
    public AsyncInquiryTimerRunner(ILogger<AsyncInquiryTimerRunner> logger, ISingleThreadProcessor<AsyncInquiryOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
        : base(logger, singleThreadProcessor, nodeControlManager) { }
}

public class AsyncInquiryRegisterFileTimerRunner : TimerRunner<AsyncInquiryRegisterFileOptions>
{
    public AsyncInquiryRegisterFileTimerRunner(ILogger<AsyncInquiryRegisterFileTimerRunner> logger, ISingleThreadProcessor<AsyncInquiryRegisterFileOptions> singleThreadProcessor, NodeControlManager nodeControlManager)
        : base(logger, singleThreadProcessor, nodeControlManager) { }
}
