using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
    public class GeoLocationResponse
    {
        [JsonProperty("LocationCode")]
        public string LocationCode { get; set; }

        [JsonProperty("LocationName")]
        public string LocationName { get; set; }

        [JsonProperty("LocationType")]
        public int? LocationType { get; set; }

        [JsonProperty("STATE")]
        public int? State { get; set; }
    }

    public class GeoLocationResult
    {
        public string LocationCode { get; set; }

        public string LocationName { get; set; }

        public int? LocationType { get; set; }

        public int? State { get; set; }

        public static GeoLocationResult Set(GeoLocationResponse geoLocation)
        {
            if (geoLocation == null)
                return null;

            return new GeoLocationResult 
            {
                LocationCode = geoLocation.LocationCode,
                LocationName = geoLocation.LocationName,
                LocationType = geoLocation.LocationType,
                State = geoLocation.State 
            };
        }
    }
}
