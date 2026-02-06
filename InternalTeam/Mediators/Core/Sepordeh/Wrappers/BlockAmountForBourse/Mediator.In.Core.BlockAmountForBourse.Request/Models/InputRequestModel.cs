using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.In.Core.BlockAmountForBourse.Request.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string LetterReceiptDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string LetterTitle { get; set; }

        public string LetterContext { get; set; }

        public string LetterNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string LetterDate { get; set; }

        public string DeadlineDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string LetterCause { get; set; }

        public string ContextImage { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SwiftCode { get; set; }

        public decimal BlockAmounts { get; set; }

        public bool Haspassword { get; set; }

        public string Password { get; set; }

        public string TransactionId { get; set; }

        public Port? BlockPort { get; set; } = null;

        public int? Organization { get; set; }

        public int? PersonType { get; set; }

        public string PersonCode { get; set; }

        public long? TrackingCode { get; set; }

        public int? BrokerId { get; set; }

        public string PlanUniqueNumber { get; set; }
    }

    public enum Port
    {
        Pure,
        Siagh,
        Pod
    }
}