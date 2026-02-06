using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.In.Satna.TransferSatna.GetSamCodeWithBranch.Models
{
    public partial class ResponseModelGetSamCodeWithBranch
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("RsCode")]
        public long RsCode { get; set; }

        [JsonProperty("ResultData")]
        public ResultDataModel ResultData { get; set; }
    }

    public class ResultDataModel
    {
        public string BranchCode { get; set; }
        public string SamCode{ get; set; }
    }
}