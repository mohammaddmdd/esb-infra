using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Core.PayaIssueDocument.Start.Models
{
    public class GenerateBillSerialNumber
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultList> ResultData { get; set; }
    }

    public class ResultList
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultData ResultData { get; set; }
    }

    public class ResultData
    {
        public string SerialNumber { get; set; }
    }
}