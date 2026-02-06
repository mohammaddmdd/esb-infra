using System.Collections.Generic;
using Mediator.Ex.Wallet.AccountStatement.Shared;

namespace Mediator.Ex.Wallet.AccountStatement.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;
            var output = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.AccountNo))
                output.Add(WalletConst.AccountNo, inputRequest.AccountNo);

            if (!string.IsNullOrWhiteSpace(inputRequest.FromDate.ToString()))
                output.Add(WalletConst.FromDate, inputRequest.FromDate.ToString());

            if (!string.IsNullOrWhiteSpace(inputRequest.ToDate.ToString()))
                output.Add(WalletConst.ToDate, inputRequest.ToDate.ToString());

            if (!string.IsNullOrWhiteSpace(inputRequest.PageNo.ToString()))
                output.Add(WalletConst.PageNo, inputRequest.PageNo.ToString());            

            return output;
        }
    }
}
