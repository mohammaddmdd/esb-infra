using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.RoleInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                NationalNumber = input.NationalNumber,
                PromissoryId = input.PromissoryId
            };
        }
    }
}
