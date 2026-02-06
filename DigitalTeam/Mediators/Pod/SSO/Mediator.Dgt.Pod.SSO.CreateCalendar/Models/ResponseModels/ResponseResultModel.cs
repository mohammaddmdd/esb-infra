using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.CreateCalendar.Models.ResponseModels
{
    public class ResponseResult
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("timeZone")]
        public string TimeZone { get; set; }

        [JsonProperty("accessLevelCode")]
        public string AccessLevelCode { get; set; }

        [JsonProperty("owner")]
        public ResponseOwner Owner { get; set; }

        [JsonProperty("color")]
        public string Color { get; set; }

        [JsonProperty("hideFromList")]
        public bool? HideFromList { get; set; }

        [JsonProperty("hideFromListPermanently")]
        public bool? HideFromListPermanently { get; set; }

        [JsonProperty("hideEvents")]
        public bool? HideEvents { get; set; }

        [JsonProperty("permissionTypeCode")]
        public string PermissionTypeCode { get; set; }

        [JsonProperty("lat")]
        public decimal? Lat { get; set; }

        [JsonProperty("lng")]
        public decimal? Lng { get; set; }

        [JsonProperty("personal")]
        public bool? Personal { get; set; }

        [JsonProperty("default")]
        public bool? Default { get; set; }
    }
}