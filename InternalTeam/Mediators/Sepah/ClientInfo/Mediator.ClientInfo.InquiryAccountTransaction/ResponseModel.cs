using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.ClientInfo.InquiryAccountTransaction
{
    public class ResponseModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public bool ResultData { get; set; }
    }
}
