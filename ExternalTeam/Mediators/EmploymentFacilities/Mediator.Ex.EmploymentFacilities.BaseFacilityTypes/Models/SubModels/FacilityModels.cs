using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.BaseFacilityTypes.Models.SubModels
{
    public class FacilityResponse
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("nameFacility")]
        public string FacilityTypeName { get; set; }
    }

    public class FacilityResult
    {
        public long? Id { get; set; }

        public string FacilityTypeName { get; set; }

        public static FacilityResult Set(FacilityResponse response)
        {
            if (response is null)
                return null;

            return new FacilityResult
            {
                Id = response.Id,
                FacilityTypeName = response.FacilityTypeName
            };
        }
    }
}
