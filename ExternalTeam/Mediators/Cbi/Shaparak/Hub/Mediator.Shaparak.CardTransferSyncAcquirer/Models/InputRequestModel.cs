using System;
using System.Net;
using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Shaparak.CardTransferSyncAcquirer.Shares;
using Mediator.Shaparak.CardTransferSyncAcquirer.Shares.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Shaparak.CardTransferSyncAcquirer.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:19)=>3199")]
        public string CardId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:19)=>3199")]
        public string DestinationPAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194;Length(:12)=>1194")]
        public long Amount { get; set; }

        public string Pin { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Cvv2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(4:4)=>1114")]
        public string ExpierDate { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(1:30)=>1114")]
        public string SpecialNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114")]
        public string ApprovalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:64)=>1114")]
        public string SourceAddress { get; set; }

        [JsonProperty(Required = Required.Always)]
        public LanguageEnum? Localization { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(15:15)=>1114")]
        public string AcceptorCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:8)=>1114")]
        public string TerminalNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ReqTerminalType? TerminalType { get; set; }

        public bool? AutoVerify { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(0,1,2)=>1194")]
        public int SecurityControl { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();
            if (!Enum.IsDefined(typeof(LanguageEnum), Localization))
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(Localization), ParamPath = nameof(Localization), Values = new List<object> { Localization } });

            if (!Enum.IsDefined(typeof(ReqTerminalType), TerminalType))
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(TerminalType), ParamPath = nameof(TerminalType), Values = new List<object> { TerminalType } });


            if (ExpierDate.ToSafeInt() == 0)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidDate, ParamName = nameof(ExpierDate), ParamPath = nameof(ExpierDate), Values = new List<object> { ExpierDate } });


            if (SecurityControl == 0 && !string.IsNullOrWhiteSpace(Pin) && (Pin.Length < 5 || Pin.Length > 512))
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidBase64Length, ParamName = nameof(Pin), ParamPath = nameof(Pin), Values = new List<object> { Pin } });
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(SecurityControl), ParamPath = nameof(SecurityControl), Values = new List<object> { SecurityControl } });
            }

            if (SecurityControl == 0 && (Cvv2.Length < 3 || Cvv2.Length > 512))
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidBase64Length, ParamName = nameof(Cvv2), ParamPath = nameof(Cvv2), Values = new List<object> { Cvv2 } });
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(SecurityControl), ParamPath = nameof(SecurityControl), Values = new List<object> { SecurityControl } });
            }

            if (!IPAddress.TryParse(SourceAddress, out _) || (SourceAddress.Contains(".") && (SourceAddress.Length - SourceAddress.Replace(".", "").Length) != 3))
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(SourceAddress), ParamPath = nameof(SourceAddress), Values = new List<object> { SourceAddress } });

            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
