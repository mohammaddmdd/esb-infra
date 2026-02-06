using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samat.ReplaceTashilatGroup
{
    public class ReplaceTashilatGroupRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("کد بانک")]
        public string bankCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("کد شعبه")]
        public string shobeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره پيگيری")]
        public string requestNum { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("نوع تسهيلات گروهي")]
        public string grpType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description(") نوع مشتری(جهت حذف")]
        public string dltCstmrType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description(") شناسه مشتری(جهت حذف")]
        public string dltCstmrShenase { get; set; }
        public Customer newCustomer { get; set; }
    }

    public class Customer
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("نوع مشتری")]
        public string CustomerType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شناسه اشخاص حقوقي/شماره شناسايي اتباع بيگانه")]
        public string LegalId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شناسه اشخاص حقوقي/شماره شناسايي اتباع بيگانه")]
        public string NationalCd { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("جنسيت")]
        public string Sex { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره شهاب شخص در سيستم نهاب(نظام های پرداخت)")]
        public string ShahabCd { get; set; }
    }
}
