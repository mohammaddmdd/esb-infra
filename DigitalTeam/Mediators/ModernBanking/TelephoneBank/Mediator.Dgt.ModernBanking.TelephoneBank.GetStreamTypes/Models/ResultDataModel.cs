using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamTypes.Models.ResponseModels;
using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamTypes.Models.ResultModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamTypes.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public List<ResultStreamType> StreamTypes { get; set; }

        public static ResultData Create(ResponseData data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = data.IssueNumber.ToSafeString(),
                StreamTypes = data.Values?.Select(ResultStreamType.Create).ToList()
            };
        }
    }
}