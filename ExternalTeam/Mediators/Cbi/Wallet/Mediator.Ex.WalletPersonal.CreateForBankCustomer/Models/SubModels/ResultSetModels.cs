
using Newtonsoft.Json;

namespace Mediator.Ex.WalletPersonal.CreateForBankCustomer.Models.SubModels
{
    public class ResultSet
    {
        [JsonProperty("output")]
        public ResponseOutput Output { get; set; }
    }
}
