using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.InsureAssurance
{
    public class InsureAssuranceRequest
    {
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long InsuranceAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InsuranceDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InsuranceDeadLine { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string InsuranceNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestedInsurance { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InsuranceCompany { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Serial { get; set; }

        public string CustomerAccount { get; set; }
        public string CustomerComment { get; set; }
        public string InsurerAccount { get; set; }
        public long? InsurerShare { get; set; }
        public string InsurerComment { get; set; }
        public string BankAccount { get; set; }
        public long? BankShare { get; set; }
        public string BankComment { get; set; }
        public string TransferBillNumber { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }

    public class IssueDocument
    {
        public string SourceComment { get; set; }
        public string TransactionId { get; set; }
        public string TransferBillNumber { get; set; }
        public string SourceAccount { get; set; }
        public long SourceAmount { get; set; }
        public TransactionKind TransactionKind { get; set; }
        public List<DocumentItem> DocumentItem { get; set; }
        public string DocumentTitle { get; set; }
    }

    public class DocumentItem
    {
        public bool? IsDebtor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public decimal Amount { get; set; }
        public string Comment { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
