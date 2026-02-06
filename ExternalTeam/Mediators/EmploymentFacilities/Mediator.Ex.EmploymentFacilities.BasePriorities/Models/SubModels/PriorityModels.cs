
using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.BasePriorities.Models.SubModels
{
    public class PriorityResponse
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("namePriority")]
        public string NamePriority { get; set; }
    }
    public class PriorityResult
    {
        public long? Id { get; set; }
        public string PriorityName { get; set; }

        public static PriorityResult Set(PriorityResponse data)
        {
            if (data is null) return null;

            return new PriorityResult
            {
                Id = data.Id,
                PriorityName = data.NamePriority,
            };
        }
    }
}
