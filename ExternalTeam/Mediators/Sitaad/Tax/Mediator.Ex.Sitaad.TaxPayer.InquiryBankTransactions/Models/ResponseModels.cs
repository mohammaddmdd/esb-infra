using Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.InquiryBankTransactions.Models
{
    public class Response
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("cd")]
        public string CreatedDate { get; set; }

        [JsonProperty("ud")]
        public string UpdatedDate { get; set; }

        [JsonProperty("st")]
        public string State { get; set; }

        [JsonProperty("msg")]
        public List<ResponseMessage> Message { get; set; }
    }
}
