using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Barat.Helpers
{
    public class BaratQueueConfig
    {
        public string QueueConnectionName { get; set; }

        public string ReadQueue { get; set; }

        public string WriteQueue { get; set; }        

        public string QueueUsername { get; set; }

        public string QueuePassword { get; set; }

        public static BaratQueueConfig Create(DispatcherMessage dispatcherMessage, string baratAction)
        {
            if (string.IsNullOrWhiteSpace(baratAction))
                return null;

            return new BaratQueueConfig
            {
                ReadQueue = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Barat-{baratAction}-ReadQueue"),
                WriteQueue = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Barat-{baratAction}-WriteQueue"),
                QueueUsername = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Barat-{baratAction}-QueueUsername"),
                QueuePassword = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Barat-{baratAction}-QueuePassword"),
                QueueConnectionName = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Barat-{baratAction}-QueueConnectionName")
            };
        }

        public static BaratQueueConfig Create(DispatcherMessage dispatcherMessage, string baratAction, string baratService)
        {
            if (string.IsNullOrWhiteSpace(baratAction) || string.IsNullOrWhiteSpace(baratService))
                return null;

            return new BaratQueueConfig
            {
                ReadQueue = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Barat-{baratAction}-{baratService}-ReadQueue"),
                WriteQueue = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Barat-{baratAction}-{baratService}-WriteQueue"),
                QueueUsername = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Barat-{baratAction}-{baratService}-QueueUsername"),
                QueuePassword = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Barat-{baratAction}-{baratService}-QueuePassword"),
                QueueConnectionName = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Barat-{baratAction}-{baratService}-QueueConnectionName")
            };
        }
    }
}
