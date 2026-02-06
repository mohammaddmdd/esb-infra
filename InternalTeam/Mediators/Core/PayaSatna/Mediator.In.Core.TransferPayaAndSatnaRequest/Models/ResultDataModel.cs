using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.TransferPayaAndSatnaRequest.Models
{
    public class ResultDataModel
    {
        public string EndToEndId { get; set; }
        public string TransactionId { get; set; }
        public string TransactionDate { get; set; }

        public static ResultDataModel Create(ACHSatnaRequestReturnVO response, DispatcherMessage dispatcherMessage)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                EndToEndId = response.AchSatnaRequestResultVO?.EndToEndId,
                TransactionId = dispatcherMessage.GetExtraValue<string>("TransactionId"),
                TransactionDate = response.requestDateTime,
            };
        }
    }
}


