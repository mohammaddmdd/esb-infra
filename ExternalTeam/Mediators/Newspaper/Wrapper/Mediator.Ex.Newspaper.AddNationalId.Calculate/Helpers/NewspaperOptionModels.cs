using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Newspaper.AddNationalId.Calculate.Helpers
{
    public class NewspaperOption
    {
        public string QueueConnectionName { get; set; }

        public string ReadQueue { get; set; }

        public string WriteQueue { get; set; }        

        public string QueueUsername { get; set; }

        public string QueuePassword { get; set; }

        public static NewspaperOption Create(DispatcherMessage dispatcherMessage, string action)
        {
            if (string.IsNullOrWhiteSpace(action))
                return null;

            return new NewspaperOption
            {
                ReadQueue = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Npn-{action}-ReadQueue"),
                WriteQueue = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Npn-{action}-WriteQueue"),
                QueueUsername = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Npn-{action}-QueueUsername"),
                QueuePassword = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Npn-{action}-QueuePassword"),
                QueueConnectionName = CommonHelper.GetConfig(dispatcherMessage, $"Ex-Npn-{action}-QueueConnectionName")
            };
        }
    }
}
