using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.DaneshRefah.CreditInquiryAccount.Models.SubModels
{
    public class ResultData
    {
        public List<InquiryAccountInfoResponse> InquiryAccountInfo { get; set; }

        public static ResultData Create(returnCreditInquiryAccountResponseServices response)
        {
            if (response?.inquiryAccountInfoResponses is null)
                return null;
            
            return new ResultData
            {
                InquiryAccountInfo = response.inquiryAccountInfoResponses.Any() ? response.inquiryAccountInfoResponses.Select(InquiryAccountInfoResponse.Set).ToList() : null                
            };
        }
    }
}
