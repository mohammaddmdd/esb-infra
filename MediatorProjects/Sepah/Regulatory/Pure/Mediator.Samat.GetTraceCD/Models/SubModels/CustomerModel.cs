using System.ComponentModel;

namespace Mediator.Samat.GetTraceCD.Models.SubModels
{
    public class Customer
    {
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("نوع مشتری")]
        public string CustomerType { get; set; }

        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شناسه اشخاص حقوقي/شماره شناسايي اتباع بيگانه")]
        public string LegalId { get; set; }

        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شناسه اشخاص حقوقي/شماره شناسايي اتباع بيگانه")]
        public string NationalCd { get; set; }

        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("جنسيت")]
        public string Sex { get; set; }

        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        [Description("شماره شهاب شخص در سيستم نهاب(نظام های پرداخت)")]
        public string ShahabCd { get; set; }
    }
}
