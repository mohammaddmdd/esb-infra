using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels
{
    public class GuarantorResponse
    {
        [Description("نوع شخص ضامن")]
        [JsonProperty("guaranteeType")]
        public string GuaranteeType { get; set; }

        [Description("شماره/شناسه ملی ضامن سفته")]
        [JsonProperty("guaranteeNN")]
        public string GuaranteeNN { get; set; }

        [Description("کد ثنای ضامن سفته")]
        [JsonProperty("guaranteeSanaCode")]
        public string GuaranteeSanaCode { get; set; }

        [Description("شماره همراه ضامن سفته")]
        [JsonProperty("guaranteeCellphone")]
        public long? GuaranteeCellphone { get; set; }

        [Description("نام کامل ضامن سفته")]
        [JsonProperty("guaranteeFullName")]
        public string GuaranteeFullName { get; set; }

        [Description("شماره حساب ضامن سفته")]
        [JsonProperty("guaranteeAccountNumber")]
        public string GuaranteeAccountNumber { get; set; }

        [Description("محل اقامت ضامن سفته")]
        [JsonProperty("guaranteeAddress")]
        public string GuaranteeAddress { get; set; }

        [Description("شماره ملی صادرکننده سفته")]
        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        [Description("توضیحات")]
        [JsonProperty("description")]
        public string Description { get; set; }

        [Description("تاریخ صدور سفته")]
        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [Description("زمان صدور ضمانت")]
        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }
    }
}
