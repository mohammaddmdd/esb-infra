using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.CCA.ScoringApiServices.Models
{
    public class OutputRequestModel
    {
        public static byte[] CreateRequest(InputRequestModel inputRequestModel)
        {
            return new 
            {
                processBusinessId = inputRequestModel.ProcessBusinessId,
                searchParameters = inputRequestModel.SearchParameters
            }.ToJson().ConvertToBytes();
        }

        public static void AddHeader(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("ScoringSubscriberBusinessId"))
            {
                dispatcherMessage.RequestHeaders.Add("ScoringSubscriberBusinessId", new[] { inputRequestModel.ScoringSubscriberBusinessId.ToString() });
            }
            else
            {
                dispatcherMessage.RequestHeaders["ScoringSubscriberBusinessId"] = new[] { inputRequestModel.ScoringSubscriberBusinessId.ToString() };
            }
        }
    }
    
}
