using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Order.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        public string TransferBillNumber { get; set; }
        public string DocumentTitle { get; set; } 
        public string TransactionChannel { get; set; }
        public string DetailType { get; set; } 
        public string SrcAccountNumber { get; set; } 
        public string DesAccountNumber { get; set; } 
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Comment { get; set; }
        public string SrcBillNumber { get; set; }
        public List<Detail> SrcSystemMetaData { get; set; }
        public List<Detail> DestSystemMetaData { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string WorkingDate { get; set; } 

        public string SourceTransactionTypeCodes { get; set; } 
        public string DestTransactionTypeCodes { get; set; } 
        public string TransactionType { get; set; }
        public bool Reversible { get; set; } = true; 

    }
}
