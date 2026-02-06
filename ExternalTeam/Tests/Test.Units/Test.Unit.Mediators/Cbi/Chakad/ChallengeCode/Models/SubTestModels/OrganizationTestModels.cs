
using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Models.SubTestModels
{
    public class OrganizationTestInput
    {
        public string ShahabId { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }
    }

    public class OrganizationTestOutput
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        internal static OrganizationTestOutput Set(OrganizationTestInput organization)
        {
            if (organization == null) return null;

            return new OrganizationTestOutput
            {
                ShahabId = organization.ShahabId,
                IdCode = organization.IdCode,
                IdType = organization.IdType
            };
        }
    }
}
