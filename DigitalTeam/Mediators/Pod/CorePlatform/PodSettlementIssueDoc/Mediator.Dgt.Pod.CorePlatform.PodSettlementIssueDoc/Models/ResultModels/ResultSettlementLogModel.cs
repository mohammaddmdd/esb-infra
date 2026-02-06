using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Helpers;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResultModels
{
    public class ResultSettlementLog
    {

        public bool? Success { get; set; }

        public string Message { get; set; }

        public string Date { get; set; }


        public static ResultSettlementLog Create(ResponseSettlementLog data , ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultSettlementLog()
            {
               Date = data.Date.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateFormat, logger),
               Message = data.Message,
               Success = data.Success
            };
        }

    }
}
