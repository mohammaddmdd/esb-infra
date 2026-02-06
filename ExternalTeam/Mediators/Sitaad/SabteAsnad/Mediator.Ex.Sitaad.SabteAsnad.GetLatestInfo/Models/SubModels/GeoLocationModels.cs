using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class GeoLocationResponse
    {
        [JsonProperty("State")]
        [Description("وضعیت")]
        public long? State { get; set; }

        [JsonProperty("LocationCode")]
        [Description("کد محل جغرافیایی")]
        public string LocationCode { get; set; }

        [JsonProperty("LocationName")]
        [Description("نام محل جغرافیایی")]
        public string LocationName { get; set; }

        [JsonProperty("LocationType")]
        [Description("نوع محل جغرافیایی")]
        public long? LocationType { get; set; }
    }

    public class GeoLocationResult
    {
        [JsonProperty("State")]
        [Description("وضعیت")]
        public string State { get; set; }

        [JsonProperty("LocationCode")]
        [Description("کد محل جغرافیایی")]
        public string LocationCode { get; set; }

        [JsonProperty("LocationName")]
        [Description("نام محل جغرافیایی")]
        public string LocationName { get; set; }

        [JsonProperty("LocationType")]
        [Description("نوع محل جغرافیایی")]
        public string LocationType { get; set; }

        public static GeoLocationResult Set(GeoLocationResponse response)
        {
            if (response == null) return null;

            return new GeoLocationResult
            {
                State = response.State.ToString(),
                LocationCode = response.LocationCode,
                LocationName = response.LocationName,
                LocationType = response.LocationType.ToString()
            };
        }
    }
}
