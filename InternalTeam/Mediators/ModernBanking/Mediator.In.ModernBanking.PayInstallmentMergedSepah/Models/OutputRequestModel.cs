using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.ModernBanking.PayInstallmentMergedSepah.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> GenerateRequestBody(InputRequest inputRequest)
        {
            return new Dictionary<string, string>
            {
                {"contractNumber",inputRequest.ContractNumber  },
                {"bankCode", inputRequest.BankCode.ToString()},
                {"sourceDepositNumber ", inputRequest.SourceDepositNumber },
                {"amount", inputRequest.Amount},
            };
        }
    }
}
