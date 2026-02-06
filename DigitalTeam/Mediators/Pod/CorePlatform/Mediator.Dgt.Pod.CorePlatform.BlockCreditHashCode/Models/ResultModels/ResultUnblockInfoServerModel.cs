using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Helpers;
using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Shared;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResultModels
{
    public class ResultUnblockInfoServer
    {
        public long? Id { get; set; }

        public string CreationDate { get; set; }

        public ResultUserServer Issuer { get; set; }

        public string Description { get; set; }

        public ResultLetterServer UnblockInfoLetter { get; set; }

        public string CancelDate { get; set; }

        public decimal? Amount { get; set; }

        public string UniqueId { get; set; }


        public static ResultUnblockInfoServer Create(ResponseUnblockInfoServer data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultUnblockInfoServer()
            {
                Id = data.Id,
                Amount = data.Amount,
                CancelDate = data.CancelDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                UniqueId = data.UniqueId,
                CreationDate = data.CreationDate.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat, logger).ToPersianDate(),
                Description = data.Description,
                Issuer = ResultUserServer.Create(data.Issuer),
                UnblockInfoLetter = ResultLetterServer.Create(data.UnblockInfoLetter, logger)


            };
        }
    }
}
