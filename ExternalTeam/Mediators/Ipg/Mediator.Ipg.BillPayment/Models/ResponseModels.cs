using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ipg.BillPayment.Models
{
    public class BillPaymentActionResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public long SeqNumber { get; set; }
        public long RefrenceNumber { get; set; }
        public string TransDate { get; set; }
        public string Result { get; set; }
    }
}
