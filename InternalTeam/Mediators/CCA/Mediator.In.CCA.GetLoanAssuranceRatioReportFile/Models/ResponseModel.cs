using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.CCA.GetLoanAssuranceRatioReportFile.Models
{
    public class ResponseModel
    {
        [JsonProperty("isSuccess")]
        public string IsSuccess { get; set; }
        [JsonProperty("rsCode")]
        public string RsCode { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("errors")]
        public List<string> Errors { get; set; }
        [JsonProperty("data")]
        public Data Data { get; set; }
    }

    public class Data
    {
        
        [JsonProperty("fileName")]
        public string FileName { get; set; }
        [JsonProperty("data")]
        public string FileData { get; set; }
        [JsonProperty("extension")]
        public string Extension { get; set; }
    }
}

