using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.CCA.GetLoanAssuranceRatioReportFile.Models
{
    public static class OutputRequestModel
    {
        public static void CreateRequest(DispatcherMessage dispatcherMessage, InputRequestModel request)
        {
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                   {"ReportId",request.ReportId},
                   {"ReportFileType",request.ReportFileType}
                };
        }
    }
}

