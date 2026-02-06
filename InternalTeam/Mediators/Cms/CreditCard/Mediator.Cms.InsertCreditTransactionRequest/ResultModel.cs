using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Cms.InsertCreditTransactionRequest
{
    internal class ResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }
    public class ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionSequenceCounter { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OpenToBuy { get; set; }
        public string TransactionRSCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CardAccountState { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<CreditTransactionVO> Result { get; set; }
    }
}