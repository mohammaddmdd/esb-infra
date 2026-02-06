using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Urbanization.SelfDeclaredResidenceInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("postcode")]
        public string PostCode { get; set; }

        [JsonProperty("isForeigner")]
        public bool? IsForeigner { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) 
                return null;

            return new OutputRequest
            {
                NationalCode = inputRequest.NationalCode,
                IsForeigner = inputRequest.IsForeigner,
                PostCode = inputRequest.PostCode,
            };
        }
    }
}