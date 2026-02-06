using Newtonsoft.Json;

namespace Mediator.CI.WithdrawFreeWayTolls
{
    public class CardInfoVO
    {        
        [JsonProperty(Required = Required.Always)]        
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string RsCode { get; set; }     
        [JsonProperty(Required = Required.Always)]        
        public ResultData ResultData { get; set; }
    }
    public class ResultData
    {
        [JsonProperty(Required = Required.Always)]
        public string MainAccountNumber { get; set; }
    }
}
