using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.Deactivation.Models.SubModels
{
    public partial class OrganizationInputRequestTest
    {
        [JsonProperty("ShahabId", Required = Required.Always)]
        public string ShahabId { get; set; }

        [JsonProperty("IdCode", Required = Required.Always)]
        public string IdCode { get; set; }

        [JsonProperty("IdType", Required = Required.Always)]
        public int IdType { get; set; }
    }

    public partial class OrganizationOutputRequestTest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static OrganizationOutputRequestTest Set(OrganizationInputRequestTest organizationInputRequest)
        {
            if (organizationInputRequest == null) return null;

            return new OrganizationOutputRequestTest
            {
                IdType = organizationInputRequest.IdType,
                IdCode = organizationInputRequest.IdCode,
                ShahabId = organizationInputRequest.ShahabId
            };
        }
    }
}
