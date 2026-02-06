
using Newtonsoft.Json;

namespace Mediator.Ex.WalletPersonal.CreateForBankCustomer.Models.SubModels
{
    public class WalletInfo
    {
        [JsonProperty("walletNo")]
        public string WalletNo { get; set; }
    }
}
