using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Models
{
    public class OutputRequest
    {
        [JsonProperty("rfn")]
        public string ReferenceNumber { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) 
                return null;

            return new OutputRequest
            {
                ReferenceNumber = inputRequest.ReferenceNumber
            };
        }
    }
}
