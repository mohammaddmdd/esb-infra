using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه کاربر
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// کد وضعیت درخواست
        /// </summary>
        public string StatusCode { get; set; }

        /// <summary>
        /// کد ارز
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// حد پایین مبلغ درخواست شده
        /// </summary>
        public decimal? FromAmount { get; set; }

        /// <summary>
        /// حد بالای مبلغ درخواست شده
        /// </summary>
        public decimal? ToAmount { get; set; }

        /// <summary>
        /// حد پایین تاریخ درخواست شمسی
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string FromDate { get; set; }

        /// <summary>
        /// حد بالای تاریخ درخواست شمسی
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string ToDate { get; set; }

        /// <summary>
        /// شناسه یکتا
        /// </summary>
        public string UniqueId { get; set; }

        /// <summary>
        /// کد حساب دیجیتال
        /// </summary>
        public string Wallet { get; set; }

        /// <summary>
        /// شناسه درخواست
        /// </summary>
        public long? SettlementId { get; set; }

        /// <summary>
        /// نام صاحب حساب
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// نام خانوادگی صاحب حساب
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// نوع ابزار برای تسویه کارت به کارت/پایا/ساتنا
        /// </summary>
        public string ToolCode { get; set; }

        /// <summary>
        /// شماره ابزاری که تسویه به آن واریز گردیده
        /// </summary>
        public string DestinationToolId { get; set; }

        /// <summary>
        /// شماره فاکتور
        /// </summary>
        public long? InvoiceId { get; set; }

        /// <summary>
        /// شناسه پرداخت
        /// </summary>
        public string PaymentId { get; set; }

        /// <summary>
        /// شماره پیگیری تسویه
        /// </summary>
        public string ReferenceId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int Size { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int Offset { get; set; }

        /// <summary>
        /// شناسه یکتا تراکنش
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// شماره شعبه
        /// </summary>
        public string BranchCode { get; set; }
    }
}