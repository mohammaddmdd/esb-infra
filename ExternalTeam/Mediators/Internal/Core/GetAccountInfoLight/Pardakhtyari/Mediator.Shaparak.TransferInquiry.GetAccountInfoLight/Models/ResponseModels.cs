
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Shaparak.TransferInquiry.GetAccountInfoLight.Models
{
    public class Response
    {
        public string Message { get; set; }
        public List<ResultData> ResultData { get; set; }
    }

    public class ResultData
    {
        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("ResultData")]
        public InnerResultData InnerResultData { get; set; }
    }
    public class InnerResultData 
    {
        public AccountType AccountType { get; set; }
    }

    public class AccountType
    {
        public int? Code { get; set; }
        public string Description { get; set; }
        public string TreeRoot { get; set; }
        public string Name { get; set; }
    }
}
