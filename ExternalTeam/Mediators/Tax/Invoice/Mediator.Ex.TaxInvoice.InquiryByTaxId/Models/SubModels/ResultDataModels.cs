using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.TaxInvoice.InquiryByTaxId.Models.SubModels
{
    public class ResultData
    {
        public List<InquiryResult> InquiryResults { get; set; }
        public static ResultData Create(List<Response> response)
        {
            if (response is null || !response.Any())
                return null;

            return new ResultData
            {
                InquiryResults = response.Select(InquiryResult.Create).ToList()
            };
        }
    }
}