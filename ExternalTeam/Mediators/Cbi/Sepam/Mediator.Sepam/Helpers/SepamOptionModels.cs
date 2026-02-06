using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Sepam.Helpers
{
    public class SepamQueueConfig
    {
        public string QueueConnectionName { get; set; }

        public string ReadQueue { get; set; }

        public string WriteQueue { get; set; }        

        public string QueueUsername { get; set; }

        public string QueuePassword { get; set; }

        public static SepamQueueConfig Create(DispatcherMessage dispatcherMessage, string sepamAction)
        {
            if (string.IsNullOrWhiteSpace(sepamAction))
                return null;

            return new SepamQueueConfig
            {
                ReadQueue = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Sepam-{sepamAction}-ReadQueue"),
                WriteQueue = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Sepam-{sepamAction}-WriteQueue"),
                QueueUsername = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Sepam-{sepamAction}-QueueUsername"),
                QueuePassword = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Sepam-{sepamAction}-QueuePassword"),
                QueueConnectionName = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Sepam-{sepamAction}-QueueConnectionName")
            };
        }

        public static SepamQueueConfig Create(DispatcherMessage dispatcherMessage, string sepamAction, string sepamService)
        {
            if (string.IsNullOrWhiteSpace(sepamAction) || string.IsNullOrWhiteSpace(sepamService))
                return null;

            return new SepamQueueConfig
            {
                ReadQueue = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Sepam-{sepamAction}-{sepamService}-ReadQueue"),
                WriteQueue = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Sepam-{sepamAction}-{sepamService}-WriteQueue"),
                QueueUsername = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Sepam-{sepamAction}-{sepamService}-QueueUsername"),
                QueuePassword = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Sepam-{sepamAction}-{sepamService}-QueuePassword"),
                QueueConnectionName = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Sepam-{sepamAction}-{sepamService}-QueueConnectionName")
            };
        }
    }
}
