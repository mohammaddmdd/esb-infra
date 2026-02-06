using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.SamaCheque.EditCheque.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public EditCheque EditCheque { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
        internal void ValidateRequest()
        {
            if (!EditCheque.BouncedReason.Any())
                throw new MediatorException("Invalid BouncedReason", 1038, new List<ErrorItem>() { new ErrorItem { Code = 3064, ParamName = "BouncedReason", ParamPath = "EditCheque.BouncedReason" } });
        }
    }
    public class EditCheque
    {
        [JsonProperty(Required = Required.Always)]
        public long IdCheque { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(2:2)=>1417")]
        public int BankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(26:26)=>1114")]
        public string IBAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(10:10)=>1114")]
        public string Serial { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>3064")]
        public string BouncedDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<int> BouncedReason { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:5)=>1114")]
        public string BranchBounced { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:5)=>1114")]
        public string BranchOrigin { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int ChannelKind { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CurrencyCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public float CurrencyRate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>3064")]
        public string DeadlineDate { get; set; }

        public string LetterDate { get; set; }
        public string LetterNumber { get; set; }
        public ClearInfo ClearInfo { get; set; }
    }
    public class ClearInfo
    {
        public int? ClearedBankCode { get; set; }
        public string ClearedBranch { get; set; }
        public string ClearedDate { get; set; }
        public int? ClearedType { get; set; }
    }
}
