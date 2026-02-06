using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Cms.InquiryIbanByCardNumber.Models.InquiryPodAccountModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }
        public int Count { get; set; }
        public string Ott { get; set; }
        public ResultPodAccount PodAccount { get; set; }
    }
}
