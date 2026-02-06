using Mediator.Ex.Chakad.ChequeIssue.Shared;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels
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

        //chek shavad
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
        //chek shavad
        public int Currency { get; set; }

        [Description("بابت")]
        public string Reason { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public NotifKind NotifKind { get; set; }
    }
}
