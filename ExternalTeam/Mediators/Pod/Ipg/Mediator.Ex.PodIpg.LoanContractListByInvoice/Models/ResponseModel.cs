using Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models
{
    public class Response
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        [JsonProperty("messageId")]
        public long? MessageId { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("ott")]
        public string Ott { get; set; }

        [JsonProperty("result")]
        public List<LoanContractSrv> Result { get; set; }
    }
}
