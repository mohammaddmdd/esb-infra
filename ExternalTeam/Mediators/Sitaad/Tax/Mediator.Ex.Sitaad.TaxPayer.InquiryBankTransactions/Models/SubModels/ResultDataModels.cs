using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Models.SubModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }
        public List<InquiryData> Details { get; set; }

        public static ResultData Create(List<Response> response, string referenceNumber)
        {
            return new ResultData
            {
                ReferenceNumber = referenceNumber,
                Details = response != null && response.Any() ? response.Select(InquiryData.Create).ToList() : null
            };
        }
    }

}
