using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models.Pod
{
    public class InquiryPodDepositResponseTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public PodResultDataTest ResultData { get; set; }
    }
}
