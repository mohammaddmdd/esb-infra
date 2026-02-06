using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels
{
    public class EndorsementResponse
    {
        [Description("نوع شخص صادرکننده سفته")]
        [JsonProperty("issuerType")]
        public string IssuerType { get; set; }

        [Description("شماره/شناسه ملی صادرکننده سفته")]
        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }

        [Description("کد ثنای صادرکننده سفته")]
        [JsonProperty("issuerSanaCode")]
        public string IssuerSanaCode { get; set; }

        [Description("شماره همراه صادرکننده سفته")]
        [JsonProperty("issuerCellphone")]
        public long? IssuerCellphone { get; set; }

        [Description("نام کامل صادرکننده سفته")]
        [JsonProperty("issuerFullName")]
        public string IssuerFullName { get; set; }

        [Description("شماره حساب صادرکننده سفته")]
        [JsonProperty("issuerAccountNumber")]
        public string IssuerAccountNumber { get; set; }

        [Description("محل اقامت صادرکننده سفته")]
        [JsonProperty("issuerAddress")]
        public string IssuerAddress { get; set; }

        [Description("نوع شخص دارنده سفته (حقیقی یا حقوقی)")]
        [JsonProperty("recipientType")]
        public string RecipientType { get; set; }

        [Description("شماره ملی دریافت کننده سفته")]
        [JsonProperty("recipientNN")]
        public string RecipientNN { get; set; }

        [Description("کد ثنای دریافت کننده سفته")]
        [JsonProperty("recipientSanaCode")]
        public string RecipientSanaCode { get; set; }

        [Description("شماره همراه دریافت کننده سفته")]
        [JsonProperty("recipientCellphone")]
        public long? RecipientCellphone { get; set; }

        [Description("نام کامل دریافت کننده سفته")]
        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }

        [Description("محل پرداخت")]
        [JsonProperty("recipientAddress")]
        public string RecipientAddress { get; set; }

        [Description("توضیحات")]
        [JsonProperty("description")]
        public string Description { get; set; }

        [Description("تاریخ صدور ظهرنویسی")]
        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [Description("زمان صدور ظهرنویسی")]
        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }
    }
}
