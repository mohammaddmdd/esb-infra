using Newtonsoft.Json;

namespace Mediator.Ex.SmartTurn.GetCenters.Models.SubModels
{
    public class CenterResponse
    {
        [JsonProperty("centerId")]
        public string CenterId { get; set; }

        [JsonProperty("centerName")]
        public string CenterName { get; set; }

        [JsonProperty("centerIP")]
        public string CenterIp { get; set; }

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

        [JsonProperty("imgPath")]
        public string ImgPath { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("isActive")]
        public bool? IsActive { get; set; }
    }

    public class CenterResult
    {
        public string CenterId { get; set; }

        public string CenterName { get; set; }

        public string CenterIp { get; set; }

        public string State { get; set; }

        public string City { get; set; }

        public string Address { get; set; }

        public string Tel { get; set; }

        public string Latitude { get; set; }

        public string Longitude { get; set; }

        public string ImgPath { get; set; }

        public string Description { get; set; }

        public bool? IsActive { get; set; }

        public static CenterResult Set(CenterResponse centerResponse)
        {
            if (centerResponse is null)
                return null;

            return new CenterResult()
            {
                Address = centerResponse.Address,
                CenterId = centerResponse.CenterId,
                CenterIp = centerResponse.CenterIp,
                CenterName = centerResponse.CenterName,
                City = centerResponse.City,
                Description = centerResponse.Description,
                ImgPath = centerResponse.ImgPath,
                IsActive = centerResponse.IsActive,
                Latitude = centerResponse.Latitude,
                Longitude = centerResponse.Longitude,
                State = centerResponse.State,
                Tel = centerResponse.Tel
            };
        }
    }
}
