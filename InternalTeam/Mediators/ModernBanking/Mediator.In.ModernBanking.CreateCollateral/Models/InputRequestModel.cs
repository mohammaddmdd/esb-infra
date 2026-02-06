using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.CreateCollateral.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string BranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string NationalCode { get; set; }

        public int BusinessId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/ddTHH:mm:ssZ)")]
        public string ExpireDate { get; set; }

        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Requirement PrimaryRequirement { get; set; }

        public List<Requirement> GuarantorRequirements { get; set; }
    }

    public class Requirement
    {
        [JsonProperty(Required = Required.Always)]
        public long TrackingCode { get; set; }

        public string ReturnUri { get; set; }

        public string Description { get; set; }

        public List<Cheque> Cheques { get; set; }

        public List<Document> Documents { get; set; }

        public List<Promissory> Promissories { get; set; }
    }

    public class Cheque
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)")]
        public string ChequeDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReceiverName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReceiverIdCode { get; set; }

        public int ReceiverIdType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReceiverIban { get; set; }

        public string Description { get; set; }
    }

    public class Document
    {
        [JsonProperty(Required = Required.Always)]
        public long UniqueNumber { get; set; }

        public string Description { get; set; }
    }

    public class Promissory
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Amount { get; set; }

        public int? GuarantorCount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string DueDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReceiverName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string ReceiverIdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ReceiverIdType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string ReceiverContactNumber { get; set; }

        public string Description { get; set; }
    }
}
