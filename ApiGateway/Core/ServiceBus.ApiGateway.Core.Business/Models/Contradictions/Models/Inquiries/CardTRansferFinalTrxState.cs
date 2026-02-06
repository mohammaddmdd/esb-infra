using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.Inquiries
{
    public class CardTransferFinalTrxState
    {
        public const string ServiceUrl = "api/InquiaryFinalTrxStatus";

        public class Request
        {
            public string TransactionId { get; set; }
        }
        public class SourceCardInfo
        {
            public string SourceCardNumber { get; set; }
            public string CardId { get; set; }
            public string SourcePAN { get; set; }
        }

        /// <summary>
        /// کلاس های صادر کنندگی ها
        /// </summary>
        /// 
        #region IPG  صادر کنندگی ها

        public class InputRequestIpg
        {
            public string DestinationCardNumber { get; set; }

            public string ClientUserAgent { get; set; }

            public string ClientDeviceId { get; set; }

            public string ClientPlatform { get; set; }

            public string ClientMobileNumber { get; set; }

            public int MerchantCode { get; set; }

            public int TerminalCode { get; set; }

            public string SourceCardNumber { get; set; }

            public string Pin2 { get; set; }

            public string Cvv2 { get; set; }

            public string ExpireMonth { get; set; }

            public string ExpireYear { get; set; }

            public int Amount { get; set; }

            public int Terminal { get; set; }

            public string AppName { get; set; }

            public string ClientEmail { get; set; }

            public string ClientIP { get; set; }

            public ulong LoadCard { get; set; }

            public string TransactionId { get; set; }
        }
        public class ResponseIpg
        {
            public bool IsSuccess { get; set; }
            public string Message { get; set; }
            public int RsCode { get; set; }
            public List<ResultData> ResultData { get; set; }
        }
        public class ResultData
        {
            public decimal Amount { get; set; }
            public string MaskedCardNumber { get; set; }
            public string ClientIP { get; set; }
            public long ReferenceNumber { get; set; }
            public string DestCardName { get; set; }
            public int SeqCounter { get; set; }
            public string TransactionId { get; set; }
            public long TermID { get; set; }
            public string UnqReferenceNumber { get; set; }
            public string TransactionDate { get; set; }
            public string TransKind { get; set; }
            public IpgTransactionState State { get; set; }
        }
        public enum IpgTransactionState
        {
            Success,
            Unsuccess,
            Reversed
        }
        public enum ReportPaymentRsCodes
        {
            NoTransactionIdFounded = 1055
        }
        public enum IPGTransactionkind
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
            GetSubAccountReverse = 2018,
            CardAuthenticateReverse = 2019,
        }

        #endregion


        /// <summary>
        /// کلاس  های پذیرندگی
        /// </summary>
        #region Hub  پذیرندگی ها

        public class ResultHub
        {
            public int RsCode { get; set; }
            public bool IsSuccess { get; set; }
            public string Message { get; set; }
            public List<ErrorItemWithValue> ErrorList { get; set; }
            public ResultDataHub ResultData { get; set; }
        }
        public class ResultDataHub
        {
            public string TransactionId { get; set; }
            public string ShaparakTID { get; set; }
            public string RegistrationDate { get; set; }
            public string TransactionDate { get; set; }
            public int? SeqNumber { get; set; }
            public string ReferenceNumber { get; set; }
            public string AdditionalResponseData { get; set; }
            public long? Amount { get; set; }
            public string CardHolderName { get; set; }
            public string ApprovalCode { get; set; }
            public string SecurityFactor { get; set; }
        }
        public class InputRequestHub
        {
            public string TransactionId { get; set; }
            public string CardId { get; set; }
            public string DestinationPAN { get; set; }
            public string SourcePAN { get; set; }
            public long Amount { get; set; }
            public string Pin { get; set; }
            public string Cvv2 { get; set; }
            public string ExpierDate { get; set; }
            public int SecurityControl { get; set; }
            public string SpecialNumber { get; set; }
            public string ApprovalCode { get; set; }
            public string SourceAddress { get; set; }
            public int Localization { get; set; }
            public string AcceptorCode { get; set; }
            public string TerminalNumber { get; set; }
            public int TerminalType { get; set; }
            public bool AutoVerify { get; set; }
            public string DesCardName { get; set; }
            public string ClientMobileNumber { get; set; }
            public string ClientEmail { get; set; }
            public string TransferFromDesc { get; set; }
            public string TransferToDesc { get; set; }
            public string SubAccFrom { get; set; }
            public string AppName { get; set; }
            public int ClientData { get; set; }
        }
        public class ResponseHub
        {
            public string TransactionId { get; set; }
            public string CardId { get; set; }
            public string DestinationPAN { get; set; }
            public long Amount { get; set; }
            public string Pin { get; set; }
            public string Cvv2 { get; set; }
            public string ExpierDate { get; set; }
            public string SpecialNumber { get; set; }
            public string ApprovalCode { get; set; }
            public string SourceAddress { get; set; }
            public LanguageEnum? Localization { get; set; }
            public string AcceptorCode { get; set; }
            public string TerminalNumber { get; set; }
            public ReqTerminalType? TerminalType { get; set; }

            public bool? AutoVerify { get; set; }
            public int SecurityControl { get; set; }
        }
        public enum ReqTerminalType
        {
            Unknown = 0,
            Internet = 1,
            Kiosk = 2,
            Mobile = 3,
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
            Pod = 26
        }
        public enum LanguageEnum
        {
            Fa = 0,
            En = 1
        }
        public enum ShaparakTerminalType
        {
            INTERNET = 1,
            MOBILE = 5,
            MobileSDK = 6,
            ExposedAPI = 7
        }

        #endregion

    }

}
