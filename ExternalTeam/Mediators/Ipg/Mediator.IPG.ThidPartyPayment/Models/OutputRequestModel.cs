using System.Collections.Generic;

namespace Mediator.IPG.ThidPartyPayment.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            return new Dictionary<string, string>()
            {
                {"merchantCode",inputRequest.MerchantCode.ToString()  },
                {"terminalCode",inputRequest.TerminalCode.ToString()  },
                {"cardnumber",inputRequest.CardNumber },
                {"pin2",inputRequest.Pin2 },
                {"cvv2", string.IsNullOrEmpty(inputRequest.Cvv2) ? null : inputRequest.Cvv2 },
                {"expireMonth", inputRequest.ExpireMonth == null ? "00" : inputRequest.ExpireMonth.ToString()  },
                {"expireYear", inputRequest.ExpireYear == null ? "00" : inputRequest.ExpireYear.ToString() },
                {"amount",  inputRequest.Amount.ToString() },
                {"company",inputRequest.Company.ToString()},
                {"email",inputRequest.Email },
                {"clientIP",inputRequest.ClientIP },
                {"loadCard","0" },
                {"terminal",(inputRequest.Terminal).ToString() },
                {"language","Fa" },
                {"transactionId",inputRequest.TransactionId },
                {"multiPaymentData",inputRequest.MultiPaymentData },
                {"transactionDate",inputRequest.TransactionDate },
                {"seqCounter","0" },
                {"destCommandID","0" },
                {"appName",inputRequest.AppName },
                {"cardHolderMobileNo",inputRequest.CardHolderMobileNo }

            };
        }
    }
}
