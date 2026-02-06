using Mediator.Dgt.PodDgt.GetBlockInfo.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Dgt.PodDgt.GetBlockInfo.Models.InputRequests
{
    public class InputRequest
    {
        [Description("شماره شبا")]
        public string Iban { get; set; }

        [Description("شناسه کاربر")]
        public string UserId { get; set; }

        [Description("شناسه مسدودی")]
        public string BlockId { get; set; }

        [Description("نوع کیف پول")]
        public string Wallet { get; set; }

        [Description("کد ارز")]
        public string Currency { get; set; }

        /// <summary>
        ///BLOCKINFO_TYPE_FOR_COMPLETE_CUSTOMER_ACCOUNT	مسدودی کامل
        ///BLOCKINFO_TYPE_FOR_PARTIAL_CUSTOMER_ACCOUNT	مسدودی مبلغی
        ///BLOCKINFO_TYPE_FOR_WITHDRAW_CUSTOMER_ACCOUNT	مسدودی برداشت
        /// </summary>
        [Description("نوع مسدودی")]
        public string Type { get; set; }

        /// <summary>
        /// مسدودی ایجاد شده استBLOCKINFO_STATUS_CREATED       
        ///مسدودی تایید شده است	BLOCKINFO_STATUS_BLOCKED
        ///رفع مسدودی شده است	BLOCKINFO_STATUS_UNBLOCKED
        /// </summary>
        [Description("وضعیت مسدودی")]
        public string Status { get; set; }

        [Description("مبلغ از به ریال")]
        public string FromAmount { get; set; }

        [Description("مبلغ تا به ریال")]
        public string ToAmount { get; set; }

        [Description("تاریخ ثبت مسدودی از")]
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd HH:mm:ss)")]
        public string FromDate { get; set; }

        [Description("تاریخ ثبت مسدودی تا")]
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd HH:mm:ss)")]
        public string ToDate { get; set; }

        [Description("شناسه یکتای مسدودی که در زمان ثبت اعلام شده")]
        public string TransactionId { get; set; }

        [Description("شناسه کاربر مسدود کننده در پاد")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string BlockerId { get; set; }

        [Description("شناسه کاربر رفع مسدودی کننده در پاد")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string UnblockerId { get; set; }

        [Description("شماره نامه مسدودی")]
        public string BlockLetterNumber { get; set; }

        /// <summary>
        /// تقاضای صاحب سپردهBLOCKINFOLETTER_CAUSE_REQUEST_OWNER_DEPOSIT
        ///دستور مسئولین شعبه/ دستور ستادBLOCKINFOLETTER_CAUSE_BRANCH_OFFICIAL_ORDER
        ///دستور مقام قضاییBLOCKINFOLETTER_CAUSE_JUDICIARY_ORDER
        ///دستور مقام کیفریBLOCKINFOLETTER_CAUSE_CRIMINAL_ORDER
        ///دستور حفاظتBLOCKINFOLETTER_CAUSE_PROTECTION_ORDER
        ///دستور اداره کل بودجهBLOCKINFOLETTER_CAUSE_BUDGET_ADMINISTRATION
        ///بد حسابی مشتریBLOCKINFOLETTER_CAUSE_BAD_CUSTOMER_ACCOUNT
        ///خیانت در امانتBLOCKINFOLETTER_CAUSE_MALVERSATION
        ///مسروقهBLOCKINFOLETTER_CAUSE_STOLEN
        ///کلاهبرداریBLOCKINFOLETTER_CAUSE_FRAUD
        ///مفقودیBLOCKINFOLETTER_CAUSE_MISSING
        ///جعلBLOCKINFOLETTER_CAUSE_FAKE
        ///درخواست صدور چک الکترونیکBLOCKINFOLETTER_CAUSE_REQUEST_FOR_ELECTRONIC_CHEQUE
        ///سایرBLOCKINFOLETTER_CAUSE_OTHER
        ///پرداخت وجه چک الکترونیکBLOCKINFOLETTER_CAUSE_PAYMENT_OF_ELECTRONIC_CHEQUE
        ///محرومیت لیست سیاهBLOCKINFOLETTER_CAUSE_BLACKLIST_EXCLUSION
        ///انسداد به موجب ماده 14 قانون چکBLOCKINFOLETTER_CAUSE_BLOCKAGE_DUE_TO_ARTICLE_14_OF_THE_CHEQUE_LAW
        ///انسداد به موجب ماده 21 قانون چکBLOCKINFOLETTER_CAUSE_BLOCKAGE_DUE_TO_ARTICLE_21_OF_THE_CHEQUE_LAW
        ///رفع ترهین وثیقهBLOCKINFOLETTER_CAUSE_FIX_MORTGAGE_ASSURANCE
        ///ترهین وثیقهBLOCKINFOLETTER_CAUSE_MORTGAGE_ASSURANCE
        /// </summary>
        [Description("علت نامه مسدودی")]
        public string BlockLetterCause { get; set; }

        [Description("شماره نامه رفع مسدودی	")]
        public string UnblockLetterNumber { get; set; }

        [Description("علت نامه رفع مسدودی")]
        public string UnblockLetterCause { get; set; }

        [Description("اندازه لیست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string Size { get; set; }

        [Description("شماره صفحه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string Offset { get; set; }

        public void SetOutPutFromDate(ILogger logger)
        {
            if (!string.IsNullOrWhiteSpace(FromDate))
                FromDate = FromDate.ConvertPersianDateTimeFormat("yyyy/MM/dd HH:mm", logger);
        }

        public void SetOutPutToDate(ILogger logger)
        {
            if (!string.IsNullOrWhiteSpace(ToDate))
                ToDate = ToDate.ConvertPersianDateTimeFormat("yyyy/MM/dd HH:mm", logger);
        }

        public void SetOutputIban(ILogger logger)
        {
            if (!string.IsNullOrWhiteSpace(Iban))
                Iban = Iban.RemoveIBansIR(logger);
        }
    }
}
