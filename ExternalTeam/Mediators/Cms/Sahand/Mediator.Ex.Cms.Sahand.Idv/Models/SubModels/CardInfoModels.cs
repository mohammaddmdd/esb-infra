using Mediator.Ex.Cms.Sahand.Idv.Enums;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Ex.Cms.Sahand.Idv.Models.SubModels
{
    public class CardInfoInputRequest
    {
        [JsonProperty("pan")]
        public ulong? Pan { get; set; }

        [JsonProperty("expireDate")]
        public int? ExpireDate { get; set; }

        [JsonProperty("cvv2")]
        public int? Cvv2 { get; set; }

        public List<FailedResultData> Validate(List<FailedResultData> errorList)
        {
            if (Pan == null)
                errorList.Add(FailedResultData.Set(ErrorCode.REQUIRED_FIELD, "pan"));
            else if (Pan.ToString().Length < 16 || Pan.ToString().Length > 19)
                errorList.Add(FailedResultData.Set(ErrorCode.INVALID_LENGTH, "pan", Pan));
            if (ExpireDate == null)
                errorList.Add(FailedResultData.Set(ErrorCode.REQUIRED_FIELD, "expireDate"));
            else if (ExpireDate.ToString().Length != 6)
                errorList.Add(FailedResultData.Set(ErrorCode.INVALID_LENGTH, "expireDate", ExpireDate));
            else if (!PersianDateTimeHelper.TryParse(ExpireDate.ToString().PadRight(8, '1'), out _))
                errorList.Add(FailedResultData.Set(ErrorCode.INVALID_FORMAT, "expireDate", ExpireDate));

            return errorList;
        }
    }
}