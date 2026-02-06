using Newtonsoft.Json;

namespace Mediator.Ex.Cbi.QueryLimits.Models
{
    public class OutputRequest
    {
        [JsonProperty("Amount")]
        public string Amount { get; set; }

        [JsonProperty("CustomerType")]
        public string CustomerType { get; set; }

        [JsonProperty("NationalIdOrLegalId")]
        public string NationalIdOrLegalId { get; set; }

        [JsonProperty("BirthDateOrRegisterDate")]
        public string BirthDateOrRegisterDate { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Amount = inputRequest.Amount,
                CustomerType = inputRequest.CustomerType,
                NationalIdOrLegalId = inputRequest.NationalIdOrLegalId,
                BirthDateOrRegisterDate = inputRequest.BirthDateOrRegisterDate
            };
        }
    }
}
