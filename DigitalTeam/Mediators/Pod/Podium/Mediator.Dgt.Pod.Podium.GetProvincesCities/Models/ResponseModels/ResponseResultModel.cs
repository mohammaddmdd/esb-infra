using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.ResponseModels
{
    public class ResponseResult
    {
        /// <summary>شناسه استان</summary>
        [JsonProperty("stateId")]
        public long? StateId { get; set; }

        /// <summary>نام استان</summary>
        [JsonProperty("stateName")]
        public string StateName { get; set; }

        /// <summary>شناسه شهر</summary>
        [JsonProperty("id")]
        public long? Id { get; set; }

        /// <summary>نام شهر</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
