using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.Bi.GetTransactionsByNid.Models.SubModels
{
    public class ReportResponse
    {
        [Description("شماره ردیف")]
        [JsonProperty("ID")]
        public string Id { get; set; }

        [Description("شماره رکورد ارسالی مبدا")]
        [JsonProperty("SID")]
        public string SourceId { get; set; }

        [Description("نوع مشتری")]
        [JsonProperty("F1")]
        public string CustomerType { get; set; }

        [Description("نام صاحب حساب")]
        [JsonProperty("F2")]
        public string CustomerName { get; set; }

        [Description("نام خانوادگی صاحب حساب")]
        [JsonProperty("F3")]
        public string CustomerFamily { get; set; }

        [Description("شماره ملی صاحب حساب")]
        [JsonProperty("F4")]
        public string CustomerNationalNumber { get; set; }

        [Description("شناسه ملی صاحب حساب")]
        [JsonProperty("F5")]
        public string CommercialRegistrationNumber { get; set; }

        [Description("شماره اتباع خارجی")]
        [JsonProperty("F6")]
        public string ForeignNationalId { get; set; }


        [Description("نام بانک ارسال کننده اطلاعات")]
        [JsonProperty("F7")]
        public string BankName { get; set; }

        [Description("کد بانک ارسال کننده اطلاعات")]
        [JsonProperty("F8")]
        public string BankCode { get; set; }

        [Description("کد شعبه افتتاح کننده حساب")]
        [JsonProperty("F9")]
        public string AccountOpenBranchNumber { get; set; }

        [Description("شماره حساب")]
        [JsonProperty("F10")]
        public string AccountNumber { get; set; }

        [Description("نوع حساب")]
        [JsonProperty("F11")]
        public string AccountTypeStr { get; set; }

        [Description("شرح تراکنش")]
        [JsonProperty("F12")]
        public string TransactionDescription { get; set; }

        [Description("تاریخ افتتاح حساب")]
        [JsonProperty("F13")]
        public string AccountOpenDate { get; set; }

        [Description("وضعیت حساب")]
        [JsonProperty("F14")]
        public string AccountStatus { get; set; }

        [Description("حق برداشت")]
        [JsonProperty("F15")]
        public string AccountTakeRight { get; set; }

        [Description("درصدقدرالسهم")]
        [JsonProperty("F16")]
        public string AccountPortion { get; set; }

        [Description("شماره حساب پشتیبان")]
        [JsonProperty("F17")]
        public string SupportAccountNumber { get; set; }

        [Description("گردش حساب از تاریخ")]
        [JsonProperty("F18")]
        public string AccountTurnOverDateFrom { get; set; }

        [Description("گردش حساب تا تاریخ")]
        [JsonProperty("F19")]
        public string AccountTurnOverDateTo { get; set; }

        [Description("تاریخ اخذ گزارش")]
        [JsonProperty("F20")]
        public string ReportIssueDate { get; set; }

        [Description("ساعت اخذ گزارش")]
        [JsonProperty("F21")]
        public string ReportIssueTime { get; set; }

        [Description("ردیف")]
        [JsonProperty("F22")]
        public string TransactionSequenceNumber { get; set; }

        [Description("تاریخ تراکنش")]
        [JsonProperty("F23")]
        public string TransactionDate { get; set; }

        [Description("زمان تراکنش")]
        [JsonProperty("F24")]
        public string TransactionTime { get; set; }

        [Description("کد شعبه عامل")]
        [JsonProperty("F25")]
        public string TransactionBranchNumber { get; set; }

        [Description("کد کاربر")]
        [JsonProperty("F26")]
        public string TransactionUserId { get; set; }

        [Description("کد تراکنش")]
        [JsonProperty("F27")]
        public string TransactionCode { get; set; }

        [Description("کانال تراکنش")]
        [JsonProperty("F28")]
        public string TransactionChannel { get; set; }

        [Description("کد ترمینال")]
        [JsonProperty("F29")]
        public string TerminalCode { get; set; }

        [Description("شماره سند")]
        [JsonProperty("F30")]
        public string DocumentNumber { get; set; }

        [Description("مبلغ بدهکار")]
        [JsonProperty("F31")]
        public string TransactionDebitAmount { get; set; }

        [Description("مبلغ بستانکار")]
        [JsonProperty("F32")]
        public string TransactionCreditorAmount { get; set; }

        [Description("شماره ملی / شناسه ملی / کد اتباع خارجی")]
        [JsonProperty("F33")]
        public string TransactionDemandantNationalNumber { get; set; }

        [Description("شماره سریال فرم CTR")]
        [JsonProperty("F34")]
        public string CtrSerialNumber { get; set; }

        [Description("شماره حساب مبدا")]
        [JsonProperty("F35")]
        public string SourceAccountNumber { get; set; }

        [Description("شماره حساب مقصد")]
        [JsonProperty("F36")]
        public string DestinationAccountNumber { get; set; }

        [Description("شماره شبا مبدا")]
        [JsonProperty("F37")]
        public string SourceIBAN { get; set; }

        [Description("شماره شبا مقصد")]
        [JsonProperty("F38")]
        public string DestinationIBAN { get; set; }

        [Description("شماره کارت مبدا")]
        [JsonProperty("F39")]
        public string SourceCardNumber { get; set; }

        [Description("شماره کارت مقصد")]
        [JsonProperty("F40")]
        public string DestinationCardNumber { get; set; }

        [Description("نام شخص طرف تراکنش")]
        [JsonProperty("F41")]
        public string TransactionDestinationCustomerName { get; set; }

        [Description("نام خانوادگی شخص طرف تراکنش")]
        [JsonProperty("F42")]
        public string TransactionDestinationFamily { get; set; }

        [Description("کد بانک طرف تراکنش")]
        [JsonProperty("F43")]
        public string TransactionDestinationBankCode { get; set; }

        [Description("نام بانک طرف تراکنش")]
        [JsonProperty("F44")]
        public string TransactionDestinationBankName { get; set; }

        [Description("شماره پایانه")]
        [JsonProperty("F45")]
        public string TerminalId { get; set; }

        [Description("نام شرکت PSP")]
        [JsonProperty("F46")]
        public string TerminalPspName { get; set; }

        [Description("شماره سریال چک")]
        [JsonProperty("F47")]
        public string ChequeSerialNumber { get; set; }

        [Description("مانده حساب")]
        [JsonProperty("F48")]
        public string AccountBalance { get; set; }

        [Description("مانده حساب مبدا")]
        [JsonProperty("F49")]
        public string SourceAccountBalance { get; set; }

        [Description("مانده حساب مقصد")]
        [JsonProperty("F50")]
        public string DestinationAccountBalance { get; set; }

        [Description("شماره ملی/ شناسه ملی / کد اتباع خارجی")]
        [JsonProperty("F51")]
        public string TransactionRequestNationalNumber { get; set; }

        [Description("شماره شبای حساب")]
        [JsonProperty("F52")]
        public string AccountIBAN { get; set; }

        [Description("کد شرح تراکنش")]
        [JsonProperty("F53")]
        public string TransactionDescriptionCode { get; set; }

        [Description("کد نوع حساب")]
        [JsonProperty("F54")]
        public string AccountTypeCode { get; set; }

        [Description("کد وضعیت حساب")]
        [JsonProperty("F55")]
        public string AccountStatusCode { get; set; }

        [Description("کد کانال تراکنش")]
        [JsonProperty("F56")]
        public string TransactionChannelCode { get; set; }

        [Description("کد شرکت PSP")]
        [JsonProperty("F57")]
        public string TerminalPspCode { get; set; }

        [Description("شماره نامه ابلاغ درخواست استعلام شازمان امور مالیاتی")]
        [JsonProperty("LN")]
        public string LetterNumber { get; set; }

        [Description("تاریخ ابلاغ درخواست استعلام شازمان امور مالیاتی ")]
        [JsonProperty("LD")]
        public string LetterDate { get; set; }

        [Description("شماره نامه پاسخ بانک به نامه ابلاغ درخواست استعلام سازمان امور مالیاتی")]
        [JsonProperty("RLN")]
        public string ResponseLetterNumber { get; set; }

        [Description("تاریخ نامه پاسخ بانک به نامه ابلاغ درخواست استعلام سازمان امور مالیاتی")]
        [JsonProperty("RLD")]
        public string ResponseLetterDate { get; set; }

        [Description("تعداد کل رکورد های موجود از اطلاعات یک مودی در بازه استعلامی مشخص")]
        [JsonProperty("TRN")]
        public string TotalRecordNumber { get; set; }

        [Description("نوع حساب")]
        [JsonProperty("AT")]
        public string AccountType { get; set; }

        [Description("نوع ارز")]
        [JsonProperty("CU")]
        public string CurrencyUnit { get; set; }

        [Description("نرخ لحظه ای برابری ریالی ارز در زمان انجام تراکنش")]
        [JsonProperty("CR")]
        public string CurrencyRate { get; set; }

        [Description("تاریخ شروع بازه استعلامی اطلاعات")]
        [JsonProperty("FR")]
        public string From { get; set; }

        [Description("تاریخ پایان بازه زمانی استعلام اطلاعات")]
        [JsonProperty("TO")]
        public string To { get; set; }

        [JsonProperty("ErrorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("ErrorMsg")]
        public string ErrorMessage { get; set; }
    }    
}
