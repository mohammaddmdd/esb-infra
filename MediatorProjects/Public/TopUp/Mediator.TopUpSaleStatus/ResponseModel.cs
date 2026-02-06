using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.TopUpSaleStatus
{
    public class ResponseModel
    {
        public string ErrorMsg { get; set; }
        public string Message { get; set; }
        public string Result { get; set; }
        public string TransactionID { get; set; }
    }
}
