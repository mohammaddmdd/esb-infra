using System.ComponentModel;

namespace IPG.CommonLibrary
{
    //public enum MessageResult
    //{
    //    NotSend = -2,
    //    Null = -1,
    //    Unknown = 0,
    //    Success = 1,
    //    AlreadyReversed = 2,
    //    ErrorTransactionInvalid = 3,
    //    NoDestinationFound = 4,
    //    IncorrectAmount = 5,
    //    RecordNotFound = 6,
    //    NotApproval = 7,
    //    LostCard = 8,
    //    StolenCard = 9,
    //    IncorrectPin = 10,
    //    ServiceNotAllowedOnCard = 11,
    //    CardNotAllowedOnTerminal = 12,
    //    InvalidAmount = 13,
    //    RestrictedCard = 14,
    //    RestrictedWithdrawalNo = 15,
    //    AllowablePinExceeded = 16,
    //    IncorrectInterghangeAmount = 17,
    //    InvalidWorkingDay = 18,
    //    InactiveCard = 19,
    //    InternalError = 20,
    //    NoResponse = 21,
    //    TimeOut = 22,
    //    DuplicateMessage = 23,
    //    AllChargeSold = 24,
    //    ChargeNotAvalable = 25,
    //    InsufficiantAmount = 26,
    //    InvalidIssuer = 27,
    //    IncompletedTransaction = 28,
    //    CardNumberNotFound = 29,
    //    IncorrectCardNumber = 30,
    //    LowTransactionAmount = 31,
    //    IncorrectPin1 = 32,
    //    InvalidOnlineBillRef = 33,
    //    OutDatedBillRef = 34,
    //    InvalidCompany = 35,
    //    IncorrectAccountNumber = 36,
    //    InactiveAccount = 37,
    //    ExpiredCard = 38,
    //    InvalidMerchant = 39,
    //    BillAlreadyPaid = 40,
    //    IncorrectBillPayId = 41,
    //    InvalidMobileNumberFormat = 42
    //}
    //public enum MessageCode
    //{
    //    BillPayment = 1001,
    //    ChargeCard = 1002,
    //    EPayment = 1003,
    //    Refund = 1004,
    //    PayOrder = 1005,
    //    CardInformation = 1006,
    //    GetBalance = 1007,
    //    ChangePin = 1009,
    //    GetStatement = 1010,
    //    MCITopup = 1011,
    //    AccountInformation = 1012,
    //    TransferToAccount = 1013,
    //    OnlineBillPayment = 1014,
    //    PrepareOnlineBill = 1015,
    //    OnlineBillTracking = 1016,
    //    ThirdPartyPayment = 1017,
    //    GetSubAccount = 1018,
    //    CardAuthenticate = 1019,

    //    BillPaymentReverse = 2001,
    //    ChargeCardReverse = 2002,
    //    EPaymentReverse = 2003,
    //    RefundReverse = 2004,
    //    PayOrderReverse = 2005,
    //    CardInformationReverse = 2006,
    //    GetBalanceReverse = 2007,
    //    ChangePinReverse = 2009,
    //    GetStatementReverse = 2010,
    //    MCITopupReverse = 2011,
    //    AccountInformationReverse = 2012,
    //    TransferToAccountReverse = 2013,
    //    OnlineBillReverse = 2014,
    //    PrepareOnlineBillReverse = 2015,
    //    OnlineBillTrackingReverse = 2016,
    //    ThirdPartyPaymentReverse = 2017,
    //    GetSubAccountReverse=2018,
    //    CardAuthenticateReverse = 2019,
    //}

    public enum ModernResult
    {
        Cms_Unknown = 3000,
        Cms_Success = 3001,
        Cms_CoreTimeOut = 3002,
        Cms_CmsTimeOut = 3003,
        Cms_InvalidPinLength = 3004,
        Cms_InvalidLifeTime = 3005,
        Cms_BussinesException = 3006,
        Cms_SystemException = 3007,
        Cms_SecurityException = 3008,
        Cms_InvalidInputData = 3009,
        Cms_InvalidCardPan = 3010,
        Cms_DateFrom = 3011,
        Cms_DateTo = 3012,
        Cms_CoreException = 3013,
        Cms_GreatAmount = 3014,
        Cms_NoAccessToCard = 3015,
        Cms_CouldNotGetCardList = 3016,
        Cms_Type = 3017,
        Cms_FilterList1 = 3018,
        Cms_FilterList2 = 3019,
        Cms_Currency = 3020,
        Cms_Cycle = 3021,
        Cms_CycleCount = 3022,
        Cms_ApplyTransactionFilter = 3023,
        Cms_AmountOrCount = 3024,
        Cms_ValueOfOnUs = 3025,
        Cms_CardServiceId = 3026,
        Cms_NotExistStatement = 3027,
        Cms_CyberCardCountLimited = 3028,
        Cms_CardDoesNotHaveCustomer = 3029,
        Cms_TextOnCardIsNotValid = 3030,
        Cms_KioskOrgId = 3031,
        Cms_CardsCount = 3032,
        Cms_Date = 3033,
        Cms_Time = 3034,
        Cms_TerminalId = 3035,
        Cms_BranchCode = 3036,
        Cms_OrigDate = 3037,
        Cms_OrigTime = 3038,
        Cms_TextOnCard = 3039,
        Cms_General = 3040,
        Cms_InvalidOrigTrx = 3041,
        Cms_GiftCardHasBeenReversedBefore = 3042,
        Cms_Repetitive_Transfer_Reversion=5020,
    }
    public enum AccountState
    {
        Unknown = 0,
        Active = 1,
        Block = 2,
        Registered = 3
    }
    public enum ChargeCardAmount
    {
        Unknown = 0,
        CC1000 = 10000,
        CC2000 = 20000,
        CC5000 = 50000,
        CC10000 = 100000,
        CC20000 = 200000,
        CC50000 = 500000,
        CC100000 = 1000000
    }
    public enum PinType
    {
        Unknown = 0,
        Pin1 = 1,
        Pin2 = 2
    }
    public enum Language
    {
        Unknown = 0,
        Fa = 1,
        En = 2
    }
    public enum BalanceType
    {
        Unknown = 0,
        [Description("مانده واقعی")]
        Ledger = 1,
        [Description("قابل برداشت")]
        Avalailble = 2

    }
    public enum BalanceKind
    {
        Unknown = 0,
        D = 1,
        C = 2
    }
    public enum AccountType
    {
        Unknown = 0,
        Main = 1,
        Subsidiary = 2
    }
    public enum AccountKind
    {
        Unknown = 0,
        Current = 1,
        Saving = 2
    }
    

    public enum MPaymentUserSate
    {
        Unknown = 0,
        Active = 1,
        Inactive = 2
    }
    public enum MPayAuthenticateResult
    {
        Unknown = 0,
        NotFound = 1,
        InvalidCode = 2,
        InactiveUser = 3
    }
    public enum RequestKind
    {
        GetCommision = 1,
        GetTransaction = 2,
        GetAllPosTransactions = 3,
        GetBillInvoice = 4,
        BillPrsByBillInfo = 5,
        BillPrsByDate = 6,
        TransactionGetByRefIdAndDate = 7,
        GetTransReportByOrgIdAndDate = 8,
        GetInvoiceState = 9,
        ReportWithRefID2 = 10

    }
    public enum StatementType
    {
        Unknown = 0,
        D = 1,
        C = 2
    }
    public enum SubPaySendingState
    {
        NotSent = 1,
        Sent = 2
    }


    public enum SubPayStatus
    {
        Active = 1,
        Inactive = 2,
        Canceled = 3,
        Done = 4
    }
 



    public enum MciTopup
    {
        Unknown = 0,
        CC1000 = 10000,
        CC2000 = 20000,
        CC5000 = 50000,
        CC10000 = 100000,
        CC20000 = 200000
    }
    //public enum ChargeCompany
    //{
    //    Irancell = 9935,
    //    FanapIC = 9936,
    //    Mci = 9912,
    //    Rightel = 9920,
    //    Jiring1000 = 9913,
    //    Taliya = 9932,
    //    IrancellTopup = 9937,
    //    MciTopup = 9914
    //}
   
    public enum PaymentVerification
    {
        [Description("در انتظار تایید")]
        VerifySuspend = 0,
        [Description("تایید شده")]
        Verified = 1,
        [Description("برگشت خورده")]
        Reversed = 2,
        [Description("ثبت شده")]
        InvoiceRegistered = 3,
        [Description("ناموفق")]
        FailedPayment = 4,
        [Description("خطای سیستمی")]
        SystemError = 5
        //this state accur when payment is success but we have error in insert transaction,so we reverse the payment.
        //also in check payment result we want say to merchant that's not succeed.
    }
 


    public enum MerchantAct
    {
        DoRefund = 1,
        DoVerify = 2,
        UpdateInvoice = 3,
        MultiBillPayment = 4,
        Epayment = 5,
        BillPayment = 6,
        ChargeCardPayment = 7,
        SwMultiPayment = 8,
        Topup=9
    }
    public enum SubPayAction
    {
        Add = 1,
        Delete = 2,
        Edit = 3
    }
    public enum PeriodType
    {
        Daily = 1,
        Weekly = 7,
        Monthly = 30
    }
    public enum TransferStatus
    {
        Sent = 1,
        Done = 2,
        Canceled = 3,
        WaitingForBalance = 4,
        Failed = 5
    }
    public enum Transactionkind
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
        GetIbanInfo = 1029,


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
        GetSubAccountReverse=2018,
        CardAuthenticateReverse = 2019,
    }
    public enum TransferKind
    {
        TransferToCard = 1,
        TransferToAccount = 2
    }
    public enum PayForOperation
    {
        GetCyberCard = 1,
        TransferToAccount = 2,
        CardAuthenticate = 3,
        ChargeFinixWallet = 4
    }
    public enum AccountBookKind
    {
        Unknown = 0,
        Account = 1,
        Card = 2
    }
    public enum DisagreementTransKind
    {
        Withdrawal = 1000,
        BillPayment = 1001,
        ChargeCard = 1002,
        Epayment = 1003,
        Transfer = 1005
    }
    public enum DisagreementTerminal
    {
        Internet = 1,
        InBankPos = 8,
        PinPad = 9,
        ATM = 10,
        OutBankPos = 20
    }
    public enum ServiceAccessLevel
    {
        Unknown = 0,
        Epayment = 1,
        Kiosk = 2,
        MobilePayment = 3,
        Telephone = 4,
        Internal = 5,
        PayPal = 6,
        Pos = 8,
        PinPad = 9,
        ATM = 10,
        USSD = 11,
        InternetBank = 12,
        MobileSMS = 14,
        MobileBank = 15,
        KioskType1 = 101,
        KiosKType2 = 102,
        KioskType3 = 103,
        Darik = 104
    }
    public enum CyberCardAction
    {
        Unknown = 0,
        Issue = 1,
        Extend = 2,
        Charge = 3,
        //UnsuccessCharge = 4
    }

    public enum QueryKind
    {
        Common = 0,
        Report = 1,
        Scheduler = 2,
        InsertLog=3
    }

    public enum ActivityType
    {
        // Acount of user logs
        LoginUser = 10,
        RegisterAccount = 11,
        EditAccount = 12,
        ChangeAccountPass = 13,
        ActivationAccount = 14,
        BlockAccount = 15,
        UnblockAccount = 16,
        ForgetPassAccount = 17,

        // Card logs
        AddCard = 30,
        EditCard = 31,
        DeleteCard = 32,
        BlockCard = 33,
        ChangeCardPin1 = 34,
        ChangeCardPin2 = 35,
        CancelIssueGiftCard = 36,
        DeactivatePin2 = 37,
        HotCard = 38,
        PreferredAccount = 39,

        //Merchant Logs
        LoginMerchant = 40,
        ChangeMerchantPass = 41,
        BlockMerchant = 42,
        BlockMerchantParent = 43,

        // MPay Logs
        ActivationMPayUser = 50,

        //Getting Mobile number of card
        GetCardMobileNumber = 60,

        GetPreferableAccount = 70
    }
    public enum PayPalAction
    {
        GetCharge = 1,
        DoPayment = 2,
        MerchantSettlment = 3,
        UserSettlment = 4,
        RefundForCharge = 5,
        RefunfForPayment = 6,
        GetBalance = 7,
        BillPayment = 8
    }
    public enum ReportTable
    {
        Current = 1,
        Archive = 2,
        All = 3
    }
    public enum AlignmentOnCard
    {
        Left = 1,
        Center = 2,
        Right = 3
    }
    public enum FontStyleOnCard
    {
        Bold = 1,
        Plain = 2,
        Italic = 3,
        BoldAndItalic = 4
    }
    public enum GiftCardOrderState
    {
        Success = 1,
        Reversed = 2,
        UnSuccess = 3
    }
    public enum MPayOperatingSystemDevice
    {
        Unknown = 0,
        Android = 1,
        IOS = 2,
        Java = 3,
        WindowsPhone = 4
    }

    public enum TaavonTopUpEnum {


        SignNotValid = 10100,
        SignIsNull = 10200,
        UserNameRepetitive= 11000,
        RoleRepetitive = 11100,
        MobileIsNotValid = 31200,
        MobileIsNull = 31100,
        InvoiceNumberFormatNotValid = 31300,
        AmountISNotValid = 31400,
        CardNumberFormatNotValid = 31500,
        UserNameNullOrNotValid = 31600,
        PasswordNull = 32100,
        ActivationNull = 32200,
        UserNoAccess = 41100,
        OperatoNoAccess = 14200,
        ServiceNoAccess = 41300,
        OperatorServiceNotEnough = 41400,
        ServiceCreditNotEnough = 41500,
        InvoiceReserved = 41600,
        InvoiceReservationError = 41700,
        ValidationError = 31700,
        TGPTimeOut = 300300,
        DuplicateServiceCode = 31800,
        ServiceIdNotFound = 31900,
        OperatorIdNotFound = 32000,
        UserNotFound = 32500,
        UnKnownError = 50000,
        CreditAlredyDeclared = 33000,
        DateFormatNotValid = 33100,
        IdNotFoundOrNull = 33200,
        InvalidOrNullCreditAmount = 33300

    }

    public enum CoreMethodType
    {
        Type1 = 1,
        Type2 = 2,
        Type3 = 3,
        Type4 = 4
    }



}

