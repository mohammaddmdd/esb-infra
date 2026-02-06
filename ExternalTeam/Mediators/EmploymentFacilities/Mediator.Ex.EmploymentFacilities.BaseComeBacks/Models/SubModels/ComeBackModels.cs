using Newtonsoft.Json;

namespace Mediator.Ex.EmploymentFacilities.BaseComeBacks.Models.SubModels
{
    public class ComeBackResponse
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("nameComeback")]
        public string NameComeback { get; set; }
    }
    public class ComeBackResult
    {
        public long? Id { get; set; }

        public string ComebackName { get; set; }

        public static ComeBackResult Set(ComeBackResponse data)
        {
            if (data is null)
                return null;

            return new ComeBackResult
            {
                Id = data.Id,
                ComebackName = data.NameComeback,
            };
        }
    }
}
