using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Safteh.PromissoryInquery.Models.SubModels
{
    public class InfoResponse
    {
        /// <summary>
        /// نوع شخص صادر کننده سفته(حقیقی یا حقوقی)
        /// </summary>
        [JsonProperty("issuerType")]
        public string IssuerType { get; set; }

        /// <summary>
        /// شماره/شناسه ملی صادر کننده سفته
        /// </summary>
        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }

        /// <summary>
        /// کد ثنای صادر کننده سفته
        ///  کد ثنا: شناسه یکتای پیگیری پرونده های قضایی
        /// </summary>
        [JsonProperty("issuerSanaCode")]
        public string IssuerSanaCode { get; set; }

        /// <summary>
        /// شماره همراه صادر کننده سفته
        /// </summary>
        [JsonProperty("issuerCellphone")]
        public long? IssuerCellphone { get; set; }

        /// <summary>
        /// کد پستی صادرکننده سفته
        /// </summary>
        [JsonProperty("issuerPostalCode")]
        public string IssuerPostalCode { get; set; }

        /// <summary>
        /// نام کامل صادر کننده سفته
        /// </summary>
        [JsonProperty("issuerFullName")]
        public string IssuerFullName { get; set; }

        /// <summary>
        /// شماره حساب صادر کننده سفته
        /// </summary>
        [JsonProperty("issuerAccountNumber")]
        public string IssuerAccountNumber { get; set; }

        /// <summary>
        /// محل اقامت صادر کننده سفته
        /// </summary>
        [JsonProperty("issuerAddress")]
        public string IssuerAddress { get; set; }

        /// <summary>
        /// نوع شخص دارنده سفته (حقیقی یا حقوقی)
        /// </summary>
        [JsonProperty("recipientType")]
        public string RecipientType { get; set; }

        /// <summary>
        /// شماره ملی دریافت کننده سفته
        /// </summary>
        [JsonProperty("recipientNN")]
        public string RecipientNN { get; set; }

        /// <summary>
        /// کد ثنای دریافت کننده سفته
        /// </summary>
        [JsonProperty("recipientSanaCode")]
        public string RecipientSanaCode { get; set; }

        /// <summary>
        /// شماره همراه دریافت کننده سفته
        /// </summary>
        [JsonProperty("recipientCellphone")]
        public long? RecipientCellphone { get; set; }

        /// <summary>
        /// نام کامل دریافت کننده سفته
        /// </summary>
        [JsonProperty("recipientFullName")]
        public string RecipientFullName { get; set; }

        /// <summary>
        /// محل پرداخت
        /// </summary>
        [JsonProperty("recipientAddress")]
        public string RecipientAddress { get; set; }

        /// <summary>
        /// مبلغ تعهد (ریال)
        /// </summary>
        [JsonProperty("amount")]
        public long? Amount { get; set; }

        /// <summary>
        /// تاریخ سررسید، شمسی
        /// </summary>
        [JsonProperty("dueDate")]
        public string DueDate { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>
        /// شناسه پرداخت
        /// </summary>
        [JsonProperty("paymentId")]
        public long? PaymentId { get; set; }

        /// <summary>
        /// تاریخ صدور، شمسی 
        /// </summary>
        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        /// <summary>
        /// زمان صدور سفته
        /// </summary>
        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }

        /// <summary>
        /// نام عامل ثبت کننده برات
        /// </summary>
        [JsonProperty("agentName")]
        public string AgentName { get; set; }

        /// <summary>
        /// وضعیت سفته
        /// </summary>
        [JsonProperty("state")]
        public string State { get; set; }

        /// <summary>
        /// آرایه ای از اطلاعات ضامنین
        /// </summary>
        [JsonProperty("guarantors")]
        public List<GuarantorResponse> Guarantors { get; set; }

        /// <summary>
        /// آرایه ای از اطلاعات ظهرنویسان
        /// </summary>
        [JsonProperty("endorsements")]
        public List<EndorsementResponse> Endorsements { get; set; }
    }

    public class InfoResult
    {
        public string IssuerType { get; set; }

        public string IssuerNN { get; set; }

        public string IssuerSanaCode { get; set; }

        public long? IssuerCellphone { get; set; }

        public string IssuerPostalCode { get; set; }

        public string IssuerFullName { get; set; }

        public string IssuerAccountNumber { get; set; }

        public string IssuerAddress { get; set; }

        public string RecipientType { get; set; }

        public string RecipientNN { get; set; }

        public string RecipientSanaCode { get; set; }

        public long? RecipientCellphone { get; set; }

        public string RecipientFullName { get; set; }

        public string RecipientAddress { get; set; }

        public long? Amount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public long? PaymentId { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        public string AgentName { get; set; }

        public string State { get; set; }

        public List<GuarantorResult> Guarantors { get; set; }

        public List<EndorsementResult> Endorsements { get; set; }

        public static InfoResult Set(InfoResponse info)
        {
            if (info == null) return null;

            return new InfoResult
            {
                IssuerType = info.IssuerType,
                IssuerNN = info.IssuerNN,
                IssuerSanaCode = info.IssuerSanaCode,
                IssuerCellphone = info.IssuerCellphone,
                IssuerPostalCode = info.IssuerPostalCode,
                IssuerFullName = info.IssuerFullName,
                IssuerAccountNumber = info.IssuerAccountNumber,
                IssuerAddress = info.IssuerAddress,
                RecipientType = info.RecipientType,
                RecipientNN = info.RecipientNN,
                RecipientSanaCode = info.RecipientSanaCode,
                RecipientCellphone = info.RecipientCellphone,
                RecipientFullName = info.RecipientFullName,
                RecipientAddress = info.RecipientAddress,
                Amount = info.Amount,
                DueDate = info.DueDate,
                Description = info.Description,
                PaymentId = info.PaymentId,
                CreationDate = info.CreationDate,
                CreationTime = info.CreationTime,
                AgentName = info.AgentName,
                State = info.State,
                Guarantors=info.Guarantors?.Select(GuarantorResult.Set).ToList(),
                Endorsements=info.Endorsements?.Select(EndorsementResult.Set).ToList()
            };
        }
    }
}
