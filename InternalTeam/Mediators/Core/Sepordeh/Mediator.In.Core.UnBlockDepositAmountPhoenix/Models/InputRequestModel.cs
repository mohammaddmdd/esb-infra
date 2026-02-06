using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.UnBlockDepositAmountPhoenix.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Iban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SwiftCode { get; set; }

        public string OrganizationCode { get; set; }

        public string TraceNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string UnBlockAmount { get; set; }

        public string Password { get; set; }

        public string LetterNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterTitle { get; set; }

        public string LetterContext { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterCauseCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)")]
        public string LetterDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)")]
        public string LetterReceiptDate { get; set; }
       
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string DeadlineDate { get; set; }
        public string LetterContextImage { get; set; }
        public string Port { get; set; } = "Pure";

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string DueDate { get; set; }
        public string LetterFileAddress { get; set; }
    }
}
