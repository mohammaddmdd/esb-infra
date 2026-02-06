using Newtonsoft.Json;

namespace Mediator.In.Hamyari.DefinitionDeskBudget.Models
{
    public class HamyariRequestModel
    {
        [JsonProperty("expireDate")]
        public string ExpireDate { get; set; }

        [JsonProperty("expireTime")]
        public string ExpireTime { get; set; }

        private string description;
        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description
        {
            get => description;
            set => description = string.IsNullOrEmpty(value) ? null : value;
        }

        [JsonProperty("deskCode")]
        public string DeskCode { get; set; }

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("loanTypeCode")]
        public string LoanTypeCode { get; set; }
    }
}
