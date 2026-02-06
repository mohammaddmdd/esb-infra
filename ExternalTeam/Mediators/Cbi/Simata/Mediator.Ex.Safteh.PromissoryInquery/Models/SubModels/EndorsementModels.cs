using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.PromissoryInquery.Models.SubModels
{
    public class EndorsementResponse
    {
        /// <summary>
        /// نوع شخص صادر کننده سفته (حقیقی یا حقوقی)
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
        /// </summary>
        [JsonProperty("issuerSanaCode")]
        public string IssuerSanaCode { get; set; }

        /// <summary>
        /// شماره همراه صادر کننده سفته
        /// </summary>
        [JsonProperty("issuerCellphone")]
        public long? IssuerCellphone { get; set; }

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
        /// نوع شخص ضامن(حقیقی یا حقوقی)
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
        /// توضیحات
        /// </summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>
        /// تاریخ صدور ظهرنویسی
        /// </summary>
        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        /// <summary>
        /// زمان صدور ظهرنویسی
        /// </summary>
        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }
    }

    public class EndorsementResult
    {
        public string IssuerType { get; set; }

        public string IssuerNN { get; set; }

        public string IssuerSanaCode { get; set; }

        public long? IssuerCellphone { get; set; }

        public string IssuerFullName { get; set; }

        public string IssuerAccountNumber { get; set; }

        public string IssuerAddress { get; set; }

        public string RecipientType { get; set; }

        public string RecipientNN { get; set; }

        public string RecipientSanaCode { get; set; }

        public long? RecipientCellphone { get; set; }

        public string RecipientFullName { get; set; }

        public string RecipientAddress { get; set; }

        public string Description { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        public static EndorsementResult Set(EndorsementResponse endorsement)
        {
            if (endorsement == null) return null;

            return new EndorsementResult
            {
                IssuerType = endorsement.IssuerType,
                IssuerNN = endorsement.IssuerNN,
                IssuerSanaCode = endorsement.IssuerSanaCode,
                IssuerCellphone = endorsement.IssuerCellphone,
                IssuerFullName = endorsement.IssuerFullName,
                IssuerAccountNumber = endorsement.IssuerAccountNumber,
                IssuerAddress = endorsement.IssuerAddress,
                RecipientType = endorsement.RecipientType,
                RecipientNN = endorsement.RecipientNN,
                RecipientSanaCode = endorsement.RecipientSanaCode,
                RecipientCellphone = endorsement.RecipientCellphone,
                RecipientFullName = endorsement.RecipientFullName,
                RecipientAddress = endorsement.RecipientAddress,
                Description = endorsement.Description,
                CreationDate = endorsement.CreationDate,
                CreationTime = endorsement.CreationTime
            };
        }
    }
}
