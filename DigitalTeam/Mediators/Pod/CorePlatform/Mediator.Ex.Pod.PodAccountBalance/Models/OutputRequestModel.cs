using Mediator.Ex.Pod.PodAccountBalance.Helper;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.PodAccountBalance.Models
{
    public class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>
            {
                { "userId", inputRequest.UserId.ToString() },
                { "wallet", inputRequest.Wallet.ToString() }

            };

            CommonHelper.CheckNotNull(queryString, inputRequest.CurrencyCode, "currencyCode");
            CommonHelper.CheckNotNull(queryString, inputRequest.Block, "block");

            return queryString;
        }
    }
}
