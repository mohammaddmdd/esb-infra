using System;
using System.Net;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Shaparak.CardTransferSyncStart.Shares;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.CardTransferSyncStart.Shares.Enums;

namespace Mediator.Shaparak.CardTransferSyncStart.Models
{
    public class InputRequest

    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:19)=>3199")]
        public string SourcePAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(16:19)=>3199")]
        public string DestinationPAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:512)=>1114")]
        public string Pin { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(3:512)=>1114")]
        public string Cvv2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(4:4)=>1114")]
        public string ExpierDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(0,1,2)=>1194")]
        public int? SecurityControl { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(1:30)=>1114")]
        public string SpecialNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114")]
        public string ApprovalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:64)=>1114")]
        public string SourceAddress { get; set; }

        [JsonProperty(Required = Required.Always)]
        public LanguageType? Localization { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(15:15)=>1114")]
        public string AcceptorCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:8)=>1114")]
        public string TerminalNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ReqTerminalType? TerminalType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool AutoVerify { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DesCardName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientMobileNumber { get; set; }

        public string ClientEmail { get; set; }
        public string TransferFromDesc { get; set; }
        public string TransferToDesc { get; set; }
        public string SubAccFrom { get; set; }
        public string AppName { get; set; }
        public int ClientData { get; set; }



        public async Task Validate(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var errorList = new List<ErrorItemWithValue>();
            if (!Enum.IsDefined(typeof(LanguageType), Localization))
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(Localization), ParamPath = nameof(Localization), Values = new List<object> { Localization } });

            if (!Enum.IsDefined(typeof(ReqTerminalType), TerminalType))
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(TerminalType), ParamPath = nameof(TerminalType), Values = new List<object> { TerminalType } });

            if (Amount > int.MaxValue)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(Amount), ParamPath = nameof(Amount), Values = new List<object> { Amount } });

            if (ExpierDate.ToSafeInt() == 0)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidDate, ParamName = nameof(ExpierDate), ParamPath = nameof(ExpierDate), Values = new List<object> { ExpierDate } });

            if (!IPAddress.TryParse(SourceAddress, out _) || (SourceAddress.Contains(".") && (SourceAddress.Length - SourceAddress.Replace(".", "").Length) != 3))
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(SourceAddress), ParamPath = nameof(SourceAddress), Values = new List<object> { SourceAddress } });

            if (AcceptorCode.ToSafeInt() == 0)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(AcceptorCode), ParamPath = nameof(AcceptorCode), Values = new List<object> { AcceptorCode } });

            if (TerminalNumber.ToSafeInt() == 0)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(TerminalNumber), ParamPath = nameof(TerminalNumber), Values = new List<object> { TerminalNumber } });

            var checkTransactionId = await requestManager.CheckTransactionIdFormat(TransactionId, dispatcherMessage.Client);

            if (!checkTransactionId.IsSuccess)
                errorList.Add(new ErrorItemWithValue { Code = checkTransactionId.rsCode, ParamName = nameof(TransactionId), ParamPath = nameof(TransactionId), Values = new List<object> { TransactionId } });

            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
