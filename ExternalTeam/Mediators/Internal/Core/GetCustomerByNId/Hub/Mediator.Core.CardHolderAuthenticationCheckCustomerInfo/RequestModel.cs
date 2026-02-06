using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Core.CardHolderAuthenticationCheckCustomerInfo
{
    public class GeneralRequestModel
    {
        public string TransactionId { get; set; }
        public string MobileNumber { get; set; }
        public string CardNumber { get; set; }
        public string NationalId { get; set; }
    }
}
