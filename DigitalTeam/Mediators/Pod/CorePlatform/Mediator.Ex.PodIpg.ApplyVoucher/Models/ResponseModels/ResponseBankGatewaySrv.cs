using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels
{
    public class ResponseBankGatewaySrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("merchantCode")]
        public string MerchantCode { get; set; }

        [JsonProperty("terminalCode")]
        public string TerminalCode { get; set; }

    }
}
