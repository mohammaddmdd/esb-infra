using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Helpers;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultSettlementLog
    {
        public bool? Success { get; set; }

        public string Message { get; set; }

        public string Date { get; set; }

        public static ResultSettlementLog Create(ResponseSettlementLog data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultSettlementLog()
            {
                Date = data.Date.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger),
                Message = data.Message,
                Success = data.Success
            };
        }
    }
}