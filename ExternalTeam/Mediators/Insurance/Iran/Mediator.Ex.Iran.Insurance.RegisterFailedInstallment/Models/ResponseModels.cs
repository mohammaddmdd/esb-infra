using Mediator.Ex.Iran.Insurance.RegisterFailedInstallment.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Iran.Insurance.RegisterFailedInstallment.Models
{
    public class Response
    {
        [JsonProperty("isSuccess")]
        public bool? IsSuccess { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("resultData")]
        public ResponseResultData ResultData { get; set; }

        [JsonProperty("rsCode")]
        public int? RsCode { get; set; }
    }
}
