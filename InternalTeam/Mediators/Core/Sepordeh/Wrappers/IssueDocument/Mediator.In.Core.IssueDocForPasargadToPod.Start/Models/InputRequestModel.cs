using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Start.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
        public string DocumentTitle { get; set; }
        public string PersonnelCode { get; set; }
        public string AccountNumber { get; set; }
        public string BranchCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }
        public string Comment { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ToolCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ToolId { get; set; }
        public string DetailType { get; set; }
        public List<Detail> SourceMetaData { get; set; }
        public List<Detail> DestinationMetaData { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransferType { get; set; }

        // issue interset
        public string Description { get; set; }
        public bool ShowDocumentNumber { get; set; }
        public string TransactionChannel { get; set; }
        public string TransferBillNumber { get; set; }




    }
}
