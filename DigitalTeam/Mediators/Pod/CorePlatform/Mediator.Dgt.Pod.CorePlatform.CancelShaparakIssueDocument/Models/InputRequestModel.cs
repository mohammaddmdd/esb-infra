using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Models
{
    public class InputRequest
    {
        /// <summary>
        /// سند تراکنش
        /// </summary>
        public string TransactionNumber { get; set; }

        /// <summary>
        /// شماره یکتا تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// مبلغ تراکنش	
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// شماره ترمینالی که تراکنش روی آن انجام می شود
        /// </summary>
        public string Terminal { get; set; }

        /// <summary>
        /// شماره کارت انجام دهنده تراکنش
        /// </summary>
        public string CardNumber { get; set; }

        /// <summary>
        /// روز کاری
        /// </summary>
        public string WorkingDate { get; set; }

        /// <summary>
        /// شناسه بانک پذیرنده
        /// </summary>
        public string MerchantBankId { get; set; }

        /// <summary>
        /// کد شعبه ای که در آن تراکنش اتفاق افتاده است
        /// </summary>
        public int? BranchCode { get; set; }

        /// <summary>
        /// شماره حساب مبدا
        /// </summary>
        public string SourceDepositNumber { get; set; }

        /// <summary>
        /// تاریخ محلی تراکنش
        /// </summary>
        public string LocalTransactionDate { get; set; }

        /// <summary>
        /// زمان محلی تراکنش
        /// </summary>
        public string LocalTransactionTime { get; set; }

        /// <summary>
        /// شرح بند سند مقصد
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// شرح بند سند مبدا
        /// </summary>
        public string SourceDocumentItemDescription { get; set; }

        /// <summary>
        /// شرح بند سند مقصد
        /// </summary>
        public string DestinationDocumentItemDescription { get; set; }

        /// <summary>
        /// نوع بند سند
        /// </summary>
        public int TransactionTypeCodes { get; set; }

        /// <summary>
        /// شماره حساب مقصد
        /// </summary>
        public string DestinationDepositNumber { get; set; }

        /// <summary>
        /// RequestTransactionId
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestTransactionId { get; set; }

        /// <summary>
        /// نوع تراکنش
        /// </summary>
        public int? TransactionType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public DateTime InsertDate { get; set; }
    }
}
