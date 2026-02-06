using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samat.ReplaceTashilatNewCustomer
{
    public class ReplaceTashilatNewCustomerRequest
    {
        [JsonProperty(Required = Required.Always)]
        [Description("کد بانک")]
        public string bankCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("کد شعبه")]
        public string shobeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("شماره پيگيری")]
        public string requestNum { get; set; }
        public NewCustomer newCustomer { get; set; }
    }

    public class NewCustomer
    {
        [JsonProperty(Required = Required.Always)]
        [Description("نوع مشتری")]
        public string CustomerType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("شناسه اشخاص حقوقي/شماره شناسايي اتباع بيگانه")]
        public string LegalId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("شماره ملي")]
        public string NationalCd { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("جنسيت")]
        public string Sex { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("شماره شهاب شخص در سيستم نهاب(نظام های پرداخت)")]
        public string ShahabCd { get; set; }
    }

}
