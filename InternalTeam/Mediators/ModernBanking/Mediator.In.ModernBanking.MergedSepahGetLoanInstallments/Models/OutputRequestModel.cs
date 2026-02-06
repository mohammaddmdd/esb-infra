using System.Collections.Generic;

namespace Mediator.In.ModernBanking.MergedSepahGetLoanInstallments.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> Create(InputRequestModel inputRequestModel)
        {
            return new Dictionary<string, string>
             {
                   { "input.contractNumber", inputRequestModel.ContractNumber },
                   { "input.bankCode", inputRequestModel.BankCode.ToString() }
             };
        }
    }
}
