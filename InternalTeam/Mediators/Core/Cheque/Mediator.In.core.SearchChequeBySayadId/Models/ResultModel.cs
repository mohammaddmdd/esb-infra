using Newtonsoft.Json;
using System.Collections.Generic;


namespace Mediator.In.core.SearchChequeBySayadId.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
       
    }

    public class Result
    {
        public string ChequeNumber { get; set; }
        public string ChequeState { get; set; }
        public string CommittedDepositNumber { get; set; }
        public string StateCode { get; set; }


    }
}
