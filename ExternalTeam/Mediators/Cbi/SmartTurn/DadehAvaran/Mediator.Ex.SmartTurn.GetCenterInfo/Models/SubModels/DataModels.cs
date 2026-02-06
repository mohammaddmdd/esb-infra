using Newtonsoft.Json;

namespace Mediator.Ex.SmartTurn.GetCenterInfo.Models.SubModels
{
    
    public class Data
    {
        [JsonProperty("centerId")]
        public string CenterId { get; set; }

        [JsonProperty("centerName")]
        public string CenterName { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("tel")]
        public string Tel { get; set; }

        [JsonProperty("latitude")]
        public string Latitude { get; set; }

        [JsonProperty("longitude")]
        public string Longitude { get; set; }
    }
}
