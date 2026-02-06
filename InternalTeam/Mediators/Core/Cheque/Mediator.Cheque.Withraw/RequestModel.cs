using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Cheque.Withraw
{
    public class RequestModel
    {
        [Description("شماره پیام")]
        public string UID { get; set; }

        [Description("سری چک")]        
        public string Seri { get; set; }

        [Description("سریال چک")]
        public string Serial { get; set; }

        [Description("شناسه صیاد")]
        public string SayadNumber { get; set; }

        [Description("تاریخ چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Date { get; set; }

        [Description("مبلغ")]
        [JsonProperty(Required = Required.Always)]
        public ulong Amount { get; set; }

        [Description("نام آورنده")]
        public string CarrierName { get; set; }

        [Description("نام خانوادگی آورنده")]
        public string CarrierLastName { get; set; }

        [Description("کد پستی آورنده")]
        public string CarrierPostalCode { get; set; }

        [Description("ارز چک")]
        public string CurrencySwiftCode { get; set; } = "IRR";

        [Description("کد ملی آورنده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CarrierNationalCode { get; set; }

        [Description("شماره سپرده ذینفع")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CreditorDepositNumber { get; set; }

        [Description("شماره سپرده متعهد")]
        public string CommittedDepositNumber { get; set; }

        [Description("ملیت آورنده")]
        public string CarrierNationalityIsoCode { get; set; } = "IRN";

        [Description("شرح سند")]
        public string DocumentComment { get; set; }

        [Description("نوع مشتری ذینفع")]
        public string TypeOfCreditorCustomer { get; set; }

        [Description("شماره ملی ذینفع")]
        public string CreditorNationalCode { get; set; }

        [Description("شماره تماس ذینفع")]
        public string CreditorMobileNumber { get; set; }

        [Description("کد پستی ذینفع")]
        public string CreditorPostalCode { get; set; }

        [Description("آدرس آورنده")]
        public string CarrierAddress { get; set; }

        [Description("شماره تماس آورنده")]
        public string CarrierMobileNumber { get; set; }

    }
}
