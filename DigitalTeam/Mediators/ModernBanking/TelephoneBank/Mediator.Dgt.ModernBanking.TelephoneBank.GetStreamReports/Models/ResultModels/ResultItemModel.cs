using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models.ResultModels
{
    public class ResultItem
    {
        public string PhoneNumber { get; set; }

        public long? Type { get; set; }

        public string Status { get; set; }

        public string ReferenceNumber { get; set; }

        public string CreatedDate { get; set; }

        public string UpdatedDate { get; set; }

        public static ResultItem Create(ResponseItem data)
        {
            if (data == null)
                return null;

            return new ResultItem()
            {
                PhoneNumber = data.PhoneNumber,
                Status = data.Status,
                Type = data.Type,
                UpdatedDate = data.UpdatedDate,
                CreatedDate = data.CreatedDate,
                ReferenceNumber = data.IssueNumber.ToSafeString()
            };
        }
    }
}