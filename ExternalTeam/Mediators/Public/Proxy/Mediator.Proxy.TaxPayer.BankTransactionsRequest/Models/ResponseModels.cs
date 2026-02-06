using Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models
{
    public class Response
    {
        [JsonProperty("ResultData")]
        public List<ResponseDetail> ResponseDetails { get; set; }
    }
}
