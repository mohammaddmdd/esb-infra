using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.CCA.GetByRequestId.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            CreateQueryStrings(dispatcherMessage, inputRequestModel);
            AddHeader(dispatcherMessage, inputRequestModel);
        }

        private static void CreateQueryStrings(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
                { "processBusinessId", inputRequestModel.ProcessBusinessId.ToString() },
                { "requestId", inputRequestModel.RequestId.ToString() }
            };
        }

        private static void AddHeader(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("ScoringSubscriberBusinessId"))
            {
                dispatcherMessage.RequestHeaders.Add("ScoringSubscriberBusinessId", [inputRequestModel.ScoringSubscriberBusinessId.ToString()]);
            }
            else
            {
                dispatcherMessage.RequestHeaders["ScoringSubscriberBusinessId"] = [inputRequestModel.ScoringSubscriberBusinessId.ToString()];
            }
        }
    }
}
