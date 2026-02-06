//using Microsoft.Extensions.Logging;

//namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler
//{
//    public class ActiveMqCustomRetryHandler : IActiveMqCustomRetryHandler
//    {
//        #region properties & constructors

//        private readonly IActiveMqHandler _activeMqHandler;
//        private readonly ILogger<ActiveMqCustomRetryHandler> _logger;

//        public ActiveMqCustomRetryHandler(IActiveMqHandler activeMqHandler, ILogger<ActiveMqCustomRetryHandler> logger)
//        {
//            _activeMqHandler = activeMqHandler;
//            _logger = logger;
//        }
//        #endregion

//        public void Handle(CustomRetry retry)
//        {
//            var queueName = retry.RetryCount <= retry.MaxAllowedRetry ?
//                retry.RetryQueuName : retry.PoisonedPillQueuName;

//            if (!_activeMqHandler.SendToQueue(retry.Message, queueName, retry.RequestId).Result)
//                _logger.LogError($"SomeThing went wrong in sending message - {queueName} Queue", $"RId- {retry.RequestId}");
//        }
//    }
//}
