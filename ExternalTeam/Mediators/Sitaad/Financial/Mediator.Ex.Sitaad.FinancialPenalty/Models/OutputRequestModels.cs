using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.FinancialPenalty.Models
{
    public class OutputRequest
    {
        [JsonProperty("CallerCode")]
        public string CallerCode { get; set; }

        [JsonProperty("UsernationalCode")]
        public string UserNationalCode { get; set; }

        [JsonProperty("OrganizationNationalCode")]
        public string OrganizationNationalCode { get; set; }

        [JsonProperty("PostName")]
        public string PostName { get; set; }

        [JsonProperty("OrganiationName")]
        public string OrganizationName { get; set; }

        [JsonProperty("NationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("MobileNumber")]
        public string MobileNumber { get; set; }                

        public static OutputRequest Create(InputRequest inputRequest,string callerCode)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(callerCode))
                return null;

            return new OutputRequest
            {
                OrganizationNationalCode = inputRequest.OrganizationNationalCode,
                OrganizationName = inputRequest.OrganizationName,
                UserNationalCode = inputRequest.UserNationalCode,
                NationalCode = inputRequest.NationalCode,
                MobileNumber = inputRequest.MobileNumber,
                CallerCode = callerCode,
                PostName = inputRequest.PostName
            };
        }
    }
}
