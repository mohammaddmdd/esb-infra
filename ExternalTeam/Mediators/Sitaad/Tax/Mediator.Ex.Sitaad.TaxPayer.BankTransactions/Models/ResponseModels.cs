using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseWrapper Result { get; set; }

        [JsonProperty("status")]
        public ResponseStatusData Status { get; set; }
    }

    public class ResponseWrapper
    {
        [JsonProperty("data")]
        public ResponseData Data { get; set; }

        [JsonProperty("status")]
        public ResponseStatusData Status { get; set; }
    }

    public class ResponseData
    {
        [JsonProperty("rfn")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("dtl")]
        public List<DetailResponse> Details { get; set; }
    }

    public class ResponseStatusData
    {
        [JsonProperty("statusCode")]
        public int StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}