using Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Calculate.Models.SubModels;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Calculate.Models
{
    public class OutputRequest
    {
        /// <summary>
        ///  شماره ردیف رکورد در بسته )یکتا به ازای هر بسته(
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// شماره رکورد ارسالی مبدا. این فیلد شماره ردیف اطلاعات مبدا می باشد
        /// </summary>

        public string SourceId { get; set; }

        /// <summary>
        /// نوع مشتری
        /// فقط شامل مقدار عددی )اعداد انگلیسی( 1 تا 5 ):1 حقیقی ایرانی، :2
        ///حقوقی ایرانی، :3 اتباع خارجی حقیقی، :4 اتباع خارجی حقوقی، :5مشترک)
        /// </summary>
        public string CustomerType { get; set; }

        /// <summary>
        /// نام صاحب حساب
        /// مقدار رشته ای 0 الی 2500 کاراکتری 
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        ///نام خانوادگی صاحب حساب
        ///مقدار رشته ای 3 الی 2500 کاراکتری 
        /// </summary>
        public string CustomerFamily { get; set; }

        /// <summary>
        ///شماره ملی صاحب حساب
        ///مقدار رشته ای عددی 0 الی 2500 کاراکتری ( شامل کاراکتر اعداد انگلیسی و کاراکتر "|" (
        ///ساختار شماره ملی در حالت نوع حساب مشارکتی نیز بررسی می گردد و هر شماره ملی می بایست 10 کاراکتری )صفرهای سمت چپ حذف نشود(باشد.
        /// </summary>
        public string CustomerNationalNumber { get; set; }

        /// <summary>
        ///شناسه ملی صاحب حساب
        ///مقدار رشته ای عددی 0 الی 2500 کاراکتری ( شامل کاراکتر اعداد انگلیسی و کاراکتر "|" (
        ///    نکته : ساختار شناسه ملی در حالت نوع مشترک بررسی می گردد و هر شناسه ملی می بایست 11 کاراکتری باشد )صفرهای سمت چپ حذف نشود(
        /// </summary>
        public string CommercialRegistrationNumber { get; set; }

        /// <summary>
        ///شماره اتباع خارجی
        /// </summary>
        public string ForeignNationalId { get; set; }

        /// <summary>
        ///نام بانک )ارسال کننده اطلاعات( 
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// کد بانک 
        /// کد 3 رقمی
        /// مثال : 017
        /// </summary>
        public string BankCode { get; set; }

        /// <summary>
        ///کد شعبه افتتاح کننده حساب
        /// </summary>
        public string AccountOpenBranchNumber { get; set; }

        /// <summary>
        /// شماره حساب
        /// </summary>
        public string AccountNumber { get; set; }

        /// <summary>
        /// نوع حساب )به عنوان مثال : سپرده جاری ، قرض الحسنه و غیره( 
        /// </summary>
        public string AccountTypeStr { get; set; }

        /// <summary>
        /// شرح تراکنش)ثبت شده توسط کاربر بانک یا سامانه های نرم افزاری بانک(
        /// </summary>
        public string TransactionDescription { get; set; }

        /// <summary>
        /// تاریخ افتتاح حساب
        /// تاریخ شمسی
        /// YYYYMMDD
        /// </summary>
        public string AccountOpenDate { get; set; }

        /// <summary>
        /// وضعیت حساب 
        /// مثال: فعال، راکد
        /// </summary>
        public string AccountStatus { get; set; }

        /// <summary>
        /// حق برداشت
        /// مقدار 1 = حق برداشت دارد 
        /// مقدار 0 = حق برداشت ندارد و یا هر مقداری که نشان دهنده حق برداشت فرد نباشد
        /// </summary>
        public string AccountTakeRight { get; set; }

        /// <summary>
        /// درصد قدرالسهم
        /// </summary>
        public string AccountPortion { get; set; }

        /// <summary>
        /// شماره حساب پشتیبان
        /// درصورت وجود چندین شماره حساب پشتیبان، حساب پشتیبان تامین کننده وجه تراکنش موردنظر درج گردد
        /// </summary>
        public string SupportAccountNumber { get; set; }

        /// <summary>
        /// گردش حساب از تاریخ
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        public string AccountTurnOverDateFrom { get; set; }

        /// <summary>
        /// گردش حساب تا تاریخ
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        public string AccountTurnOverDateTo { get; set; }

        /// <summary>
        /// تاریخ اخذ گزارش
        /// تاریخ استخراج اطلاعات جهت ارسال به سازمان
        /// YYYYMMDD
        /// </summary>
        public string ReportIssueDate { get; set; }

        /// <summary>
        /// ساعت اخذ گزارش
        /// زمان استخراج اطلاعات جهت ارسال به سازمان
        /// ساعت و دقیقه و ثانیه 6 کاراکتری با فرمت
        /// HHMMSS
        /// </summary>
        public string ReportIssueTime { get; set; }

        /// <summary>
        /// ردیف
        /// </summary>        
        public string TransactionSequenceNumber { get; set; }

        /// <summary>
        /// تاریخ تراکنش
        /// تاریخ شمسی
        /// YYYYMMDD
        /// </summary>
        public string TransactionDate { get; set; }

        /// <summary>
        /// زمان تراکنش
        /// ساعت و دقیقه و ثانیه 6 کاراکتری با فرمت
        /// HHMMSS
        /// </summary>
        public string TransactionTime { get; set; }

        /// <summary>
        /// کد شعبه عامل تراکنش
        /// </summary>
        public string TransactionBranchNumber { get; set; }

        /// <summary>
        /// کد کاربر
        /// </summary>
        public string TransactionUserId { get; set; }

        /// <summary>
        /// کد تراکنش 
        /// </summary>
        public string TransactionCode { get; set; }

        /// <summary>
        /// کانال تراکنش
        /// به عنوان مثال :Internet , branch , pos
        /// </summary>
        public string TransactionChannel { get; set; }

        /// <summary>
        /// کد ترمینال
        /// </summary>
        public string TerminalCode { get; set; }

        /// <summary>
        /// شماره سند 
        /// </summary>
        public string DocumentNumber { get; set; }

        /// <summary>
        /// مبلغ بدهکار 
        /// </summary>
        public string TransactionDebitAmount { get; set; }

        /// <summary>
        /// مبلغ بستانکار
        /// مبلغ درج شده در این فیلد می بایست از نوع ارزی باشد
        /// </summary>
        public string TransactionCreditorAmount { get; set; }

        /// <summary>
        /// شماره ملی / شناسه ملی / کد اتباع خارجی درخواست کننده تراکنش
        /// </summary>
        public string TransactionDemandantNationalNumber { get; set; }

        /// <summary>
        /// شماره سریال فرم CTR
        /// شماره سریال فرم افراد مشکوک به پولشویی در صورت وجود
        /// </summary>
        public string CtrSerialNumber { get; set; }

        /// <summary>
        /// شماره حساب مبدا
        /// مقدار رشته ای عددی 4 الی 30 کاراکتری
        /// </summary>
        public string SourceAccountNumber { get; set; }

        /// <summary>
        /// شماره حساب مقصد
        /// مقدار رشته ای عددی 4 الی 30 کاراکتری
        /// </summary>
        public string DestinationAccountNumber { get; set; }

        /// <summary>
        /// شماره شبا مبدا
        /// مقدار رشته ای عددی 4 الی 30 کاراکتری
        /// </summary>
        public string SourceIBAN { get; set; }

        /// <summary>
        /// شماره شبا مقصد
        /// مقدار رشته ای عددی 4 الی 30 کاراکتری
        /// </summary>
        public string DestinationIBAN { get; set; }

        /// <summary>
        /// شماره کارت مبدا
        /// مقدار رشته ای عددی 16 کاراکتری
        /// </summary>
        public string SourceCardNumber { get; set; }

        /// <summary>
        /// شماره کارت مقصد
        /// مقدار رشته ای عددی 16 کاراکتری
        /// </summary>
        public string DestinationCardNumber { get; set; }

        /// <summary>
        /// نام شخص طرف تراکنش
        /// </summary>
        public string TransactionDestinationCustomerName { get; set; }

        /// <summary>
        /// نام خانوادگی شخص طرف تراکنش
        /// </summary>
        public string TransactionDestinationFamily { get; set; }

        /// <summary>
        /// کد بانک طرف تراکنش
        /// </summary>
        public string TransactionDestinationBankCode { get; set; }

        /// <summary>
        /// نام بانک طرف تراکنش
        /// </summary>
        public string TransactionDestinationBankName { get; set; }

        /// <summary>
        /// شماره پایانه
        /// </summary>
        public string TerminalId { get; set; }

        /// <summary>
        /// نام شرکت PSP
        /// </summary>        
        public string TerminalPspName { get; set; }

        /// <summary>
        /// شماره سریال چک
        /// </summary>
        public string ChequeSerialNumber { get; set; }

        /// <summary>
        /// مانده حساب
        /// </summary>

        public string AccountBalance { get; set; }

        /// <summary>
        /// مانده حساب مبدا
        /// </summary>        
        public string SourceAccountBalance { get; set; }

        /// <summary>
        /// مانده حساب مقصد
        /// </summary>        
        public string DestinationAccountBalance { get; set; }

        /// <summary>
        /// انتقال وجه سیستمی
        /// </summary>
        public string TransactionRequestNationalNumber { get; set; }

        /// <summary>
        /// شماره شبای حساب
        /// مقدار رشته ای 26 کاراکتری متشکل از اعداد انگلیسی که با
        /// کاراکترهای IR شروع می شود.
        /// </summary>
        public string AccountIBAN { get; set; }

        /// <summary>
        /// کد شرح تراکنش
        /// </summary>
        public string TransactionDescriptionCode { get; set; }

        /// <summary>
        /// کد نوع حساب 
        /// کد 1 : حساب های قرض الحسنه
        /// کد 2 : حساب های کوتاه مدت
        /// کد 3 : حساب های بلند مدت
        /// کد 4 : حساب های جاری با دسته چک
        /// کد 5 : حساب های جاری بدون دسته چک
        /// </summary>
        public string AccountTypeCode { get; set; }

        /// <summary>
        /// کد وضعیت حساب
        /// </summary>
        public string AccountStatusCode { get; set; }

        /// <summary>
        /// کد کانال تراکنش 
        /// </summary>
        public string TransactionChannelCode { get; set; }

        /// <summary>
        /// کد شرکت PSP
        /// </summary>
        public string TerminalPspCode { get; set; }

        /// <summary>
        /// شماره نامه ابلاغ درخواست استعالم سازمان امور مالیاتی کشور
        /// مقدار رشته ای 3 الی 15 کاراکتری
        /// </summary>
        public string LetterNumber { get; set; }

        /// <summary>
        /// تاریخ نامه ابالغ درخواست استعالم سازمان امور مالیاتی کشور
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        public string LetterDate { get; set; }

        /// <summary>
        /// شماره نامه پاسخ بانک به نامه ابالغ درخواست استعلام سازمان امور مالیاتی کشور
        /// مقدار رشته ای 3 الی 15 کاراکتری
        /// </summary>
        public string ResponseLetterNumber { get; set; }

        /// <summary>
        /// تاریخ نامه پاسخ بانک به نامه ابالغ درخواست استعالم سازمان امور مالیاتی کشور
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        public string ResponseLetterDate { get; set; }


        /// <summary>
        /// تعداد کل رکوردهای موجود از اطالعات یک مؤدی در بازه استعلامی  مشخص )فیلدهای fr و to )
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        public string TotalRecordNumber { get; set; }

        /// <summary>
        /// نوع حساب 
        /// مقدار عددی 1 یا 2
        /// 1. ریالی
        /// 2. ارزی
        /// </summary>
        public string AccountType { get; set; }

        /// <summary>
        /// نوع ارز
        /// </summary>
        public string CurrencyUnit { get; set; }

        /// <summary>
        /// نرخ لحظه ای برابری ریالی ارز در زمان انجام تراکنش
        /// </summary>        
        public string CurrencyRate { get; set; }

        /// <summary>
        /// تاریخ شروع بازه زمانی استعلام اطلاعات
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        public string From { get; set; }

        /// <summary>
        /// تاریخ پایان بازه زمانی استعلام اطلاعات 
        /// تاریخ شمسی 8 کاراکتری
        /// YYYYMMDD
        /// </summary>
        public string To { get; set; }

        public static OutputRequest Set(TaxPayerInputData inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                AccountBalance = inputRequest.AccountBalance,
                AccountIBAN = inputRequest.AccountIBAN,
                AccountNumber = inputRequest.AccountNumber,
                AccountOpenBranchNumber = inputRequest.AccountOpenBranchNumber,
                AccountOpenDate = inputRequest.AccountOpenDate,
                AccountPortion = inputRequest.AccountPortion,
                AccountStatus = inputRequest.AccountStatus,
                AccountStatusCode = inputRequest.AccountStatusCode,
                AccountType = inputRequest.AccountType,
                CurrencyUnit = inputRequest.CurrencyUnit,
                CurrencyRate = inputRequest.CurrencyRate,
                From = inputRequest.From,
                To = inputRequest.To,
                AccountTakeRight = inputRequest.AccountTakeRight,
                AccountTurnOverDateFrom = inputRequest.AccountTurnOverDateFrom,
                AccountTurnOverDateTo = inputRequest.AccountTurnOverDateTo,
                AccountTypeCode = inputRequest.AccountTypeCode,
                AccountTypeStr = inputRequest.AccountTypeStr,
                BankCode = inputRequest.BankCode,
                BankName = inputRequest.BankName,
                ChequeSerialNumber = inputRequest.ChequeSerialNumber,
                CommercialRegistrationNumber = inputRequest.CommercialRegistrationNumber,
                CtrSerialNumber = inputRequest.CtrSerialNumber,
                CustomerFamily = inputRequest.CustomerFamily,
                CustomerName = inputRequest.CustomerName,
                CustomerNationalNumber = inputRequest.CustomerNationalNumber,
                CustomerType = inputRequest.CustomerType,
                DestinationAccountBalance = inputRequest.DestinationAccountBalance,
                DestinationAccountNumber = inputRequest.DestinationAccountNumber,
                DestinationCardNumber = inputRequest.DestinationCardNumber,
                DestinationIBAN = inputRequest.DestinationIBAN,
                DocumentNumber = inputRequest.DocumentNumber,
                ForeignNationalId = inputRequest.ForeignNationalId,
                Id = inputRequest.Id,
                LetterDate = inputRequest.LetterDate,
                LetterNumber = inputRequest.LetterNumber,
                ReportIssueDate = inputRequest.ReportIssueDate,
                ReportIssueTime = inputRequest.ReportIssueTime,
                ResponseLetterDate = inputRequest.ResponseLetterDate,
                ResponseLetterNumber = inputRequest.ResponseLetterNumber,
                SourceAccountBalance = inputRequest.SourceAccountBalance,
                SourceAccountNumber = inputRequest.SourceAccountNumber,
                SourceCardNumber = inputRequest.SourceCardNumber,
                SourceIBAN = inputRequest.SourceIBAN,
                SourceId = inputRequest.SourceId,
                SupportAccountNumber = inputRequest.SupportAccountNumber,
                TerminalCode = inputRequest.TerminalCode,
                TerminalId = inputRequest.TerminalId,
                TerminalPspCode = inputRequest.TerminalPspCode,
                TerminalPspName = inputRequest.TerminalPspName,
                TotalRecordNumber = inputRequest.TotalRecordNumber,
                TransactionBranchNumber = inputRequest.TransactionBranchNumber,
                TransactionChannel = inputRequest.TransactionChannel,
                TransactionChannelCode = inputRequest.TransactionChannelCode,
                TransactionCode = inputRequest.TransactionCode,
                TransactionCreditorAmount = inputRequest.TransactionCreditorAmount,
                TransactionDate = inputRequest.TransactionDate,
                TransactionDebitAmount = inputRequest.TransactionDebitAmount,
                TransactionDemandantNationalNumber = inputRequest.TransactionDemandantNationalNumber,
                TransactionDescription = inputRequest.TransactionDescription,
                TransactionDescriptionCode = inputRequest.TransactionDescriptionCode,
                TransactionDestinationBankCode = inputRequest.TransactionDestinationBankCode,
                TransactionDestinationBankName = inputRequest.TransactionDestinationBankName,
                TransactionDestinationCustomerName = inputRequest.TransactionDestinationCustomerName,
                TransactionDestinationFamily = inputRequest.TransactionDestinationFamily,
                TransactionRequestNationalNumber = inputRequest.TransactionRequestNationalNumber,
                TransactionSequenceNumber = inputRequest.TransactionSequenceNumber,
                TransactionTime = inputRequest.TransactionTime,
                TransactionUserId = inputRequest.TransactionUserId
            };
        }
    }
}