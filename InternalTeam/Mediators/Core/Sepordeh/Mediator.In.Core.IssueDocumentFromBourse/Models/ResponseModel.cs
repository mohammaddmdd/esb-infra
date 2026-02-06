using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Core.IssueDocumentFromBourse.Models
{
    public class ResponseModel
    {
        [JsonProperty("RsCode")]
        public int RsCode { get; set; }

        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("ResultData")]
        public List<DataResult> ResultData { get; set; }
    }


    public partial class DataResult
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("RsCode")]
        public int RsCode { get; set; }

        [JsonProperty("ResultData")]
        public ResultData ResultData { get; set; }
    }

    public partial class ResultData
    {
        [JsonProperty("DepositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("BrokerId")]
        public long BrokerId { get; set; }

        [JsonProperty("State")]
        public int? State { get; set; }

        [JsonProperty("Exists")]
        public bool? Exists { get; set; }
    }
}
