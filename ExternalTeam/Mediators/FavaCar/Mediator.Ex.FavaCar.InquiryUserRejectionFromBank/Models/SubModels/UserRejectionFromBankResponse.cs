using Newtonsoft.Json;

namespace Mediator.Ex.FavaCar.InquiryUserRejectionFromBank.Models.SubModels
{
    public class UserRejectionFromBankResponse
    {
        [JsonProperty("shebaNumber")]
        public string ShebaNumber { get; set; }

        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("price")]
        public long? Price { get; set; }

        [JsonProperty("datetime")]
        public string Datetime { get; set; }        
    }    
}
