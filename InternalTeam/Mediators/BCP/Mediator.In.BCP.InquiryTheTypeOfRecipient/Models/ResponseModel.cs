using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Mediator.In.BCP.InquiryTheTypeOfRecipient.Models.ResultModel;

namespace Mediator.In.BCP.InquiryTheTypeOfRecipient.Models
{
    internal class ResponseModel
    {
        public string RsCode { get; set; }
        public string Error { get; set; }
        public Dictionary<string, List<ResultItem>> ResultData { get; set; }
    }
}
