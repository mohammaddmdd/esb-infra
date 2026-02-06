using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResponseModels
{
    public class ResponseUserAddresses
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("faxNumber")]
        public string FaxNumber { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCode { get; set; }

        [JsonProperty("latitude")]
        public decimal? Latitude { get; set; }

        [JsonProperty("longitude")]
        public decimal? Longitude { get; set; }

        [JsonProperty("simpleAddress")]
        public string SimpleAddress { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("user")]
        public ResponseUser User { get; set; }

        [JsonProperty("countrySrv")]
        public ResponseCountry CountrySrv { get; set; }

        [JsonProperty("stateSrv")]
        public ResponseState StateSrv { get; set; }

        [JsonProperty("citySrv")]
        public ResponseCity CitySrv { get; set; }

        [JsonProperty("default")]
        public bool? Default { get; set; }
    }
}
