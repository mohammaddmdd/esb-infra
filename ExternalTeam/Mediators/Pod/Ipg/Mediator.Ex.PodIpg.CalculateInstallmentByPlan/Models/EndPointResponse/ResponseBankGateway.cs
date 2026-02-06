using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseBankGateway
    {
        [JsonProperty("id")]
        public  long? Id { get; set; }
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("merchantCode")]
        public string MerchantCode { get; set; }
        [JsonProperty("terminalCode")]
        public string TerminalCode { get; set; }
    }
}
