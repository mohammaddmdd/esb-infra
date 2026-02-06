using Newtonsoft.Json;

namespace Mediator.In.Core.CurrencyRateInMarketService.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }
    }
}
