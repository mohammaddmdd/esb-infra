using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.IranianRanking.Gate.Helpers
{
    public class GateQueueConfig
    {
        public string QueueConnectionName { get; set; }
        public string ReadQueue { get; set; }
        public string WriteQueue { get; set; }
        public string QueueUsername { get; set; }
        public string QueuePassword { get; set; }

        public static GateQueueConfig Create(DispatcherMessage dispatcherMessage)
        {
            return new GateQueueConfig
            {
                ReadQueue = dispatcherMessage.GetConfig($"Ex-IranianRanking-Gate-ReadQueue"),
                WriteQueue = dispatcherMessage.GetConfig($"Ex-IranianRanking-Gate-WriteQueue"),
                QueueUsername = dispatcherMessage.GetConfig($"Ex-IranianRanking-Gate-QueueUsername"),
                QueuePassword = dispatcherMessage.GetConfig($"Ex-IranianRanking-Gate-QueuePassword"),
                QueueConnectionName = dispatcherMessage.GetConfig($"Ex-IranianRanking-Gate-QueueConnectionName")
            };
        }
    }
}