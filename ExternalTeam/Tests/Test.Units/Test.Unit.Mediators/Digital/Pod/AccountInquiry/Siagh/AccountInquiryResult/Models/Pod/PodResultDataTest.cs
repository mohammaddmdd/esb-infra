using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models.Pod
{
    public class PodResultDataTest
    {
        public string ReferenceNumber { get; set; }
        public int? Count { get; set; }
        public string Ott { get; set; }
        public PodResultInquiryPodDepositTest Result { get; set; }
    }
}
