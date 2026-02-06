using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTS.ProcessByQueue
{
    public class BTSGeneralListenerContainer : GeneralListenerContainer
    {
        private readonly BtsQueueRequestProcessor _processor;

        public BTSGeneralListenerContainer(ILogger<GeneralListenerContainer> logger, RRMConfiguration rrmConfiguration,
            IncomingQFilter incomingQFilter, QueueConfiguration queueConfiguration,
            NodeControlManager nodeControlManager, BtsQueueRequestProcessor processor)
            : base(logger, rrmConfiguration, incomingQFilter, queueConfiguration, null, nodeControlManager)
        {
            _processor = processor;
        }

        protected override async Task RequestProcess(IMessage message)
        {
			await _processor.Process(message);
        }
    }
}
