using Mediator.Ex.Chakad.PersistElecCheque.Order.Shared;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.Chakad.PersistElecCheque.Order.Models.SubModels
{
    public class InputCheque
    {
        [Description("صاحبان حساب")]
        [JsonProperty(Required = Required.Always)]
        public List<InputAccountOwner> AccountOwners { get; set; }

        [Description("دریافت کنندگان چک")]
        [JsonProperty(Required = Required.Always)]
        public List<InputReceiver> Receivers { get; set; }

        [Description("امضاکنندگان چک")]
        [JsonProperty(Required = Required.Always)]
        public List<InputChequeSigner> Signers { get; set; }

        [Description("ضمانت کنندگان چک")]
        public List<InputGuarantor> Guarantors { get; set; }

        [Description("شناسه صیاد چک مورد نظر")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [Description("شماره سریال چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:20)=>1114")]
        public string SerialNo { get; set; }

        [Description("شماره سری چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:10)=>1114")]
        public string SeriesNo { get; set; }

        [Description("کد شبا حساب عهده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(26:26)=>1114")]
        public string FromIban { get; set; }

        [Description("مبلغ چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::9999999999999999)=>1194")]
        public long Amount { get; set; }

        [Description("تاریخ خورشیدی سررسید چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1207")]
        public string DueDate { get; set; }

        [Description("شرح چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string Description { get; set; }

        [Description("شماره شبا حساب مقصد")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(26:26)=>1114")]
        public string ToIban { get; set; }

        [Description("کد بانک عهده چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(2:2)=>1114")]
        public string BankCode { get; set; }

        [Description("کد شعبه عهده چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(7:7)=>1114")]
        public string BranchCode { get; set; }

        [Description("نوع چک")]
        [JsonProperty(Required = Required.Always)]
        public int ChequeType { get; set; }

        [Description("رسانه چک")]
        [JsonProperty(Required = Required.Always)]
        public int ChequeMedia { get; set; }

        [Description("نوع ارز")]
        [JsonProperty(Required = Required.Always)]

        public int Currency { get; set; }

        [Description("بابت")]
        public string Reason { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public NotifKind NotifKind { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (AccountOwners == null || !AccountOwners.Any())
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.EmptyField, ParamName = nameof(AccountOwners), ParamPath = "Cheque.AccountOwners", Values = null });

            if (Receivers == null || !Receivers.Any())
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.EmptyField, ParamName = nameof(Receivers), ParamPath = "Cheque.Receivers", Values = null });

            if (Signers == null || !Signers.Any())
                errorList.Add(new ErrorItemWithValue { Code = (int)RsCodeType.EmptyField, ParamName = nameof(Signers), ParamPath = "Cheque.Signers", Values = null });

            if (!Enum.IsDefined(typeof(ChequeTypes), ChequeType))
                errorList.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(ChequeType), ParamPath = nameof(ChequeType), Values = new List<object> { ChequeType } });

            if (!Enum.IsDefined(typeof(ChequeMediaTypes), ChequeMedia))
                errorList.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(ChequeMedia), ParamPath = nameof(ChequeMedia), Values = new List<object> { ChequeMedia } });

            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
