using Newtonsoft.Json;

namespace Mediator.CI.WithdrawFreeWayTolls
{
    public partial class InquiryReturnVO
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(Required = Required.Always)]
        public bool IsSuccess { get; set; }
        [JsonProperty(Required = Required.Always)]
        public ResultModel ResultData { get; set; }
    }
    public class ResultModel
    {
        [JsonProperty(Required = Required.Always)]
        public string FirstName { get; set; }
        [JsonProperty(Required = Required.Always)]
        public string LastName { get; set; }
    }
}
