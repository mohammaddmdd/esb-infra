using Apache.NMS;
using Microsoft.Extensions.Caching.Memory;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider.Interfaces;

namespace IBMProxyHost
{
	public class ActiveMqInitializer : IInitiateActiveMq
	{
		private readonly IActiveMqDynamicHandler _activeMqDynamicHandler;
		private readonly IMemoryCache _memoryCache;
		private readonly NodeControlManager nodeControlManager;
		private readonly QueueConfiguration _queueOption;

		public ActiveMqInitializer(IActiveMqDynamicHandler activeMqDynamicHandler,
								   QueueConfiguration QueueOption,
								   IMemoryCache memoryCache,
								   NodeControlManager nodeControlManager)
		{
			_activeMqDynamicHandler = activeMqDynamicHandler;
			_memoryCache = memoryCache;
			this.nodeControlManager = nodeControlManager;
			_queueOption = QueueOption;
		}

        public IReadOnlyCollection<string> ConsumerQueueNames => _activeMqDynamicHandler.MessageConsumers.Select(m => ((Apache.NMS.ActiveMQ.Commands.ActiveMQQueue)((Apache.NMS.ActiveMQ.MessageConsumer)m.Value).ConsumerInfo.Destination).QueueName).Distinct().ToList();

        public void Init()
		{
			_activeMqDynamicHandler.RecoveryInterval = TimeSpan.FromMilliseconds(_queueOption.SleepInBetweenRecoveryConnection);
			_activeMqDynamicHandler.MaxRecoveryTime = TimeSpan.FromSeconds(_queueOption.MaxRecoveryTimeConnection);
			_activeMqDynamicHandler.MaxRetryOnExepion = _queueOption.MaxRetryOnExepion;
			_activeMqDynamicHandler.AckMode = (AcknowledgementMode)_queueOption.AcknowledgementMode;
			_activeMqDynamicHandler.MemoryCache = _memoryCache;

			_activeMqDynamicHandler.CreateShareConnection(_queueOption.ConnectionUri, _queueOption.QueueUserName, _queueOption.QueuePassWord);
			_activeMqDynamicHandler.AddNodeControlManagerConsumer(nodeControlManager);
		}


		public void Release()
		{
			_activeMqDynamicHandler.ReleaseAmqObjects(new List<string> { nodeControlManager.GetNodeKey() });
		}
	}
}
