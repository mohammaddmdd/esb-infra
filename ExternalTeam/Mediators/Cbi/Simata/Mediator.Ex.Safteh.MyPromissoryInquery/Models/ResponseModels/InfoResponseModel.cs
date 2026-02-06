using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;

namespace Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels
{
    public class InfoResponse
    {
        [Description("نقش فرد در سفته")]
        [JsonProperty("role")]
        public string Role { get; set; }

        [Description("شناسه یکتای سفته")]
        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [Description("نوع شخص ضامن(حقیقی یا حقوقی)")]
        [JsonProperty("issuerType")]
        public string IssuerType { get; set; }

        [Description("شماره/شناسه ملی صادر کننده سفته")]
        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }

        [Description("کد ثنای صادر کننده سفته")]
        [JsonProperty("issuerSanaCode")]
        public string IssuerSanaCode { get; set; }

        [Description("شماره همراه صادر کننده سفته")]
        [JsonProperty("issuerCellphone")]
        public long? IssuerCellphone { get; set; }

        [Description("نام کامل صادر کننده سفته")]
        [JsonProperty("issuerFullName")]
        public string IssuerFullName { get; set; }

        [Description("شماره حساب صادر کننده سفته")]
        [JsonProperty("issuerAccountNumber")]
        public string IssuerAccountNumber { get; set; }

        [Description("محل اقامت صادرکننده سفته")]
        [JsonProperty("issuerAddress")]
        public string IssuerAddress { get; set; }

        [Description("نوع شخص دارنده سفته (حقیقی یا حقوقی)")]
        [JsonProperty("recipientType")]
        public string RecipientType { get; set; }

        [Description("شناسه یکتای سفته")]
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

        [Description("مبلغ تعهد")]
        [JsonProperty("amount")]
        public long? Amount { get; set; }

        [Description("تاریخ سر رسید")]
        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        [Description("توضیحات")]
        [JsonProperty("description")]
        public string Description { get; set; }

        [Description("شناسه پرداخت")]
        [JsonProperty("paymentId")]
        public long? PaymentId { get; set; }

        [Description("تاریخ صدور سفته")]
        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        [Description("زمان صدور سفته")]
        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }

        [Description("وضعیت سفته")]
        [JsonProperty("state")]
        public string State { get; set; }

        [Description("وضعیت سفته")]
        [JsonProperty("guarantors")]
        public List<GuarantorResponse> Guarantors { get; set; }

        [Description("وضعیت سفته")]
        [JsonProperty("endorsements")]
        public List<EndorsementResponse> Endorsements { get; set; }
    }
}
