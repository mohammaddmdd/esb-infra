using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResultModels
{
    public class ResultUnBlockInfo
    {
        public long? Id { get; set; }

        public string CreationDate { get; set; }

        public ResultIssuer Issuer { get; set; }

        public string Description { get; set; }

        public string CancelDate { get; set; }

        public decimal? Amount { get; set; }

        public string TransactionId { get; set; }

        public static ResultUnBlockInfo Create(ResponseUnBlockInfo data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultUnBlockInfo()
            {
                Id = data.Id,
                Amount = data.Amount,
                CancelDate = data.CancelDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                TransactionId = data.UniqueId,
                CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                Description = data.Description,
                Issuer = ResultIssuer.Create(data.Issuer)
            };
        }
    }
}
