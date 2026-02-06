using Mediator.Ex.WalletPersonal.CreateForBankCustomer.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.WalletPersonal.CreateForBankCustomer.Models
{
    public class Response
    {
        [JsonProperty("message")]
        public Message Message { get; set; }
    }        
}
