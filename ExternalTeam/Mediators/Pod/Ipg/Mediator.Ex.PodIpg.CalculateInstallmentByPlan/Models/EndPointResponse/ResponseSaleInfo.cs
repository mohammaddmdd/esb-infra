using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseSaleInfo
    {
        [JsonProperty("id")]
        public  long? Id { get; set; }
        [JsonProperty("discountPercent")]
        public decimal? DiscountPercent { get; set; }
        [JsonProperty("startDate")]
        public  long? StartDate { get; set; }        
        [JsonProperty("endDate")]
        public  long? EndDate { get; set; }
        [JsonProperty("type")]
        public string Type { get; set; }
    }
}
