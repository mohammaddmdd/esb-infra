using Newtonsoft.Json;
using Mediator.Ex.MilitaryAdvocacy.CancelAccount.Models.SubModels;

namespace Mediator.Ex.MilitaryAdvocacy.CancelAccount.Models
{
    public class OutputRequest
    {
        [JsonProperty("blockedAmount")]
        public long? BlockedAmount { get; set; }

        [JsonProperty("advocacyDate")]
        public string AdvocacyDate { get; set; }

        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("person")]
        public PersonOutputRequest Person { get; set; }

        [JsonProperty("authorization")]
        public Authorization Authorization { get; set; }

        public static OutputRequest Create(InputRequest inputRequest,string username,string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(username)) return null;

            return new OutputRequest
            {
                BlockedAmount = inputRequest.BlockedAmount,
                AdvocacyDate = inputRequest.AdvocacyDate,
                AccountNumber = inputRequest.AccountNumber,
                Person = PersonOutputRequest.Set(inputRequest.Person),
                Authorization = Authorization.Set(username,password)
            };
        }
    }
}
