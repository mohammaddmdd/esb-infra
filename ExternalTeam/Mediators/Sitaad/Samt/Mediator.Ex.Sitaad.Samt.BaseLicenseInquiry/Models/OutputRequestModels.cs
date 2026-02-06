using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("senf_code")]
        public string SenfCode { get; set; }

        [JsonProperty("national_id")]
        public string NationalId { get; set; }

        [JsonProperty("postal_code")]
        public string PostalCode { get; set; }

        [JsonProperty("company_national_code")]
        public string CompanyNationalCode { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                SenfCode = inputRequest.SenfCode,
                NationalId = inputRequest.NationalId,
                PostalCode = inputRequest.PostalCode,
                CompanyNationalCode = inputRequest.CompanyNationalCode,
            };

        }

    }
}
