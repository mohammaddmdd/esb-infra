using Newtonsoft.Json;

namespace Mediator.Ex.AutoNovin.CommitAdvocacyData.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalcode")]
        public string Nationalcode { get; set; }

        [JsonProperty("price")]
        public long Price { get; set; }

        [JsonProperty("dateTime")]
        public string DateTime { get; set; }

        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("shabaNumber")]
        public string ShabaNumber { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) 
                return null;    
            
            return new OutputRequest
            {
                AccountNumber = inputRequest.AccountNumber,
                DateTime = inputRequest.DateTime,
                Nationalcode = inputRequest.NationalCode,
                Price = inputRequest.Price,
                ShabaNumber = inputRequest.ShabaNumber,
                Mobile = inputRequest.Mobile,
                Status = inputRequest.Status
            };
        }
    }   
}
