using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;

namespace Mediator.In.CCA.ScoringGetLastDetails.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("ScoringSubscriberBusinessId"))
            {
                dispatcherMessage.RequestHeaders.Add("ScoringSubscriberBusinessId", new[] { inputRequestModel.ScoringSubscriberBusinessId.ToString() });
            }
            else
            {
                dispatcherMessage.RequestHeaders["ScoringSubscriberBusinessId"] = new[] { inputRequestModel.ScoringSubscriberBusinessId.ToString() };
            }

            dispatcherMessage.SecondaryBodyBytes = new
            {
                processBusinessId = inputRequestModel.ProcessBusinessId,
                searchParameters = inputRequestModel.SearchParameters
                .Select(parameter => new
                {
                    parameter.Name,
                    parameter.Value
                })
                .ToList(),
                status = inputRequestModel.Status
            }
            .ToSafeJson()
            .ConvertToBytes();
        }
    }
}