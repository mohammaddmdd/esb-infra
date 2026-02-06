using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models.ResponseModels;
using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models.ResultModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public List<ResultItem> Items { get; set; }

        public ResultAdditional Additional { get; set; }

        public static ResultData Create(ResponseData data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = data.IssueNumber.ToSafeString(),
                Additional = ResultAdditional.Create(data.Additional),
                Items = data.Items?.Select(ResultItem.Create).ToList()
            };
        }
    }
}