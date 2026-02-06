using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samat.SendZemanatNew
{
    public class SendZemanatNewRequest
    {

        public Customer customer { get; set; }
        public ZemanatNew zemanatNew { get; set; }
    }

    public class Customer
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

    public class ZemanatNew
    {
        [JsonProperty(Required = Required.Always)]
        [Description("کد ارز")]
        public string ArzCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("نرخ ارز")]
        public string ArzRate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("کد بانک)")]
        public string BankCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("زيربخش اقتصادی")]
        public string EconomicDtl { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("بخش اقتصادی")]
        public string EconomicPrt { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("تاريخ سررسيد نهايي")]
        public string LastMatDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("شماره گواهي استعلام ماده  186سازمان امور مالياتي")]
        public string MaliatNo { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("نوع مالکيت")]
        public string OwnerType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("تعداد شاغلين")]
        public string PersonCount { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("شماره پيگيری")]
        public string RequestNum { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("کد شعبه")]
        public string ShobeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("منبع تامين تسهيلات/تعهدات")]
        public string TasResource { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("مبلغ ضمانتنامه")]
        public string ZemanatAm { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("تاريخ صدور ضمانتنامه")]
        public string ZemanatDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("نوع ضمانتنامه")]
        public string ZemanatType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [Description("ضمانتنامه بدون سررسيد")]
        public string ZemanatWithOutMat { get; set; }
    }
}
