using System;
using System.ComponentModel;

namespace Fanap.IPG.Common
{
    public enum MessageCode
    {
        BillPayment = 1001,
        ChargeCard = 1002,
        EPayment = 1003,
        Refund = 1004,
        PayOrder = 1005,
        CardInformation = 1006,
        GetBalance = 1007,
        ChangePin = 1009,
        GetStatement = 1010,
        MCITopup = 1011,
        AccountInformation = 1012,
        TransferToAccount = 1013,
        OnlineBillPayment = 1014,
        PrepareOnlineBill = 1015,
        OnlineBillTracking = 1016,
        ThirdPartyPayment = 1017,
        GetSubAccount = 1018,
        CardAuthenticate = 1019,
        DeactivatePin2 = 1020,
        InstallmentConfirmation = 1021,
        InstallmentPayment = 1022,
        HotCard = 1023,
        PreferredAccount = 1024,
        GetPreferableAccount = 1025,
        VerifyTopup = 1026,
        CardAuthorize = 1027,
        Pin1ChangeWithPhysicalCard = 1028,
        GetIbanInfo = 1029,
        TransferCardToIban = 1030,       


        BillPaymentReverse = 2001,
        ChargeCardReverse = 2002,
        EPaymentReverse = 2003,
        RefundReverse = 2004,
        PayOrderReverse = 2005,
        CardInformationReverse = 2006,
        GetBalanceReverse = 2007,
        ChangePinReverse = 2009,
        GetStatementReverse = 2010,
        MCITopupReverse = 2011,
        AccountInformationReverse = 2012,
        TransferToAccountReverse = 2013,
        OnlineBillReverse = 2014,
        PrepareOnlineBillReverse = 2015,
        OnlineBillTrackingReverse = 2016,
        ThirdPartyPaymentReverse = 2017,
        GetSubAccountReverse = 2018,
        CardAuthenticateReverse = 2019,
        DeactivatePin2Reverse = 2020,
        InstallmentReverse = 2022,
        HotCardReverse = 2023,
        PreferredAccountReverse = 2024,
        GetPreferableAccountReverse = 2025,
        VerifyTopupReverse = 2026,
        Pin1ChangeWithPhysicalCardReverse = 2028,
        GetIbanInfoReverse = 2029,
        TransferCardToIbanReverse = 2030,        


        Confirmation = 3003,
        ConfirmationReverse = 4003
    }
    
    public enum BillOrganization
    {
        Undefined = 0,
        WaterBC = 1,
        PowerBC = 2,
        GasBC = 3,
        TelBC = 4,
        MobileBC = 5,
        MunicipalityBC = 6,
        MunicipalityBC7 = 7,
        Goverment = 8,
        Polis = 9,
        MtnIrancell = 99,
        Thirdparty = 97,
        Unkown = -1
    }

    public enum ResultCode
    {
        UnSuccess = 0,
        Success = 1,
        All = 2
    }

    public enum SettleState
    {
        NotSettled = 0,
        Settled = 1,
        All = 2
    }

    public enum SwitchTerminalType
    {
        //Internet = 59,
        //Kiosk = 13,
        //Mobile = 5,
        //Telephone = 7,
        //Pos = 14,
        //PinPad = 3,
        //ATM = 2,
        //KioskCard = 43,

        Unknown = -1,
        Internet = 59,
        Telephone = 7,
        Mobile = 5, //Send Mobile = 5 for All Mobile Terminal to Switch
        MobileWAP = 61,
        MobileSMS = 65,
        MobileBank = 66,
        MobileBankSMS = 70,
        MobileGPRS = 72,
        MobileBankGPRS = 71,
        Kiosk = 13,
        Pos = 14,
        PinPad = 3,
        ATM = 2,
        KioskCard = 43,
        USSD = 62,
        PayPal = 60,
        EpayPayPal = 64,
        PayPalSMS = 67,
        PayPalUSSD = 68,
        PayPalTV = 69,
        InternetBank = 63,
        PayPalTelephone = 73
    }

    public enum ChannelType
    {
        Unknown = 0,
        Internet = 1,
        TV = 2
    }
    
    //public enum AccountBookKind
    //{
    //    Unknown = 0,
    //    Account = 1,
    //    Card = 2
    //}
    
    public enum UiLanguages
    {
        Unknown = 0,
        Fa = 1,
        En = 2,
        Ar = 3
    }

    public enum SenderPage
    {
        None = 0,
        Mobile = 1,
        PcEpayment = 2

    }
    
    public enum TransactionReverseFlag
    {
        ReverseSucceed = 1,
        ReverseRespond = 2,
        ReverseNotRespond = 3
    }

    public enum ExcelType
    {
        Excel2003 = 0,
        Excel2007 = 1
    }

    public enum DashboardSubsystemAccessLevels
    {
        //items should be added in binary order.
        EPayActions = 1,
        MerchantActions = 2,
        OCP = 4
        //Test=8
        //...
    }

    public enum ExceptionType
    {
        Unknown = 0,
        Info = 1,
        Warning = 2,
        Error = 3,
    }

    public enum ExceptionSource
    {
        Unknown = 0,
        Gateway = 1,
        Interface = 2,
    }

    /// <summary>
    /// Switch Results
    /// </summary>
    
    public enum MessageResult
    {
        NotSend = -2,
        Null = -1,
        Unknown = 0,
        Success = 1,
        AlreadyReversed = 2,
        ErrorTransactionInvalid = 3,
        NoDestinationFound = 4,
        IncorrectAmount = 5,
        RecordNotFound = 6,
        NotApproval = 7,
        LostCard = 8,
        StolenCard = 9,
        IncorrectPin = 10,
        ServiceNotAllowedOnCard = 11,
        CardNotAllowedOnTerminal = 12,
        InvalidAmount = 13,
        RestrictedCard = 14,
        RestrictedWithdrawalNo = 15,
        AllowablePinExceeded = 16,
        IncorrectInterghangeAmount = 17,
        InvalidWorkingDay = 18,
        InactiveCard = 19,
        InternalError = 20,
        NoResponse = 21,
        TimeOut = 22,
        DuplicateMessage = 23,
        AllChargeSold = 24,
        ChargeNotAvalable = 25,
        InsufficiantAmount = 26,
        InvalidIssuer = 27,
        IncompletedTransaction = 28,
        CardNumberNotFound = 29,
        IncorrectCardNumber = 30,
        LowTransactionAmount = 31,
        IncorrectPin1 = 32,
        InvalidOnlineBillRef = 33,
        OutDatedBillRef = 34,
        InvalidCompany = 35,
        IncorrectAccountNumber = 36,
        InactiveAccount = 37,
        ExpiredCard = 38,
        InvalidMerchant = 39,
        BillAlreadyPaid = 40,
        IncorrectBillPayId = 41,
        IncorrectDesCardNumber = 42,
        InvalidShebaNumberInTransaction = 43,
        InvalidInfoInIranianBuy = 44,
        InvalidTransactionPrice = 45,
        MandatoryChangePin = 46,
        TopupUnknownResult = 47,
        MaximumOtpTransactionAmountReached = 48,
        OtpNotConfirmed = 49,
        InvalidIban = 50,
        OrganizationNotPartyToContract=51,
        NumberOfDepositCardCurrentDayTooExceededAllowed=52,
        NumberOfDepositCardCurrentMonthTooExceededAllowed=53,
        IdentityInfoSourceCardNotFoundInTransferTrx=54,
        IdentityInfoDestinationCardNotFoundInTransferTrx=55,
        SourceCardNotAllowedTransferTrx=56,
        DestinationCardNotAllowedTransferTrx=57
    }

    public enum LogActivityType
    {
        [Description("نامشخص")]
        UnKnown = 0,

        [Description("اتصال به درگاه پرداخت")]
        RegisterInvoice = 1,

        [Description("تایید خرید")]
        VerifyPayment = 2,

        [Description("برگشت از خرید")]
        DoRefund = 3,

        [Description("چک کردن نتیجه تراکنش")]
        CheckTransactionResult = 4,

        [Description("پرداخت قبض")]
        RegisterBillInvoice = 5,

        [Description("دریافت نتیجه ریزپرداخت ها")]
        GetSubpaymentsResult = 6,

        [Description("به روز رسانی ریز پرداخت ها")]
        UpdateInvoiceSubpayment = 7,

        [Description("انجام تراکنش خرید")]
        DoPayment = 8,

        [Description("ترجمه سایت")]
        Translating = 9,

        //because having different loggin for ocp is cumbersome
        #region Ocp

        [Description("درگاه خرید آنلاین اقساطی")]
        Ocp = 10,
        [Description("ثبت فاکتور پاد")]
        PodRegisterInvoice = 11,
        [Description("لغو اقساط")]
        DoRefundOCP = 12,
        [Description("به روز رسانی اقساط")]
        ModifyOcpInvoiceInstallment = 13
        #endregion
    }

    public enum MessageDictionaryType
    {
        General = 1,
        Merchant = 2,
        UserRegistration = 3,
        HTML = 10,
        Prefix = 20,
        Suffix = 40,
        SwitchResult = 50,
        BankName = 60,
        Information = 70,
        MaknaRSCode = 80
    }

    public enum ChargeCompany
    {
        Irancell = 9935,
        FanapIC = 9936,
        Mci = 9912,
        Rightel = 9920,
        Jiring1000 = 9913,
        Taliya = 9932,
        IrancellTopup = 9937,
        MciTopup = 9914,
        RightelTopup = 9921,
        ShuttleTopup = 9950,
        FanapMobileTopup = 9990
    }

    public enum ShaparakChargeCompany
    {
        Irancell = 935,
        Mci = 912,
        Rightel = 920,
        Taliya = 932,
        External = 9940
    }

    public enum SwitchRsCode
    {
        Success = 124,
        GeneralError = 000,
        SomeSuccess = 62,
        ChargeNotAvalable = 24,
        DuplicateMessage = 23,
        ErrorTransactionInvalid = 3,
        IncorrectCardNumber = 30,
        OrgHasNoContractWithBank = 35
    }

    public enum MaknaRSCode
    {
        CorrectData = 0,
        IncorrectCode = 1,
        IncorrectAmount = 2,
        IncorrectCodeInReverse = 3,
        IncorrectAmountInReverse = 4,
        IncorrectQuantityInReverse = 5
    }

    public enum MultiPaymentTransferType
    {
        ToAccount = 0,
        ToSheba = 1,
        ToBoth = 2,
        ToSwitch = 3
    }

    public enum PayaStatus
    {
        [Description("نامشخص")]
        Unknown = -1,

        [Description("ارسالی - تایید شده")]
        Confirmed = 0,

        [Description("ارسالی - ارسال شده به بانک مرکزی")]
        Sent = 1,

        [Description("ارسالی - رد شده توسط بانک مرکزی")]
        CentralBank_Rejected = 2,

        [Description("ارسالی - دریافت شده توسط بانک مرکزی")]
        Sent_Recieved = 3,

        [Description("ارسالی - رد شده توسط بانک مقابل")]
        Rejected = 4,

        [Description("ارسالی -  ثبت شده")]
        Registered = 5,

        [Description("ارسالی - حذف شده")]
        Deleted = 6
    }

    public enum Currency
    {
        [Description("ریال")]
        Rial = 364,
        [Description("دلار")]
        Dollar = 840,
        [Description("یورو")]
        Euro = 978,
        [Description("ین")]
        Yen = 392,
        [Description("درهم امارات")]
        Dirham = 784,
        [Description("ریال عربستان")]
        SaudiRiyal = 682,
        [Description("دینار")]
        Dinar = 368
    }
    
    public enum PayvandRSCode
    {
        [Description("خطا در ارتباط با سامانه پیوند")]
        Unkown = 100,
        [Description("عملیات با موفقیت انجام شد")]
        Success = 00,
        [Description("نام کاربری یا کلمه عبور صحیح نمی باشد")]
        UsernameOrPasswordIsWrong = 10,
        [Description("دسترسی به این متد مجاز نمی باشد")]
        NoAllowedOpration = 11,
        [Description("کاربر غیرفعال شده است")]
        UsenameHasBeenBlocked = 12,
        [Description("خطا در فرمت مقادیر ورودی")]
        InvaliData = 13,
        [Description("خطا در رمزگشایی بلاک داده ورودی")]
        ErrorDecryptInputData = 14,
        [Description("خطای داخلی")]
        InternalError = 15,
        [Description("داده ورودی تکراری می باشد")]
        DuplicateInputData = 16,
        [Description("رکورد موردنظر پیدا نشد")]
        NoSearchResult = 17,
        [Description("طول داده ورودی صحیح نمی باشد")]
        IncorrectLongInputData = 18,
        [Description("داده موبایل صحیح نمی باشد")]
        InvalidMobileFormat = 19,
        [Description("در داده ورودی شماره کارت غیرمجاز وجود دارد")]
        InvalidCardNumber = 20,
        [Description("در داده ورودی شماره کارت تکراری وجود دارد")]
        DuplicateCardNumber = 21,
        [Description("داده کارت صحیح نمی باشد")]
        IncorrectCardInformation = 22,
        [Description("ایندکس شماره کارت ورودی صحیح نمی باشد")]
        IncorrectSelectedCard = 23,
        [Description("تعداد کارتها صحیح نمی باشد")]
        InvcorrectCardCount = 24,
        [Description("نام متد صحیح نمی باشد")]
        WrongMethodName = 25,
        [Description("شماره ترتیب صحیح نمی باشد")]
        IncorrectSort = 26
    }

    public enum payvandOperation
    {
        register = 101,
        get = 102,
        edit = 103,
        delete = 104,
        getCardList = 105,
        getCard = 106
    }

    public enum CardOnMobileType
    {
        PayvandCard,
        WithExpDate,
        WithOutExpDate,
    }
    
    public enum StateAction
    {
        ToDefault,
        ToNothing,
    }

    public enum ChargeCardStatus
    {
        [Description("قابل فروش")]
        Saleable = 0,
        [Description("فروخته شده")]
        Saled = 1,
        [Description("تخصیص")]
        Dedicated = 2,
        [Description("مشکوک به تصفیه")]
        Suspicoius = 6,
        [Description("")]
        Unknown = 7

    }

    public enum FinixTransferStatus
    {
        Success = 1,
        Failed = 2,
        PaymentReverseFailed = 3,
        WalletDechargeFailed = 4,
        WalletDechargeAndPayReverseFailed = 5
    }

    public enum BatchBillType
    {
        File = 1,
        BillByBill = 2
    }
    
    public enum SwitchReportTable
    {
        Current = 1,
        Archive = 2
    }
    
    public enum LoginLogReason
    {
        [AttrExtension.EnglishDescription("Wrong Password")]
        [Description("رمز اشتباه")]
        WrongPassword,
        [AttrExtension.EnglishDescription("Other")]
        [Description("سایر")]
        Other,
        [AttrExtension.EnglishDescription("Successful")]
        [Description("موفق")]
        Success
    }

    public enum AccState
    {
        [Description("نامشخص")]
        UnKnown = 0,
        [Description("محاسبه نشده")]
        NotCounted = 1,
        [Description("محاسبه شده")]
        Counted = 2,
        [Description("برگشت شده")]
        Returned = 3,
        [Description("عدم نیاز به محاسبه")]
        NoNeedToBeCounted = 4,
        [Description("نیاز به برگشت")]
        NeedToBeReturned = 6
    }

    public enum BankType
    {
        Pasargad = 0,
        Psp = 1,
        Tourism = 2,
        Taavon = 3,
        Resalat = 4,
        Ghavamin = 5,
        Sepah = 6

    }

    public enum ForbidenCharacterMode
    {
        All = 0,
        Login = 1,
        Page = 2
    }

    public enum SettingsStorage
    {
        Config,
        DB
    }

    public enum ServiceProviders
    {
        None = 0,
        Melli = 1,
        Ayandeh = 2,
        Saman = 3,
        Parsian = 4,
        Mellat = 5,
        Keshavarzi = 6,
        PostBank = 7,
        Iranzamin = 8,
        Sina = 9,
        EghtesadNovin = 10,
        Tejarat = 11,
        Tosee = 12,
        Pasargad = 13,
        ToseeTaavon = 14,
        Dey = 15,
        Noor = 16,
        Ansar = 17,
        Sepah = 18,
        Khavarmianeh = 19,
        Gardeshgari = 20,
        Core = 21,
    }

    public enum ExtraServicesReverseJobType
    {
        CancelIssueCyberCard = 1,
        CancelIssueGiftCard = 2,
        DechargecyberCard = 3,
        PspReverseTransaction = 4,
        Transfermoney = 5
    }

    public enum WebServices
    {
        SwitctInternal
    }
    
    public enum ActionOnCard
    {
        Delete = 1,
        ToDefault = 2,
        ToNothing = 3,
    }

    public enum ChargeCompanyType
    {
        Voucher = 99,
        Topup = 98
    }

    public enum OcpCreditChangeType
    {
        [Description("پیش پرداخت")]
        SubtractPrimary = 1,
        [Description("اقساط")]
        SubtractInstallmentFromJobManager = 2,
        [Description("افزودن وثیقه")]
        AssuranceCredit = 3,
        [Description("اصلاح از پنل")]
        ModifyFromBranchPanel = 4,
        [Description("استرداد")]
        Refund = 5,
        [Description("کنسل شدن سفارش")]
        Reverse = 6,
        [Description("پرداخت پیش از موعد")]
        PreSettlement = 7,
        [Description("تصفیه بانکی")]
        BankSettlement = 8,
        [Description("آزاد سازی وثیقه")]
        ReleaseAssuranceCredit = 9,
        [Description("اصلاح اعتبار بعد از لغو اقساط")]
        ModifyInstallments = 10,
        [Description("طرح ویژه همکاران")]
        HamkaranPlan = 11
    }

    public enum OcpMerchantRequestKind
    {
        GetInvoiceInfoByInvoiceUid = 1,
        GetInvoicesInfoByDate = 2,
        GetInstallmentsInfoByStatus = 3,
        GetPresettlements = 4
    }

    public enum OcpInstallmentStatus
    {
        /// <summary>
        /// اولین وضعیت قسط هست که فعال حساب می شود
        /// </summary>
        [Description("پرداخت نشده")]
        Active = 1,
        [Description("غیر فعال")]
        Inactive = 2,
        [Description("کنسل شده")]
        Canceled = 3,//used in revered and refund scenarios
        [Description("پرداخت شده")]
        Done = 4,
        [Description("در انتظار تصفیه بانک")]
        WaitingForBankSettlement = 5,
        [Description("تصفیه زودتر از موعد")]
        PreSettled = 6
    }

    public enum OcpInstallmentSendingState
    {
        NotSent = 1,
        Sent = 2
    }

    public enum OcpPaymentVerification
    {
        [Description("تایید نشده")]
        VerifySuspend = 0,
        [Description("تایید شده")]
        Verified = 1,
        [Description("برگشت داده شده")]
        Reversed = 2,
        [Description("ثبت شده")]
        InvoiceRegistered = 3,
        /// <summary>
        /// when in primary or reverse it is not successfull and we cannot continue further
        /// </summary>
        [Description("پرداخت مشکل دار")]
        FailedPayment = 4,
        //[Description("مشکل سیستمی")]
        //SystemError = 5 ,
        [Description("استرداد مبلغ")]
        Refunded = 9
    }

    public enum OcpInvoiceOverallStatus
    {
        [Description("تایید نشده")]
        VerifySuspend = 0,
        //removed and replaced by below states
        //[Description("تایید شده")]
        //Verified = 1,//means in progress
        [Description("برگشت داده شده")]
        Reversed = 2,//// if not verified //enum.OcpPaymentVerification
        [Description("ثبت شده")]
        InvoiceRegistered = 3,
        [Description("مشکل دار")]//ممکنه یک پرداخت به مشکل بخوره و کل سفارش متوقف بشه و  نه اینکه یک قسط به مشکل بخوره
        Failed = 4,
        //[Description("پرداخت مشکل دار سیستمی")]
        //SystemError = 5,
        //new states
        [Description("در جریان")]
        InProgress = 6,// not set anywhere
        [Description("تصفیه زودتر از موعد شده")]
        PreSettled = 7, // we have the same status for all installments
        [Description("تصفیه شده در سر رسید")]
        AllSettled = 8, // not set anywhere 
        [Description("استرداد مبلغ")]
        Refunded = 9, // can be checked if DoRefundAmount > 0 

        ////new states instead of temp verification states
        //[Description("نا موفق")]
        //Failed = 11,

    }

    public enum OcpMerchantAct
    {
        DoRefund = 1,
        DoVerify = 2,
        UpdateInvoice = 3,
        MultiBillPayment = 4,
        Epayment = 5,
        BillPayment = 6,
        ChargeCardPayment = 7
    }

    public enum MbsTransferType
    {
        [Description("پیش پرداخت")]
        Primary = 0,
        [Description("قسط")]
        Installment = 1,
        [Description("برگشت")]
        Reverse = 2,
        [Description("استرداد مبلغ")]
        Refund = 3,
        [Description("تصفیه زودتر از موعد")]
        PreSettlement = 4,
        //[Description("تصفیه بانکی")]
        //InstallmentBankSettlement = 5,

        //[Description("کارمزد بانک")]//it is not used actually and we use another table for keeping this history
        //BankCommision = 6
    }
   
    //public enum RedisTicksType
    //{
    //    Default=0,
    //    Ocp = 1,
    //}

    /// <summary>
    /// used for cacheManager class and also if enabled i Redis
    /// </summary>
    
    public enum KeyNames
    {
        //numeric types
        GiftCardReferenceNumber,
        PayvandSeqCounter,
        ShaparakPayvandSeqCounter,
        BatchBillNumber,
        //collection types
        MerchantPool,
        SessionPool,
        DuplicateTransaction,
        /// <summary>
        /// used for Messages _referenceNumber in Message class & transactions table
        /// </summary>
        ReferenceNumber,
        /// <summary>
        /// used for Messages _seqCounter in Message class & transactions table
        /// </summary>
        SeqCounter,
        ShaparakPayvandReferenceNumber,
        InvoiceUID,
        PayvandReferenceNumber,
        Rrn
    }
    
    public enum ModernTerminal
    {
        Unknown = 0,
        Internet = 1,
        Kiosk = 2,
        Mobile = 3,
        Telephone = 4,
        Internal = 5,
        PayPal = 6,
        MobileWAP = 7,
        Pos = 8,
        PinPad = 9,
        ATM = 10,
        USSD = 11,
        InternetBank = 12,
        EpayPayPal = 13,
        MobileSMS = 14,
        MobileBank = 15,
        PayPalSMS = 16,
        PayPalUSSD = 17,
        PayPalTV = 18,
        KioskCard = 19,
        MobileBankSMS = 20,
        MobileBankGPRS = 21,
        MobileGPRS = 22,
        PayPalTelephone = 23,
        Finix = 24,
        ESB = 25,
        Pod = 26,
        PayMakers = 27
    }
    
    public enum BatchType
    {
        File = 1,
        BillByBill = 2
    }
    
    public enum RedisTransState
    {
        SendedToSwitch,
        ReceivedFromSwitch,
        InsertedToDB
    }

    public enum SwitchReportType
    {
        Bill = 1001,
        Charge = 1002,
        TopUp = 1011,
        TransferToCard = 1005,
        TransferToAccount = 1013
    }
    
    public enum MobileCompany
    {
        AllIranMobile,
        PermanentMci,
        GlobalIranMobile
    }

    public enum ShenasnameType
    {
        Asli = 1,
        AlmosannaGhadim = 2,
        AlmosannaJadid = 3
    }
    
    public enum RelationType
    {
        Unknown = 0,          // نامشخص
        Owner = 1,          // صاحب سپرده
        Signer = 2,         // صاحب امضاء
        Owner_Signer = 3,   // صاحب سپرده و امضا
        Opener = 4,         // بازکننده
        Reagent = 5,         // معرف
        Removed = 6         // حذف شده
    }
    
    public enum ActionType
    {
        Connect = 1000,

        Core_GetCustomerInfo = 2000,
        Core_OpenDeposit = 2001,
        Core_CreateRealCustomer = 2002,
        Core_CreateLoan = 2003,
        Core_DepositInquiryBaseOnIban = 2004,
        Core_GetGuaranteeAuthenticity = 2005,
        Core_GetLoanList = 2006,
        Core_GetLoanInstallment = 2007,
        Core_DemandAlarmCall = 2008,
        Core_DemandGenerateMissionResult = 2009,
        Core_PayInstallment = 2010,
        Core_GetDepositIbanInfo = 2011,
        Core_SearchLoanFileList = 2012,
        Core_GetPayaList = 2013,
        Core_IssuePaya = 2014,
        Core_GetCustomerDeposits = 2015,
        Core_InquiryCustomerFingerPrint = 2016,
        Core_GetStrictCustomerInfo = 2017,
        Core_OpenDepositWithInterest = 2018,
        Core_GetDepositInfo = 2019,
        Core_GetShebaNumberByCustomerRelation = 2020,
        Core_GetDepositInfoByShebaNumber = 2021,
        Core_GetDepositNumebrByShebaNumber = 2022,
        Core_GetUserBranchAccess = 2023,
        Core_IssueDocument = 2024,
        Core_GetLoanTypeListWithScore = 2025,
        Core_InstallmentRepayment = 2026,
        Core_ValidationOfDocumentAndDeposit = 2027,
        Core_GetCustomersByContactNumber = 2028,
        Core_ConvertDepositToShebaNumber = 2029,
        Core_IssueSatna = 2030,
        Core_ApproveSatna = 2031,
        Core_DepositToDeposit = 2032,
        Core_GetDepositAmount = 2033,
        Core_BlockDeposit = 2034,
        Core_UnblockDeposit = 2035,
        Core_TotallyUnblockAndTransferMoney = 2036,
        Core_UnblockAndTransferMoney = 2037,
        Core_GetLoanList_Ver2 = 2038,
        Core_GetLoanInstallment_Ver2 = 2039,
        Core_IssueDocumentByPurePaymentId = 2040,
        Core_GetDepositBillStructure = 2041,
        Core_GetBillNumberGeneratorDoc = 2042,
        Core_AddAssurnace = 2043,
        Core_ReleaseAssurance = 2044,
        Core_ReverseDepositTransaction = 2045,
        Core_SearchAssurance = 2046,
        Core_AddAssuranceToFile = 2047,
        Core_ViewBalanceDeposit = 2048,
        Core_SearchGuaranteedLoanFile = 2049,
        Core_LcCurrencyRateService = 2050,
        Core_BuyCurrency = 2051,
        Core_VerifyCustomerMobileNumber = 2052,
        Core_PushCustomerInquiryInfo = 2053,
        Core_GetTaxationAffairsLoginTicket = 2054,
        Core_GetPCstmrInfo = 2055,
        Core_GetLoanList_Ver3 = 2056,
        Core_SearchGuaranteedLoanFile_Ver2 = 2057,
        Core_SearchDepositAllowedSignatures = 2058,

        Core_SearchCustomerDeposits = 2059,
        Core_SearchDeposit = 2060,
        Core_PayaTransferMoney = 2061,
        Core_SatnaTransferMoney = 2062,
        Core_GetDepositInvoice = 2063,
        Core_SettleToDeposit = 2064,


        Cms_GetCardList = 3000,
        Cms_GetCardDeposits = 3001,
        Cms_IssueDebitCard = 3002,
        Cms_GetVTMIssuedCards = 3003,
        Cms_EnableVTMIssuedCardAfterPrint = 3004,
        Cms_SetBlockCard = 3005,
        Cms_IssueExchangeBonCard = 3006,
        Cms_EnableBonCard = 3007,
        Cms_GetCardsByMobile = 3008,
        Cms_DeliverCard = 3009,
        Cms_Core_GetShebaByCardPAN = 4000,

        GetBankInfo = 5000,
    }
    
    public enum IbanAccessType
    {
        FullAccess = 1,
        SimpleAccess = 2
    }
    
    public enum GuaranteeAuthenticityMessageType
    {
        GuaranteeAuthenticityBaseOnSepamCode = 1,
        GuaranteeAuthenticityBaseOnGuaranteeCode = 2
    }
    
    public enum DepositKind
    {
        UnKnown = 0,    // معمولی
        Ordinary = 1,   // كوتاه مدت
        LongTime = 2,   // بلند مدت
        Stored = 3,     // اندوخته
        Saved = 4,      //پس انداز
        Cheque = 5,     //جاري
        Navid = 6,      //نوید
        Shenavar = 7,    //شناور
        Javid = 8       // جاوید

    }

    [Flags]
    public enum WithdrawTool
    {
        Cheque = 1, // چک
        PaymentOrder = 2, // دستور پرداخت
        Card = 4, // کارت
        InterDoc = 8, // سند داخلی
        Internet = 16, // اینترنتی
        Telephone = 32 // تلفنی
    }
}

