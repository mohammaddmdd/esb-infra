using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Extensions;
using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Helpers;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Models.SubModels
{
    public class BodyData
    {
        /// <summary>
        ///  شماره ردیف رکورد در بسته )یکتا به ازای هر بسته(
        /// </summary>
        [JsonProperty("id")]
        public long? Id { get; set; }

        /// <summary>
        /// شماره رکورد ارسالی مبدا. این فیلد شماره ردیف اطلاعات مبدا می باشد
        /// </summary>
        [JsonProperty("sid")]
        public long? SourceId { get; set; }

        /// <summary>
        /// نوع مشتری
        /// فقط شامل مقدار عددی )اعداد انگلیسی( 1 تا 5 ):1 حقیقی ایرانی، :2
        ///حقوقی ایرانی، :3 اتباع خارجی حقیقی، :4 اتباع خارجی حقوقی، :5مشترک)
        /// </summary>
        [JsonProperty("f1")]
        public int? CustomerType { get; set; }

        /// <summary>
        /// نام صاحب حساب
        /// مقدار رشته ای 0 الی 2500 کاراکتری 
        /// </summary>
        [JsonProperty("f2")]
        public string CustomerName { get; set; }

        /// <summary>
        ///نام خانوادگی صاحب حساب
        ///مقدار رشته ای 3 الی 2500 کاراکتری 
        /// </summary>
        [JsonProperty("f3")]
        public string CustomerFamily { get; set; }

        /// <summary>
        ///شماره ملی صاحب حساب
        ///مقدار رشته ای عددی 0 الی 2500 کاراکتری ( شامل کاراکتر اعداد انگلیسی و کاراکتر "|" (
        ///ساختار شماره ملی در حالت نوع حساب مشارکتی نیز بررسی می گردد و هر شماره ملی می بایست 10 کاراکتری )صفرهای سمت چپ حذف نشود(باشد.
        /// </summary>
        [JsonProperty("f4")]
        public string CustomerNationalNumber { get; set; }

        /// <summary>
        ///شناسه ملی صاحب حساب
        ///مقدار رشته ای عددی 0 الی 2500 کاراکتری ( شامل کاراکتر اعداد انگلیسی و کاراکتر "|" (
        ///    نکته : ساختار شناسه ملی در حالت نوع مشترک بررسی می گردد و هر شناسه ملی می بایست 11 کاراکتری باشد )صفرهای سمت چپ حذف نشود(
        /// </summary>
        [JsonProperty("f5")]
        public string CommercialRegistrationNumber { get; set; }

        /// <summary>
        ///شماره اتباع خارجی
        /// </summary>
        [JsonProperty("f6")]
        public string ForeignNationalId { get; set; }

        /// <summary>
        ///نام بانک )ارسال کننده اطلاعات( 
        /// </summary>
        [JsonProperty("f7")]
        public string BankName { get; set; }

        /// <summary>
        /// کد بانک 
        /// کد 3 رقمی
        /// مثال : 017
        /// </summary>
        [JsonProperty("f8")]
        public string BankCode { get; set; }

        /// <summary>
        ///کد شعبه افتتاح کننده حساب
        /// </summary>
        [JsonProperty("f9")]
        public string AccountOpenBranchNumber { get; set; }

        /// <summary>
        /// شماره حساب
        /// </summary>
        [JsonProperty("f10")]
        public string AccountNumber { get; set; }

        /// <summary>
        /// نوع حساب )به عنوان مثال : سپرده جاری ، قرض الحسنه و غیره( 
        /// </summary>
        [JsonProperty("f11")]
        public string AccountTypeStr { get; set; }

        /// <summary>
        /// شرح تراکنش)ثبت شده توسط کاربر بانک یا سامانه های نرم افزاری بانک(
        /// </summary>
        [JsonProperty("f12")]
        public string TransactionDescription { get; set; }

        /// <summary>
        /// تاریخ افتتاح حساب
        /// تاریخ شمسی
        /// YYYYMMDD
        /// </summary>
        [JsonProperty("f13")]
        public string AccountOpenDate { get; set; }

        /// <summary>
        /// وضعیت حساب 
        /// مثال: فعال، راکد
        /// </summary>
        [JsonProperty("f14")]
        public string AccountStatus { get; set; }

        /// <summary>
        /// حق برداشت
        /// مقدار 1 = حق برداشت دارد 
        /// مقدار 0 = حق برداشت ندارد و یا هر مقداری که نشان دهنده حق برداشت فرد نباشد
        /// </summary>
        [JsonProperty("f15")]
        public string AccountTakeRight { get; set; }

        /// <summary>
        /// درصد قدرالسهم
        /// </summary>
        [JsonProperty("f16")]
        public string AccountPortion { get; set; }

        /// <summary>
        /// شماره حساب پشتیبان
        /// درصورت وجود چندین شماره حساب پشتیبان، حساب پشتیبان تامین کننده وجه تراکنش موردنظر درج گردد
        /// </summary>
        [JsonProperty("f17")]
        public string SupportAccountNumber { get; set; }

        /// <summary>
        /// گردش حساب از تاریخ
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        [JsonProperty("f18")]
        public string AccountTurnOverDateFrom { get; set; }

        /// <summary>
        /// گردش حساب تا تاریخ
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        [JsonProperty("f19")]
        public string AccountTurnOverDateTo { get; set; }

        /// <summary>
        /// تاریخ اخذ گزارش
        /// تاریخ استخراج اطلاعات جهت ارسال به سازمان
        /// YYYYMMDD
        /// </summary>
        [JsonProperty("f20")]
        public string ReportIssueDate { get; set; }

        /// <summary>
        /// ساعت اخذ گزارش
        /// زمان استخراج اطلاعات جهت ارسال به سازمان
        /// ساعت و دقیقه و ثانیه 6 کاراکتری با فرمت
        /// HHMMSS
        /// </summary>
        [JsonProperty("f21")]
        public string ReportIssueTime { get; set; }

        /// <summary>
        /// ردیف
        /// </summary>
        [JsonProperty("f22")]
        public long? TransactionSequenceNumber { get; set; }

        /// <summary>
        /// تاریخ تراکنش
        /// تاریخ شمسی
        /// YYYYMMDD
        /// </summary>
        [JsonProperty("f23")]
        public string TransactionDate { get; set; }

        /// <summary>
        /// زمان تراکنش
        /// ساعت و دقیقه و ثانیه 6 کاراکتری با فرمت
        /// HHMMSS
        /// </summary>
        [JsonProperty("f24")]
        public string TransactionTime { get; set; }

        /// <summary>
        /// کد شعبه عامل تراکنش
        /// </summary>
        [JsonProperty("f25")]
        public int? TransactionBranchNumber { get; set; }

        /// <summary>
        /// کد کاربر
        /// </summary>
        [JsonProperty("f26")]
        public string TransactionUserId { get; set; }

        /// <summary>
        /// کد تراکنش 
        /// </summary>
        [JsonProperty("f27")]
        public string TransactionCode { get; set; }

        /// <summary>
        /// کانال تراکنش
        /// به عنوان مثال :internet , branch , pos
        /// </summary>
        [JsonProperty("f28")]
        public string TransactionChannel { get; set; }

        /// <summary>
        /// کد ترمینال
        /// </summary>
        [JsonProperty("f29")]
        public string TerminalCode { get; set; }

        /// <summary>
        /// شماره سند 
        /// </summary>
        [JsonProperty("f30")]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// مبلغ بدهکار 
        /// </summary>
        [JsonProperty("f31")]
        public decimal? TransactionDebitAmount { get; set; }

        /// <summary>
        /// مبلغ بستانکار
        /// مبلغ درج شده در این فیلد می بایست از نوع ارزی باشد
        /// </summary>
        [JsonProperty("f32")]
        public decimal? TransactionCreditorAmount { get; set; }

        /// <summary>
        /// شماره ملی / شناسه ملی / کد اتباع خارجی درخواست کننده تراکنش
        /// </summary>
        [JsonProperty("f33")]
        public string TransactionDemandantNationalNumber { get; set; }

        /// <summary>
        /// شماره سریال فرم CTR
        /// شماره سریال فرم افراد مشکوک به پولشویی در صورت وجود
        /// </summary>
        [JsonProperty("f34")]
        public string CtrSerialNumber { get; set; }

        /// <summary>
        /// شماره حساب مبدا
        /// مقدار رشته ای عددی 4 الی 30 کاراکتری
        /// </summary>
        [JsonProperty("f35")]
        public string SourceAccountNumber { get; set; }

        /// <summary>
        /// شماره حساب مقصد
        /// مقدار رشته ای عددی 4 الی 30 کاراکتری
        /// </summary>
        [JsonProperty("f36")]
        public string DestinationAccountNumber { get; set; }

        /// <summary>
        /// شماره شبا مبدا
        /// مقدار رشته ای عددی 4 الی 30 کاراکتری
        /// </summary>
        [JsonProperty("f37")]
        public string SourceIBAN { get; set; }

        /// <summary>
        /// شماره شبا مقصد
        /// مقدار رشته ای عددی 4 الی 30 کاراکتری
        /// </summary>
        [JsonProperty("f38")]
        public string DestinationIBAN { get; set; }

        /// <summary>
        /// شماره کارت مبدا
        /// مقدار رشته ای عددی 16 کاراکتری
        /// </summary>
        [JsonProperty("f39")]
        public string SourceCardNumber { get; set; }

        /// <summary>
        /// شماره کارت مقصد
        /// مقدار رشته ای عددی 16 کاراکتری
        /// </summary>
        [JsonProperty("f40")]
        public string DestinationCardNumber { get; set; }

        /// <summary>
        /// نام شخص طرف تراکنش
        /// </summary>
        [JsonProperty("f41")]
        public string TransactionDestinationCustomerName { get; set; }

        /// <summary>
        /// نام خانوادگی شخص طرف تراکنش
        /// </summary>
        [JsonProperty("f42")]
        public string TransactionDestinationFamily { get; set; }

        /// <summary>
        /// کد بانک طرف تراکنش
        /// </summary>
        [JsonProperty("f43")]
        public string TransactionDestinationBankCode { get; set; }

        /// <summary>
        /// نام بانک طرف تراکنش
        /// </summary>
        [JsonProperty("f44")]
        public string TransactionDestinationBankName { get; set; }

        /// <summary>
        /// شماره پایانه
        /// </summary>
        [JsonProperty("f45")]
        public string TerminalId { get; set; }

        /// <summary>
        /// نام شرکت PSP
        /// </summary>
        [JsonProperty("f46")]
        public string TerminalPspName { get; set; }
        //public int? TerminalPspName { get; set; }

        /// <summary>
        /// شماره سریال چک
        /// </summary>
        [JsonProperty("f47")]
        public string ChequeSerialNumber { get; set; }

        /// <summary>
        /// مانده حساب
        /// </summary>
        [JsonProperty("f48")]
        public decimal? AccountBalance { get; set; }

        /// <summary>
        /// مانده حساب مبدا
        /// </summary>
        [JsonProperty("f49")]
        public decimal? SourceAccountBalance { get; set; }

        /// <summary>
        /// مانده حساب مقصد
        /// </summary>
        [JsonProperty("f50")]
        public decimal? DestinationAccountBalance { get; set; }

        /// <summary>
        /// انتقال وجه سیستمی
        /// </summary>
        [JsonProperty("f51")]
        public string TransactionRequestNationalNumber { get; set; }

        /// <summary>
        /// شماره شبای حساب
        /// مقدار رشته ای 26 کاراکتری متشکل از اعداد انگلیسی که با
        /// کاراکترهای IR شروع می شود.
        /// </summary>
        [JsonProperty("f52")]
        public string AccountIBAN { get; set; }

        /// <summary>
        /// کد شرح تراکنش
        /// </summary>
        [JsonProperty("f53")]
        public int? TransactionDescriptionCode { get; set; }

        /// <summary>
        /// کد نوع حساب 
        /// کد 1 : حساب های قرض الحسنه
        /// کد 2 : حساب های کوتاه مدت
        /// کد 3 : حساب های بلند مدت
        /// کد 4 : حساب های جاری با دسته چک
        /// کد 5 : حساب های جاری بدون دسته چک
        /// </summary>
        [JsonProperty("f54")]
        public int AccountTypeCode { get; set; }

        /// <summary>
        /// کد وضعیت حساب
        /// </summary>
        [JsonProperty("f55")]
        public int AccountStatusCode { get; set; }

        /// <summary>
        /// کد کانال تراکنش 
        /// </summary>
        [JsonProperty("f56")]
        public int TransactionChannelCode { get; set; }

        /// <summary>
        /// کد شرکت PSP
        /// </summary>
        [JsonProperty("f57")]
        public int? TerminalPspCode { get; set; }

        /// <summary>
        /// شماره نامه ابلاغ درخواست استعالم سازمان امور مالیاتی کشور
        /// مقدار رشته ای 3 الی 15 کاراکتری
        /// </summary>
        [JsonProperty("ln")]
        public string LetterNumber { get; set; }

        /// <summary>
        /// تاریخ نامه ابالغ درخواست استعالم سازمان امور مالیاتی کشور
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        [JsonProperty("ld")]
        public string LetterDate { get; set; }

        /// <summary>
        /// شماره نامه پاسخ بانک به نامه ابالغ درخواست استعلام سازمان امور مالیاتی کشور
        /// مقدار رشته ای 3 الی 15 کاراکتری
        /// </summary>
        [JsonProperty("rln")]
        public string ResponseLetterNumber { get; set; }

        /// <summary>
        /// تاریخ نامه پاسخ بانک به نامه ابالغ درخواست استعالم سازمان امور مالیاتی کشور
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        [JsonProperty("rld")]
        public string ResponseLetterDate { get; set; }

        /// <summary>
        /// تعداد کل رکوردهای موجود از اطالعات یک مؤدی در بازه استعلامی  مشخص )فیلدهای fr و to )
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        [JsonProperty("trn")]
        public long? TotalRecordNumber { get; set; }

        /// <summary>
        /// نوع حساب 
        /// مقدار عددی 1 یا 2
        /// 1. ریالی
        /// 2. ارزی
        /// </summary>
        [JsonProperty("at")]
        public int AccountType { get; set; }

        /// <summary>
        /// نوع ارز
        /// </summary>
        [JsonProperty("cu")]
        public string CurrencyUnit { get; set; }

        /// <summary>
        /// نرخ لحظه ای برابری ریالی ارز در زمان انجام تراکنش
        /// </summary>
        [JsonProperty("cr")]
        public int? CurrencyRate { get; set; }

        /// <summary>
        /// تاریخ شروع بازه زمانی استعلام اطلاعات
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        [JsonProperty("fr")]
        public string From { get; set; }

        /// <summary>
        /// تاریخ پایان بازه زمانی استعالم اطلاعات 
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        [JsonProperty("to")]
        public string To { get; set; }


        public static BodyData Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new BodyData
            {
                AccountBalance = inputRequest.AccountBalance?.ToSafeDecimal(),
                AccountIBAN = inputRequest.AccountIBAN,
                AccountNumber = inputRequest.AccountNumber,
                CurrencyUnit = inputRequest.CurrencyUnit,
                AccountOpenBranchNumber = inputRequest.AccountOpenBranchNumber,
                CurrencyRate = !string.IsNullOrEmpty(inputRequest.CurrencyRate) ? inputRequest.CurrencyRate.ToSafeInt() : null,
                AccountOpenDate = inputRequest.AccountOpenDate,
                AccountPortion = inputRequest.AccountPortion,
                From = inputRequest.From.DecimalStringToLongString(),
                To = inputRequest.To.DecimalStringToLongString(),
                AccountStatus = inputRequest.AccountStatus,
                AccountStatusCode = inputRequest.AccountStatusCode.SeparateDigit().ToSafeInt(),
                AccountTakeRight = inputRequest.AccountTakeRight,
                AccountTurnOverDateFrom = inputRequest.AccountTurnOverDateFrom?.DecimalStringToLongString() ?? null,
                AccountTurnOverDateTo = inputRequest.AccountTurnOverDateTo?.DecimalStringToLongString() ?? null,
                AccountType = inputRequest.AccountType.SeparateDigit().ToSafeInt(),
                AccountTypeCode = inputRequest.AccountTypeCode.SeparateDigit().ToSafeInt(1),
                AccountTypeStr = !string.IsNullOrEmpty(inputRequest.AccountTypeStr) ? inputRequest.AccountTypeStr : "سپرده",
                BankCode = inputRequest.BankCode,
                BankName = inputRequest.BankName,
                ChequeSerialNumber = inputRequest.ChequeSerialNumber,
                CommercialRegistrationNumber = inputRequest.CommercialRegistrationNumber,
                CtrSerialNumber = inputRequest.CtrSerialNumber,
                CustomerFamily = inputRequest.CustomerFamily,
                CustomerName = inputRequest.CustomerName,
                CustomerNationalNumber = inputRequest.CustomerNationalNumber,
                CustomerType = inputRequest.CustomerType?.ToSafeInt(),
                DestinationAccountBalance = !string.IsNullOrEmpty(inputRequest.DestinationAccountBalance) ? inputRequest.DestinationAccountBalance?.ToSafeDecimal() : null,
                DestinationAccountNumber = inputRequest.DestinationAccountNumber,
                DestinationCardNumber = inputRequest.DestinationCardNumber,
                DestinationIBAN = inputRequest.DestinationIBAN,
                DocumentNumber = !string.IsNullOrEmpty(inputRequest.DocumentNumber) ? inputRequest.DocumentNumber : "0",
                ForeignNationalId = inputRequest.ForeignNationalId,
                Id = inputRequest.Id?.DecimalStringToLong(),
                LetterDate = inputRequest.LetterDate,
                LetterNumber = inputRequest.LetterNumber,
                ReportIssueDate = inputRequest.ReportIssueDate,
                ReportIssueTime = inputRequest.ReportIssueTime,
                ResponseLetterDate = inputRequest.ResponseLetterDate,
                ResponseLetterNumber = inputRequest.ResponseLetterNumber,
                SourceAccountBalance = !string.IsNullOrEmpty(inputRequest.SourceAccountBalance) ? inputRequest.SourceAccountBalance?.ToSafeDecimal() : null,
                SourceAccountNumber = inputRequest.SourceAccountNumber,
                SourceCardNumber = inputRequest.SourceCardNumber,
                SourceIBAN = inputRequest.SourceIBAN,
                SourceId = inputRequest.SourceId?.DecimalStringToLong(),
                SupportAccountNumber = inputRequest.SupportAccountNumber == "0" ? null : inputRequest.SupportAccountNumber?.Replace("ندارد", string.Empty),
                TerminalCode = inputRequest.TerminalCode,
                TerminalId = inputRequest.TerminalId,
                TerminalPspCode = !string.IsNullOrEmpty(inputRequest.TerminalPspCode?.SeparateDigit()) ? inputRequest.TerminalPspCode?.SeparateDigit()?.ToSafeInt() : null,
                TerminalPspName = !string.IsNullOrWhiteSpace(inputRequest.TerminalPspName) ? inputRequest.TerminalPspName : "شرکت ارائه دهنده خدمات پرداخت ندارد",
                TotalRecordNumber = inputRequest.TotalRecordNumber?.DecimalStringToLong(),
                TransactionBranchNumber = inputRequest.TransactionBranchNumber?.ToSafeInt() ?? 0,
                TransactionChannel = inputRequest.TransactionChannel,
                TransactionChannelCode = inputRequest.TransactionChannelCode.SeparateDigit().ToSafeInt(),
                TransactionCode = inputRequest.TransactionCode,
                TransactionCreditorAmount = inputRequest.TransactionCreditorAmount?.ToSafeDecimal(),
                TransactionDate = inputRequest.TransactionDate,
                TransactionDebitAmount = inputRequest.TransactionDebitAmount?.ToSafeDecimal(),
                TransactionDescription = !string.IsNullOrEmpty(inputRequest.TransactionDescription) ? inputRequest.TransactionDescription.RplaceSpecialChar() : "ندارد",
                TransactionDescriptionCode = inputRequest.TransactionDescriptionCode?.ToSafeInt(),
                TransactionDestinationBankCode = inputRequest.TransactionDestinationBankCode,
                TransactionDestinationBankName = !string.IsNullOrEmpty(inputRequest.TransactionDestinationBankName) ? inputRequest.TransactionDestinationBankName.Length < 3 ? $"بانک {inputRequest.TransactionDestinationBankName}" : inputRequest.TransactionDestinationBankName : null,
                TransactionDestinationCustomerName = inputRequest.TransactionDestinationCustomerName,
                TransactionDestinationFamily = inputRequest.TransactionDestinationFamily,
                TransactionRequestNationalNumber = inputRequest.TransactionRequestNationalNumber,
                TransactionSequenceNumber = !string.IsNullOrEmpty(inputRequest.TransactionSequenceNumber) ? inputRequest.TransactionSequenceNumber?.DecimalStringToLong() : null,
                TransactionTime = inputRequest.TransactionTime,
                TransactionUserId = inputRequest.TransactionUserId,
                TransactionDemandantNationalNumber = inputRequest.TransactionDemandantNationalNumber?.SeparateDigit() ?? null
            };
        }
    }
}