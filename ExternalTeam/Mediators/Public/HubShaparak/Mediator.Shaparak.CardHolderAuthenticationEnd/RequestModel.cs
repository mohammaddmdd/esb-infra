using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Shaparak.CardHolderAuthenticationEnd
{
    public class GeneralRequestModel
    {
        public GeneralRequestModel()
        {
            CustomerType = null;
        }
        public string TransactionId { get; set; }
        public string MobileNumber { get; set; }
        public string CardNumber { get; set; }
        public string NationalId { get; set; }
        public CustomerType? CustomerType { get; set; }
    }
}