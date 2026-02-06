using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.CCA.RiskAssessment.Models
{
    public class OutputRequest
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                { "CustomerNumber", inputRequest.CustomerNumber}
            };
        }
    }
}
