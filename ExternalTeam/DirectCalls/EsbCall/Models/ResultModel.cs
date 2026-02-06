using Newtonsoft.Json;
using SiaghEsbCall.Models.ResultModels;

namespace SiaghEsbCall.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public object ErrorList { get; set; }        
    }

    public class SiaghResult : Result
    {        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SiaghResultData ResultData { get; set; }
    }

    public class PolResult : Result
    {       
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public PolResultData ResultData { get; set; }
    }

    public class SamatResult : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SamatResultData ResultData { get; set; }
    }
}
