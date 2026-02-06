using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Satna.TransferSatna.Models
{
    public class NewSatnaResponseModel
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }
        [JsonProperty("Message")]
        public string Message { get; set; }
        [JsonProperty("RsCode")]
        public int RsCode { get; set; }
        [JsonProperty("ResultData")]
        public ResultDataModel ResultData { get; set; }

        public class ResultDataModel
        {
            [JsonProperty("Amount")]
            public long? Amount { get; set; }
            [JsonProperty("RecieverName")]
            public string RecieverName { get; set; }
            [JsonProperty("RecieverLastName")]
            public string RecieverLastName { get; set; }
            [JsonProperty("DestinationDepNum")]
            public string DestinationDepNum { get; set; }
            [JsonProperty("UserReferenceNumber")]
            public string UserReferenceNumber { get; set; }
            [JsonProperty("TransactionDate")]
            public string TransactionDate { get; set; }
            [JsonProperty("TransactionId")]
            public string TransactionId { get; set; }
            [JsonProperty("TransactionCode")]
            public string TransactionCode { get; set; }
        }
    }
}