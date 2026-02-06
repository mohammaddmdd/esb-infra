using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetProvinces.Models
{
    public class ResponseResult
    {
        /// <summary>شناسه استان</summary>
        [JsonProperty("id")]
        public long? Id { get; set; }

        /// <summary>نام استان</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
