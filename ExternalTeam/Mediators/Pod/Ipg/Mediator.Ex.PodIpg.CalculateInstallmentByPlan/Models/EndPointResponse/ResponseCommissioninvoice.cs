using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class CommissionInvoice
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("payableAmount")]
        public decimal? PayableAmount { get; set; }
        [JsonProperty("billNumber")]
        public string BillNumber { get; set; }
        [JsonProperty("uniqueNumber")]
        public string UniqueNumber { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("business")]
        public ResponseBusiness Business { get; set; }
        [JsonProperty("userSrv")]
        public ResponseDestUser UserSrv { get; set; }//inja
    }
}