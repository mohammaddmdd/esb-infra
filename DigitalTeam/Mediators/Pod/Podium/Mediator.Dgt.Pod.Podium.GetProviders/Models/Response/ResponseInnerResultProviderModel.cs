using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetProviders.Models.ResponseModels
{
    public class ResponseInnerResultProvider
    {
        [JsonProperty("provider_code")]
        public string ProviderCode { get; set; }

        [JsonProperty("provider_name")]
        public string ProviderName { get; set; }

        [JsonProperty("provider_logo")]
        public string ProviderLogo { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("sale_price")]
        public decimal? SalePrice { get; set; }

        [JsonProperty("discount_value")]
        public decimal? DiscountValue { get; set; }

        [JsonProperty("from_hours")]
        public long? FromHours { get; set; }

        [JsonProperty("to_hours")]
        public long? ToHours { get; set; }

        [JsonProperty("service_type")]
        public string ServiceType { get; set; }

        [JsonProperty("service_type_label")]
        public string ServiceTypeLabel { get; set; }

    }

}
