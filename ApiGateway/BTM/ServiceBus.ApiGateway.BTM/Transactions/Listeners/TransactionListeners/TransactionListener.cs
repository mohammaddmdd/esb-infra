using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners
{
    public class TransactionListener : ListenerWithAcknowlegConfig<TransactionListener, BatchTransaction>
    {
        public TransactionListener(ILogger<TransactionListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
                : base(logger, options.Queues.TransactionInfo.SendAckBeforeProcess, "TransactionListener", serviceProvider,
                  options.Queues.TransactionInfo.MaxIncomingRequestCount,
                  options.Queues.TransactionInfo.MaxIncomingRequestCheckingInterval, nodeControlManager) { }
    }


    //public class TransactionListener1 : IMessageListener
    //{
    //    #region properties & constructors
    //    private readonly ILogger<TransactionListener> _logger;
    //    private readonly IServiceProvider _serviceProvider;
    //    private readonly Configs.Options _options;

    //    public TransactionListener(ILogger<TransactionListener> logger, IServiceProvider serviceProvider,
    //        IOptions<Configs.Options> options)
    //    {
    //        _logger = logger;
    //        _serviceProvider = serviceProvider;
    //        _options = options.Value;
    //    }
    //    #endregion
    //    public void OnMessage(IMessage message)
    //    {
    //        try
    //        {
    //            if (_options.Job.TransactionInfo.SendAckBeforeProcess)
    //            {
    //                message.Acknowledge();
    //                Task.Run(() => ProcessMessage(message)).Wait();
    //            }
    //            else
    //            {
    //                Task.Run(() => ProcessMessage(message)).Wait();
    //                message.Acknowledge();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex, $"TransactionListener OnMessage Error- {ex.Message}");
    //        }
    //    }

    //    private void ProcessMessage(IMessage message)
    //    {
    //        var textMessage = message as ITextMessage; 
    //        if (textMessage == null)
    //        {
    //            _logger.LogError($"TrxListener - recived message is not of type ITextMessage. Message value : {message}");
    //            return;
    //        }

    //        var requestId = textMessage.Properties["RequestId"]?.ToString() ?? "";

    //        using (LogContext.PushProperty("JobId", $"{requestId}_TrxListener"))
    //        {
    //            try
    //            {
    //                var batchTransaction = textMessage.Text.JsonDeserialize<BatchTransaction>();

    //                using (var scope = _serviceProvider.CreateScope())
    //                {
    //                    var processor = scope.ServiceProvider.GetRequiredService<IBatchTransactionProcessor>();
    //                    processor.Process(batchTransaction);
    //                }
    //            }
    //            catch (Exception ex)
    //            {
    //                _logger.LogError(ex, $@"Cid:{message.NMSCorrelationID} - Msg:{ex.Message}");
    //            }
    //        }
    //    }
    //}
}
