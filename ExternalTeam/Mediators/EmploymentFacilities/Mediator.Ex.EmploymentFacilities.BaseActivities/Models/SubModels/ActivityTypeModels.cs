using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.BaseActivities.Models.SubModels
{
    public class ActivityTypeResponse
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("nameTypeofActivity")]
        public string ActivityTypeName { get; set; }
    }

    public class ActivityTypeResult
    {
        public long? Id { get; set; }

        public string ActivityTypeName { get; set; }

        public static ActivityTypeResult Set(ActivityTypeResponse data)
        {
            if (data is null)
                return null;

            return new ActivityTypeResult
            {
                Id = data.Id,
                ActivityTypeName = data.ActivityTypeName,
            };
        }
    }
}
