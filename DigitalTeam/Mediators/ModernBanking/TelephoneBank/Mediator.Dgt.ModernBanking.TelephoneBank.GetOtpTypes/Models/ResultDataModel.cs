using Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpTypes.Models.ResponseModels;
using Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpTypes.Models.ResultModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpTypes.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public List<ResultOtpType> OtpTypes { get; set; }

        public static ResultData Create(ResponseData data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = data.IssueNumber.ToSafeString(),
                OtpTypes = data.OtpTypes?.Select(ResultOtpType.Create).ToList()
            };
        }
    }
}