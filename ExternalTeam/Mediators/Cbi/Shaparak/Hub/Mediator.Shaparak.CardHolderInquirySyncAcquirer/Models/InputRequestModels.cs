using System;
using System.Net;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Shaparak.CardHolderInquirySyncAcquirer.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Shaparak.CardHolderInquirySyncAcquirer.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:19)=>1114")]
        public string CardId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:19)=>1114")]
        public string DestinationPAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:12)=>1194;")]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(1:30)=>1114;")]
        public string SpecialNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:64)=>1114;")]
        public string SourceAddress { get; set; }

        [JsonProperty(Required = Required.Always)]
        public LanguageEnum? Localization { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(15:15)=>1114;")]
        public string AcceptorCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:8)=>1114;")]
        public string TerminalNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ReqTerminalType? TerminalType { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (!Enum.IsDefined(typeof(LanguageEnum), Localization))
                errorList.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(Localization), ParamPath = nameof(Localization), Values = new List<object> { Localization } });

            if (!Enum.IsDefined(typeof(ReqTerminalType), TerminalType))
                errorList.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(TerminalType), ParamPath = nameof(TerminalType), Values = new List<object> { TerminalType } });

            if (!IPAddress.TryParse(SourceAddress, out _) || (SourceAddress.Contains(".") && (SourceAddress.Length - SourceAddress.Replace(".", "").Length) != 3))
                errorList.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(SourceAddress), ParamPath = nameof(SourceAddress), Values = new List<object> { SourceAddress } });

            if (Amount <= 0)
                errorList.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(Amount), ParamPath = nameof(Amount), Values = new List<object> { Amount } });

            if (errorList.Any())
                throw new MediatorException("InputRequestNotValid", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
