using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels
{
    public class BusinessSoftSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("imageInfo")]
        public BusinessImageInfoSrv ImageInfo { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("numOfProducts")]
        public long? NumOfProducts { get; set; }

        [JsonProperty("rate")]
        public RateSrv Rate { get; set; }

        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("serviceCallName")]
        public string ServiceCallName { get; set; }

        [JsonProperty("ssoId")]
        public string SsoId { get; set; }

    }

    public class LoanGrantorBusinessSoftSrv : BusinessSoftSrv
    {
    }

    public class PermittedBusinessSoftSrv : BusinessSoftSrv
    {
    }

    public class ProductShortBusinessSoftSrv : BusinessSoftSrv
    {
    }

    #region RateSrv

    public class RateSrv
    {
        [JsonProperty("myRate")]
        public decimal? MyRate { get; set; }

        [JsonProperty("rate")]
        public decimal? Rate { get; set; }

        [JsonProperty("rateCount")]
        public long? RateCount { get; set; }
    }

    #endregion
}
