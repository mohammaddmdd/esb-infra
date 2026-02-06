using System.Collections.Generic;

namespace Mediator.In.ModernBanking.TransactionCeilingInfo.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> Create(InputRequestModel inputRequestModel)
        {
            return new Dictionary<string, string>
             {
                   { "input.trxType", inputRequestModel.TransactionType },
                   { "input.transferType", inputRequestModel.TransferType }
             };
        }
    }
}
