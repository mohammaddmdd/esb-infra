using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.CorePlatform.InquiryPodAccount.Business.Models.ResponseDataModels
{
    public class ResponseData
    {
        public string ReferenceNumber { get; set; }
        public int Count { get; set; }
        public string Ott { get; set; }
        public ResponsePodAccount PodAccount { get; set; }
    }
}
