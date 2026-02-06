using Newtonsoft.Json;

namespace Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Models
{
    public class ResponseTest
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
