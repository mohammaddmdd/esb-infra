using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels
{
    public class ResponseAddress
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

        [JsonProperty("postalcode")]
        public string PostalCode { get; set; }

        [JsonProperty("latitude")]
        public decimal? Latitude { get; set; }

        [JsonProperty("longitude")]
        public decimal? Longitude { get; set; }

        [JsonProperty("simpleAddress")]
        public string SimpleAddress { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("mainStreet")]
        public string MainStreet { get; set; }

        [JsonProperty("alley")]
        public string Alley { get; set; }

        [JsonProperty("floor")]
        public string Floor { get; set; }

        [JsonProperty("unit")]
        public string Unit { get; set; }

        [JsonProperty("plaque")]
        public string Plaque { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("default")]
        public bool? Default { get; set; }
    }
}