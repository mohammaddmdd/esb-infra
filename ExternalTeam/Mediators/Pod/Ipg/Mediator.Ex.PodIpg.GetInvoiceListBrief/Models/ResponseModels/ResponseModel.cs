using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class Response
    {
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }


        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }
        //public int? ErrorCode { get; set; }


        [JsonProperty("messageId")]
        public long? MessageId { get; set; }
        //public int? MessageId { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }


        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }


        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("ott")]
        public string Ott { get; set; }


        [JsonProperty("result")]
        public List<InvoiceSrv> Result { get; set; }


        [JsonProperty("aggregations")]
        public Aggregations Aggregations { get; set; }
    }
}
