using Mediator.In.CCA.AnalysisOfAssetsAndDebts.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.CCA.AnalysisOfAssetsAndDebts.Helper
{
    public class CommonHelper
    {
        public static void SetRequestHeaders(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {

            if (!dispatcherMessage.RequestHeaders.ContainsKey("ScoringSubscriberBusinessId"))
            {
                dispatcherMessage.RequestHeaders.Add("ScoringSubscriberBusinessId", new[] { inputRequestModel.ReportId });
            }
            else
                dispatcherMessage.RequestHeaders["ScoringSubscriberBusinessId"] = new[] { inputRequestModel.ReportId };
        }
    }
}
