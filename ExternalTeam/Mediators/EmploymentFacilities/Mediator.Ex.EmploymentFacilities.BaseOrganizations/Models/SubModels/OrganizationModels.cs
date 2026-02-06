
using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.BaseOrganizations.Models.SubModels
{
    public class OrganizationResponse
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("nameOrg")]
        public string NameOrganization { get; set; }
    }
    public class OrganizationResult
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public static OrganizationResult Set(OrganizationResponse organization)
        {
            return new OrganizationResult
            {
                Id = organization.Id,
                Name = organization.NameOrganization
            };
        }
    }
}
