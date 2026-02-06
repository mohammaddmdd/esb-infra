using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Cms.CardHolderAuthenticationStart
{

    public class GeneralRequestModel
    {
        public string TransactionId { get; set; }
        public string MobileNumber { get; set; }
        public string CardNumber { get; set; }

        public (bool IsBadRequest, int RsCode) Validate()
        {
            if (string.IsNullOrWhiteSpace(TransactionId) || string.IsNullOrWhiteSpace(MobileNumber) || string.IsNullOrWhiteSpace(CardNumber))
                return (true, 1194);
            if ((TransactionId?.Length < 8 || TransactionId?.Length > 64) ||
                (MobileNumber?.Length != 11 || !MobileNumber.StartsWith("09")) ||
                (CardNumber?.Length < 16 || CardNumber?.Length > 19))
                return (true, 1038);

            return (false, 1);
        }

    }

}
