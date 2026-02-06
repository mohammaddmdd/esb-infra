using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.IBM.Queue.Consumer.IBMConsumers;
using ServiceBus.QueueProvider.Contract.IBM;
using IBM.XMS;

namespace ServiceBus.QueueProvider.IBM.Queue.Consumer.ConcurrentConsumer
{
    internal class IBMConcurrentConsumer : IBMConcurrentConsumerTemplateMethod
    {
        private readonly Action<object> _onMessage;

        public IBMConcurrentConsumer(ILogger logger, IBMConfig consumerConfig, IBMConnectionConfig connectionConfig, Action<object> OnMessage)
            : base(consumerConfig, connectionConfig, logger)
        {
            _onMessage = OnMessage;

            if (consumerConfig.IsBatch || OnMessage == null)
                ReadyToUse = false;
            else
                CreateConsumers();
        }

        protected override IBMConsumer CreateIbmConsumer(IBMConfig consumerConfig, string nameWithIndex)
        {
            return new IBMConsumer(nameWithIndex, ConnectionFactory, consumerConfig, _onMessage, Logger);
        }

        public override void Dispose()
        {
            try
            {
                base.Dispose();
            }
            catch (XMSException ex)
            {
                Logger.LogError(ex, $"error disposing IBMConcurrentConsumer. msg:{ex.Message}. Eextracted exception : {ex.ToString()}");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"error disposing IBMConcurrentConsumer. msg:{ex.Message}");
            }
        }
    }
}
