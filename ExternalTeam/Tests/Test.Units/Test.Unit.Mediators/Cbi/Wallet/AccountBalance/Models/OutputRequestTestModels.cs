
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Shared;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models
{
    public class OutputRequestTest
    {
        public static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest is null) return null;
            var output = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.AccountNo))
                output.Add(WalletConst.AccountNo, inputRequest.AccountNo);

            return output;
        }
    }
}
