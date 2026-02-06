using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.BCP.InquiryTypeList.Models
{
    internal class ResponseModel
    {
        public string RsCode { get; set; }
        public string Error { get; set; }
        public Dictionary<string, List<ResultItem>> ResultData { get; set; }
    }
}
