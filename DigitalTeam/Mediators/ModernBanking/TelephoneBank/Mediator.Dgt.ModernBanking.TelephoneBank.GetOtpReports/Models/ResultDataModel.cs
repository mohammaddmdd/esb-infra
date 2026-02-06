using Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpReports.Models.ResponseModels;
using Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpReports.Models.ResultModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpReports.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public List<ResultItem> Items { get; set; }

        public ResultAdditional Additional { get; set; }

        public static ResultData Create(ResponseOtpReportsData data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = data.IssueNumber.ToSafeString(),
                Items = data.Items?.Select(ResultItem.Create).ToList(),
                Additional = ResultAdditional.Create(data.Additional)
            };
        }
    }
}