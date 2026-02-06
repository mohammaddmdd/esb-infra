using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ard.DoArdPayment
{
    class DoArdPaymentResponse
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string TransactionNumber { get; set; }
        public string DocNumber { get; set; }
    }
}
