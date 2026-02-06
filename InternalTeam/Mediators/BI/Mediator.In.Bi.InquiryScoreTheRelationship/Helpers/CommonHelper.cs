using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Bi.InquiryScoreTheRelationship.Helpers
{
    public class CommonHelper
    {
        public static void AddIfNotNull(DispatcherMessage dispatcherMessage, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dispatcherMessage.EndPointModel.QueryStrings.Add(propertyName, data);
        }
    }
}
