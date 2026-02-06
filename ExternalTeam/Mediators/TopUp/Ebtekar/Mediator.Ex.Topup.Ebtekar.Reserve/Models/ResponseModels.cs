using Newtonsoft.Json;

namespace Mediator.Ex.Topup.Ebtekar.Reserve.Models
{
    public class Response
    {
        [JsonProperty("saleID")]
        public string SaleID { get; set; }

        [JsonProperty("resultCode")]
        public int? ResultCode { get; set; }

        [JsonProperty("errMsg")]
        public string ErrorMsg { get; set; }

        [JsonProperty("operator")]
        public string Operator { get; set; }
    }
}
