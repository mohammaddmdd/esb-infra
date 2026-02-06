using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Models
{
    public class InquiryPodDepositResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public PodResultData ResultData { get; set; }
    }
}
