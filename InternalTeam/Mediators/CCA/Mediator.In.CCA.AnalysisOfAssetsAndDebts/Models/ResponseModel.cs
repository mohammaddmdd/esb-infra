using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.CCA.AnalysisOfAssetsAndDebts.Models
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
        public List<Data> Data { get; set; }
    }

    public class Data
    {
        [JsonProperty("staticGapReportId")]
        public string StaticGapReportId { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("columnId")]
        public string ColumnId { get; set; }
        [JsonProperty("columnName")]
        public string ColumnName { get; set; }
        [JsonProperty("columnValue")]
        public string ColumnValue { get; set; }
        [JsonProperty("columnPriority")]
        public string ColumnPriority { get; set; }
        [JsonProperty("priority")]
        public string Priority { get; set; }
    }
}
