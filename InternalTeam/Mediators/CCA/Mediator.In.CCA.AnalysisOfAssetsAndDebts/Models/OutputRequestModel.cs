using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.CCA.AnalysisOfAssetsAndDebts.Models
{
    public static class OutputRequestModel
    {
        public static void CreateRequest(DispatcherMessage dispatcherMessage, InputRequestModel request)
        {
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                   {"StaticGapReportId",request.ReportId}
                };
        }
    }
}