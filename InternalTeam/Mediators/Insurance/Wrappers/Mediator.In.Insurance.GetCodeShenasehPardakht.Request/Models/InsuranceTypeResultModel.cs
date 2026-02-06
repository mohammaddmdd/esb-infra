using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Insurance.GetCodeShenasehPardakht.Request.Models
{
    public class InsuranceTypeResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }
    }
    public class Result
    {
        public string Code { get; set; }
        public int AnvaBimehID { get; set; }
    }
}