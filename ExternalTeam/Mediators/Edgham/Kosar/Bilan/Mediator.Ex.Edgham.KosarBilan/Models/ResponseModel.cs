using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Edgham.KosarBilan.Models
{
    public class ResponseModel
    {
        [JsonProperty("branchCode")]
        public long BranchCode { get; set; }

        [JsonProperty("dateBilan")]
        public string DateBilan { get; set; }

        [JsonProperty("operationStatusCode")]
        public int OperationStatusCode { get; set; }

        [JsonProperty("messagePersian")]
        public string MessagePersian { get; set; }

        [JsonProperty("messageEnglish")]
        public string MessageEnglish { get; set; }

        [JsonProperty("uid")]
        public string Uid { get; set; }

        [JsonProperty("bilans")]
        public List<ResponseBilan> Bilans { get; set; }
    }

    public class ResponseBilan
    {
        [JsonProperty("bilanCode")]
        public long BilanCode { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("arz")]
        public string Arz { get; set; }
    }
}
