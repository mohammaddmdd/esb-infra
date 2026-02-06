using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.CCA.GetByCustomerParamter.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            CreateBody(dispatcherMessage, inputRequestModel);
            AddHeader(dispatcherMessage, inputRequestModel);
        }

        private static void CreateBody(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            dispatcherMessage.SecondaryBodyBytes = new
            {
                processBusinessId = inputRequestModel.ProcessBusinessId,
                searchParameters = inputRequestModel.SearchParameters.Select(p => new { name = p.Name, value = p.Value }).ToList()
            }
            .ToSafeJson()
            .ConvertToBytes();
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
