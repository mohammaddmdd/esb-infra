
using Newtonsoft.Json;

namespace Mediator.Ex.WalletPersonal.CreateForBankCustomer.Models.SubModels
{
    public class ResponseOutput
    {
        [JsonProperty("walletInfo")]
        public WalletInfo WalletInfo { get; set; }
    }
}
