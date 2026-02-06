using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.In.Core.UnBlockAmountForSiagh.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public string DepositNumber { get; set; }
        public string Iban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string LetterReceiptDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        [Description("عنوان نامه")]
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
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RelatedLetterNumber { get; set; }
        public decimal? CanceledBlockAmounts { get; set; }
        public bool Haspassword { get; set; }
        public string Password { get; set; }
        public string TransactionId { get; set; }
        public Port UnblockPort { get; set; } = 0;
        public int? PersonType { get; set; }
        public int? Organization { get; set; }
        public string PersonCode { get; set; }
        public string BlockLetterNumber { get; set; }
        /// <summary>
        /// کد پیگیری سیاق
        /// </summary>
        public long? TrackingCode { get; set; }
        public bool? BlockOrUnblockWithService { get; set; }
    }
    public enum Port
    {
        Pure,
        Siagh,
        Pod
    }
}
