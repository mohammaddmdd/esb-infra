using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Charging.InquiryTransaction
{
    public class ResponseModel
    {
        public string ProductItems { get; set; }
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public string Error { get; set; }
        public string CompanyName { get; set; }
        public string CompanyNameEn { get; set; }
    }
}
