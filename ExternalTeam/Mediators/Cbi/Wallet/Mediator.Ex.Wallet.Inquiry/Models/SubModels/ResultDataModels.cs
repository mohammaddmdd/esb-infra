using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.Wallet.Inquiry.Models.SubModels
{
    public class ResultData
    {
        public List<WalletResult> WalletResults { get; set; }

        public static ResultData Create(List<Response>  response)
        {
            if (response is null || !response.Any())
                return null;

            return new ResultData
            {
                WalletResults = response.Select(WalletResult.Create).ToList()
            };
        }
    }
}
