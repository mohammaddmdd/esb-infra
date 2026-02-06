using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.UnBlockBlockAmountForSiagh.Start.Models
{
    public interface IRequestBody { }
    internal class InputRequestModel : IRequestBody
    {
        //public string DepositNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Iban { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterReceiptDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("عنوان نامه")]
        public string LetterTitle { get; set; }
        public string LetterContext { get; set; }
        public int LetterNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterDate { get; set; }
        public string DeadlineDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterCause { get; set; }
        public string ContextImage { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SwiftCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public decimal BlockAmounts { get; set; }
        public bool Haspassword { get; set; }
        public string Password { get; set; }
        public string TransactionId { get; set; }
        //public Port BlockPort { get; set; } = 0;
        public int? Organization { get; set; }
        [JsonProperty(Required = Required.Always)]
        public decimal CanceledBlockAmounts { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterReceiptDateUnBlock { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("عنوان نامه")]
        public string LetterTitleUnBlock { get; set; }
        public string LetterContextUnBlock { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int LetterNumberUnBlock { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterDateUnBlock { get; set; }

        public string DeadlineDateUnBlock { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterCauseUnBlock { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RelatedLetterNumber { get; set; }
        public string ContextImageUnBlock { get; set; }

        public bool? BlockOrUnblockWithService { get; set; }
    }
}
