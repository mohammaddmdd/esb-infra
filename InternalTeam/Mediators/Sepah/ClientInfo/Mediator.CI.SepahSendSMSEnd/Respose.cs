using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.CI.SepahSendSMSEnd
{
    class Respose
    {
        public string RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }


    }

    public class ErrorItem
    {
        public string RsCode { get; set; }
        public string ErrorMessage { get; set; }
    }

}
