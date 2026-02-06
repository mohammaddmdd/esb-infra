using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.In.InquiryIbanCbi.Result
{
    public class ExtraResponseModel
    {
        public ExtraResponseModel()
        {
            ReferenceNumber = string.Empty;
            PaymentCode = string.Empty;
            RequestedIban = string.Empty;
        }
        public string ReferenceNumber { get; set; }
        public string PaymentCode { get; set; }
        public string RequestedIban { get; set; }
    }
}
