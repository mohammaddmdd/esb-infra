using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.EditInsurance
{
    public class EditInsuranceRequest
    {
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long DifferenceInsuranceAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string InsuranceDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string InsuranceDeadLine { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string InsuranceNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string InsuranceCompany { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Serial { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string CustomerAccount { get; set; }

        public string CustomerComment { get; set; } = "";

        public long InsurerShare { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string InsurerAccount { get; set; }

        public string InsurerComment { get; set; } = "";

        public long BankShare { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BankAccount { get; set; }

        public string BankComment { get; set; } = "";
        public List<Detail> SystemMetaData { get; set; }
    }

    public class IssueDocument
    {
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
