using System.Linq;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Shaparak.Hub.RequestOtp.Shares.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Shaparak.Hub.RequestOtp.Models
{
    public class InputRequest
    {
        #region Properties
        [Description("شماره رهگیری درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:64)=>1114")]
        public string TrackingNumber { get; set; }

        [Description("شماره کارت")]
        public string CardId { get; set; }

        [Description("شاخص کارت مبدا")]
        public string SourcePAN { get; set; }

        [Description("شاخص کارت مقصد")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationPAN { get; set; }

        [Description("مبلغ تراکنش")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:12)=>1194")]
        public long Amount { get; set; }

        [Description("نوع تراکنش")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int TransactionType { get; set; }

        [Description("شماره پذیرنده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(15:15)=>1114")]
        public string AcceptorCode { get; set; }

        [Description("نام پذیرنده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(1:50)=>1114")]
        public string AcceptorName { get; set; }

        [Description("شماره پایانه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(8:8)=>1114")]
        public string TerminalNumber { get; set; }

        [Description("نوع پایانه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int TerminalType { get; set; }

        [Description("کد تاییدیه")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(8:64)=>1114")]
        public string ApprovalCode { get; set; }

        [Description("شماره مرجع بازیابی تراکنش")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:12)=>1114")]
        public string RefrenceNumber { get; set; }

        [Description("شماره پیگیری تراکنش")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:6)=>1194")]
        public int? SeqNumber { get; set; }

        [Description("آدرس فراخوانی پایانه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(7:15)=>1114")]
        public string AccessAddress { get; set; }


        [Description("کد سوئیچ شرکت ارائه دهنده")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(9:9)=>1114")]
        public string Iin { get; set; }

        #endregion
        internal void Validate(List<string> terminalTypes, List<string> transactionTypes)
        {
            var errorList = new List<ErrorItemWithValue>();
            if (string.IsNullOrWhiteSpace(SourcePAN) && string.IsNullOrWhiteSpace(CardId))
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.CardNumberNotEntered, ParamName = nameof(SourcePAN), ParamPath = nameof(SourcePAN), Values = null });
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.CardNumberNotEntered, ParamName = nameof(CardId), ParamPath = nameof(CardId), Values = null });
            }

            if (!string.IsNullOrWhiteSpace(SourcePAN) && !string.IsNullOrWhiteSpace(CardId))
            {
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.JustOneItemMustFill, ParamName = nameof(SourcePAN), ParamPath = nameof(SourcePAN), Values = new List<object> { SourcePAN } });
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.JustOneItemMustFill, ParamName = nameof(CardId), ParamPath = nameof(CardId), Values = new List<object> { CardId } });
            }

            if (!string.IsNullOrWhiteSpace(SourcePAN) && string.IsNullOrWhiteSpace(CardId) && SourcePAN.Length != 16 && SourcePAN.Length != 19)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidCardLength, ParamName = nameof(SourcePAN), ParamPath = nameof(SourcePAN), Values = new List<object> { SourcePAN } });

            if (string.IsNullOrWhiteSpace(SourcePAN) && !string.IsNullOrWhiteSpace(CardId) && CardId.Length != 16 && CardId.Length != 19)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidCardLength, ParamName = nameof(CardId), ParamPath = nameof(CardId), Values = new List<object> { CardId } });

            if (DestinationPAN.Length != 16 && DestinationPAN.Length != 19)
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidCardLength, ParamName = nameof(DestinationPAN), ParamPath = nameof(DestinationPAN), Values = new List<object> { DestinationPAN } });

            if (terminalTypes != null && !terminalTypes.Any(t => t == TerminalType.ToString()))
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidTerminalType, ParamName = nameof(TerminalType), ParamPath = nameof(TerminalType), Values = new List<object> { TerminalType } });

            if (transactionTypes != null && !transactionTypes.Any(t => t == TransactionType.ToString()))
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.InvalidTransactionType, ParamName = nameof(TransactionType), ParamPath = nameof(TransactionType), Values = new List<object> { TransactionType } });

            if (errorList.Any())
                throw new MediatorException("invalid Input", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
