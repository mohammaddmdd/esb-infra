using System.Collections.Generic;

namespace Mediator.In.ModernBanking.TransactionCeiling.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> Create(InputRequestModel inputRequestModel)
        {
            return new Dictionary<string, string>
            {
                {"input.userAccessId", inputRequestModel.UserAccessId.ToString()},
                {"input.trxType", inputRequestModel.TransactionType.ToString()},
                {"input.transferType", inputRequestModel.TransferType.ToString()}
            };
        }
    }
}