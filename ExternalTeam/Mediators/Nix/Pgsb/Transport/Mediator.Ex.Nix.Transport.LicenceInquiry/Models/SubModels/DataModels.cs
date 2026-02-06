using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Transport.LicenceInquiry.Models.SubModels
{
    public class ResponseData
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public DataDetail Data { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatus { get; set; }
    }

    public class DataDetail
    {
        [JsonProperty("license_title")]
        public string LicenceTitle { get; set; }

        [JsonProperty("organization_authority")]
        public string OrganizationAuthority { get; set; }

        [JsonProperty("qr_link")]
        public string QrLink { get; set; }

        [JsonProperty("province_id")]
        public long? ProvinceId { get; set; }

        [JsonProperty("township_id")]
        public long? TownShipId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("qr_image")]
        public string QrImage { get; set; }

        [JsonProperty("province_title")]
        public string ProvinceTitle { get; set; }

        [JsonProperty("township_title")]
        public string TownShipTitle { get; set; }

        [JsonProperty("isic_code")]
        public string IsicCode { get; set; }

        [JsonProperty("isic_title")]
        public string IsicTitle { get; set; }

        [JsonProperty("expire_date")]
        public string ExpireDate { get; set; }

        [JsonProperty("postal_code")]
        public string PostalCode { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("geo_length")]
        public string GeoLength { get; set; }

        [JsonProperty("geo_latitude")]
        public string GeoLatitude { get; set; }
    }
}
