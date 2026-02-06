using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.CIF.BillPaymentWithSepahAccount.End
{
    public class ResponseModel
    {
        public string ActualAmount { get; set; }
        public string AvailableAmount { get; set; }
        public string ResponseDateTime { get; set; }
    }
}
