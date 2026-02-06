using Mediator.Ex.Wallet.AccountBalance.Shares;
using System.Collections.Generic;

namespace Mediator.Ex.Wallet.AccountBalance.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;
            var output = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.AccountNo))
                output.Add(MediatorConst.AccountNo, inputRequest.AccountNo);

            return output;
        }
    }
}
