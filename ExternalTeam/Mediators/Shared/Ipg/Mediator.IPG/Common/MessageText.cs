using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Threading;
using Fanap.IPG.Common.Exceptions;
using Fanap.IPG.Common.IPGApplication;
using System.Globalization;
using ServiceBus.ApiGateway.Core.Business.Mediator;
// ReSharper disable InconsistentNaming

namespace Fanap.IPG.Common
{
    public class MessageText
    {
        static MessageText()
        {
            StaticLogger.Logger.Information($"MessageText called from {Assembly.GetCallingAssembly()}");
            SetTypedMessages();
        }
        public static List<MessageDictionaryHelper> SystemMessages
        {
            get
            {
                if (_systemMessages == null) LoadMessageTextsFromUtilityService(true);
                return _systemMessages;
            }
        }
        private static readonly Mutex Mutex = new Mutex();
        internal static DateTime CurrentVersionDateTime;
        private static List<MessageDictionaryHelper> _systemMessages;
        public static List<MessageDictionaryHelper> MaknaRSCodeMessages { get; set; }
        public static void UpdateMessages()
        {
            StaticLogger.Logger.Information("Try to update messages.");
            try
            {
                LoadMessageTextsFromUtilityService(false);
                SetTypedMessages();
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }
            StaticLogger.Logger.Information("Update messages finished.");
        }


        #region Properties
        #region KioskService

        public static string KIOSK_NOT_VALID_CODE = "KioskNotValid";
        public static string KIOSK_NOT_VALID => GetFaMessageText(KIOSK_NOT_VALID_CODE);

        #endregion

        #region Gateway

        public static string INVOICE_NOT_FIND_CODE = "InvoiceNotFind";
        public static string INVOICE_NOT_FIND => GetFaMessageText(INVOICE_NOT_FIND_CODE);
        public static string MERCHANT_NOT_VALID_CODE = "MerchantNotValid";
        public static string MERCHANT_NOT_VALID => GetFaMessageText(MERCHANT_NOT_VALID_CODE);
        public static string MERCHANT_DOSE_NOT_EXISTS_CODE = "MerchantDoseNotExists";
        public static string MERCHANT_DOSE_NOT_EXISTS => GetFaMessageText(MERCHANT_DOSE_NOT_EXISTS_CODE);
        public static string MERCHANTPARENT_DOSE_NOT_EXISTS_CODE = "MerchantParentDoseNotExists";
        public static string MERCHANTPARENT_DOSE_NOT_EXISTS => GetFaMessageText(MERCHANTPARENT_DOSE_NOT_EXISTS_CODE);
        public static string STAMP_OUT_DATED_CODE = "StampOutDated";
        public static string STAMP_OUT_DATED => GetFaMessageText(STAMP_OUT_DATED_CODE);
        public static string INVALID_INVOICE_AMOUNT_CODE = "InvalidInvoiceAmount";
        public static string INVALID_INVOICE_AMOUNT => GetFaMessageText(INVALID_INVOICE_AMOUNT_CODE);
        public static string PAYMENT_NOT_EXISTS_CODE = "PaymentNotExists";
        public static string PAYMENT_NOT_EXISTS => GetFaMessageText(PAYMENT_NOT_EXISTS_CODE);
        public static string PAYMENT_ALREADY_FINISHED_CODE = "PaymentAlreadyFinished";
        public static string PAYMENT_ALREADY_FINISHED => GetFaMessageText(PAYMENT_ALREADY_FINISHED_CODE);
        public static string PAYMENT_ALREADY_REFUNDED_CODE = "PaymentAlreadyRefunded";
        public static string PAYMENT_ALREADY_REFUNDED => GetFaMessageText(PAYMENT_ALREADY_REFUNDED_CODE);
        public static string ACTION_NOT_RECOGNIZE_CODE = "ActionNotRecognize";
        public static string ACTION_NOT_RECOGNIZE => GetFaMessageText(ACTION_NOT_RECOGNIZE_CODE);
        public static string SWITCH_DOSE_NOT_ANSWER_CODE = "SwitchDoseNotAnswer";
        public static string SWITCH_DOSE_NOT_ANSWER => GetFaMessageText(SWITCH_DOSE_NOT_ANSWER_CODE);
        public static string DUPLICATE_USERNAME_CODE = "DuplicateUserName";
        public static string DUPLICATE_USERNAME => GetFaMessageText(DUPLICATE_USERNAME_CODE);
        public static string DUPLICATE_CARDNUMBER_CODE = "DuplicateCardNumber";
        public static string DUPLICATE_CARDNUMBER => GetFaMessageText(DUPLICATE_CARDNUMBER_CODE);
        public static string BAD_ARGUMENT_SENDED_CODE = "BadArgumentSended";
        public static string BAD_ARGUMENT_SENDED => GetFaMessageText(BAD_ARGUMENT_SENDED_CODE);
        public static string USERNAME_OR_PASSWORD_IS_WRONG_CODE = "UsernameOrPasswordIsWrong";
        public static string USERNAME_OR_PASSWORD_IS_WRONG => GetFaMessageText(USERNAME_OR_PASSWORD_IS_WRONG_CODE);
        public static string NO_SEARCH_RESULT_CODE = "NoSearchResult";
        public static string NO_SEARCH_RESULT => GetFaMessageText(NO_SEARCH_RESULT_CODE);
        public static string WRONG_PASSWORD_CODE = "WrongPassword";
        public static string WRONG_PASSWORD => GetFaMessageText(WRONG_PASSWORD_CODE);
        public static string BLOCKED_USERNAME_CODE = "BlockedUsername";
        public static string BLOCKED_USERNAME => GetFaMessageText(BLOCKED_USERNAME_CODE);
        public static string CUSTOMER_DOES_NOT_EXIST_CODE = "CustomerDoesNotExist";
        public static string CUSTOMER_DOES_NOT_EXIST => GetFaMessageText(CUSTOMER_DOES_NOT_EXIST_CODE);
        public static string NOT_ALLOWED_CHARG_CARD_COUNT_CODE = "NotAllowedChargCardCount";
        public static string NOT_ALLOWED_CHARG_CARD_COUNT => GetFaMessageText(NOT_ALLOWED_CHARG_CARD_COUNT_CODE);
        public static string NOT_ALLOWED_OPERATION_CODE = "NotAllowedOperation";
        public static string NOT_ALLOWED_OPERATION => GetFaMessageText(NOT_ALLOWED_OPERATION_CODE);
        public static string INVALID_AUTHENTICATEKEY_CODE = "InvalidAuthenticatekey";
        public static string INVALID_AUTHENTICATEKEY => GetFaMessageText(INVALID_AUTHENTICATEKEY_CODE);
        public static string SUBPAYMENTS_UPDATE_NOT_ALLOWED_CODE = "SubPaymentsUpdateNotAllowed";
        public static string SUBPAYMENTS_UPDATE_NOT_ALLOWED => GetFaMessageText(SUBPAYMENTS_UPDATE_NOT_ALLOWED_CODE);
        public static string INCORRECT_SUBPAYMENTLIST_FORMAT_CODE = "IncorrectSubPaymentListFormat";
        public static string INCORRECT_SUBPAYMENTLIST_FORMAT => GetFaMessageText(INCORRECT_SUBPAYMENTLIST_FORMAT_CODE);
        public static string INVALID_CYBERCARD_AMOUNT_CODE = "InvalidCyberCardAmount";
        public static string INVALID_CYBERCARD_AMOUNT => GetFaMessageText(INVALID_CYBERCARD_AMOUNT_CODE);
        public static string UNKNOWN_ERROR_CODE = "UnknownError";
        public static string UNKNOWN_ERROR => GetFaMessageText(UNKNOWN_ERROR_CODE);
        public static string SUBPAYMENT_NOT_EXIST_CODE = "SubPaymentNotExist";
        public static string SUBPAYMENT_NOT_EXIST => GetFaMessageText(SUBPAYMENT_NOT_EXIST_CODE);
        public static string USERNAME_ALREADY_ACTIVATED_CODE = "UserNameAlreadyActivated";
        public static string USERNAME_ALREADY_ACTIVATED => GetFaMessageText(USERNAME_ALREADY_ACTIVATED_CODE);
        public static string USERNAME_NOT_ACTIVE_CODE = "UserNameNotActive";
        public static string USERNAME_NOT_ACTIVE => GetFaMessageText(USERNAME_NOT_ACTIVE_CODE);
        public static string REFUND_NOT_ALLOWED_CODE = "RefundNotAllowed";
        public static string REFUND_NOT_ALLOWED => GetFaMessageText(REFUND_NOT_ALLOWED_CODE);
        public static string DUPLICATE_INVOICE_CODE = "DuplicateInvoice";
        public static string DUPLICATE_INVOICE => GetFaMessageText(DUPLICATE_INVOICE_CODE);
        public static string END_OF_OPERATION_CODE = "EndOfOperation";
        public static string END_OF_OPERATION => GetFaMessageText(END_OF_OPERATION_CODE);
        public static string INVALID_USSDCODE_CODE = "InvalidUssdCode";
        public static string INVALID_USSDCODE => GetFaMessageText(INVALID_USSDCODE_CODE);
        public static string PREVIOUS_ERROR_STOPED_OPERATION_CODE = "PreviousErrorStopedOperation";
        public static string PREVIOUS_ERROR_STOPED_OPERATION => GetFaMessageText(PREVIOUS_ERROR_STOPED_OPERATION_CODE);
        public static string MIN_PIN2_LENGTH_NOT_MEET_CODE = "MinPin2LengthNotMeet";
        //public static string MIN_PIN2_LENGTH_NOT_MEET => GetFaMessageText(MIN_PIN2_LENGTH_NOT_MEET_CODE);
        public static string MOBILENUMBER_NOT_FOUND_CODE = "MobileNumberNotFound";
        public static string MOBILENUMBER_NOT_FOUND => GetFaMessageText(MOBILENUMBER_NOT_FOUND_CODE);
        public static string DUPLICATE_USER_CODE = "DuplicateUser";
        public static string DUPLICATE_USER => GetFaMessageText(DUPLICATE_USER_CODE);
        public static string SERVICE_NOT_ALLOWED_ON_CARD_CODE = "ServiceNotAllowedOnCard";
        public static string SERVICE_NOT_ALLOWED_ON_CARD => GetFaMessageText(SERVICE_NOT_ALLOWED_ON_CARD_CODE);
        public static string BAD_SESSION_KEY_CODE = "BadSessionKey";
        public static string BAD_SESSION_KEY => GetFaMessageText(BAD_SESSION_KEY_CODE);
        public static string WRONG_INPUT_PARAMETERS_CODE = "WrongInputParameters";
        public static string WRONG_INPUT_PARAMETERS => GetFaMessageText(WRONG_INPUT_PARAMETERS_CODE);
        public static string USERNAME_HAS_BEEN_BLOCKED_CODE = "UserNameHasBeenBlocked";
        public static string USERNAME_HAS_BEEN_BLOCKED => GetFaMessageText(USERNAME_HAS_BEEN_BLOCKED_CODE);
        public static string WRONG_USERNAME_CODE = "WrongUserName";
        public static string WRONG_USERNAME => GetFaMessageText(WRONG_USERNAME_CODE);
        public static string GET_REPORT_NOT_ALLOWED_CODE = "GetReportNotAllowed";
        public static string GET_REPORT_NOT_ALLOWED => GetFaMessageText(GET_REPORT_NOT_ALLOWED_CODE);
        public static string KIOSK_DOSE_NOT_EXISTS_CODE = "KioskDoseNotExists";
        public static string KIOSK_DOSE_NOT_EXISTS => GetFaMessageText(KIOSK_DOSE_NOT_EXISTS_CODE);
        public static string CYBERCARD_NOT_FOUND_CODE = "CybercardNotFound";
        public static string CYBERCARD_NOT_FOUND => GetFaMessageText(CYBERCARD_NOT_FOUND_CODE);
        public static string CCARD_WITH_SRCIDENTIFIER_NOT_FOUND_CODE = "CcardWithSrcIdentifierNotFound";
        public static string CCARD_WITH_SRCIDENTIFIER_NOT_FOUND => GetFaMessageText(CCARD_WITH_SRCIDENTIFIER_NOT_FOUND_CODE);
        public static string KIOSK_ALREADY_EXIST_CODE = "KioskAlreadyExist";
        public static string KIOSK_ALREADY_EXIST => GetFaMessageText(KIOSK_ALREADY_EXIST_CODE);
        public static string TERMINAL_INCOMPLETE_INFO_CODE = "TerminalIncompleteInfo";
        public static string TERMINAL_INCOMPLETE_INFO => GetFaMessageText(TERMINAL_INCOMPLETE_INFO_CODE);
        public static string TERMINAL_RESTRICT_TIME_CODE = "TerminalRestrictTime";
        public static string TERMINAL_RESTRICT_TIME => GetFaMessageText(TERMINAL_RESTRICT_TIME_CODE);
        public static string MERCHANT_IS_OUTOFDATE_CODE = "MerchantIsOutOfDate";
        public static string MERCHANT_IS_OUTOFDATE => GetFaMessageText(MERCHANT_IS_OUTOFDATE_CODE);
        public static string INVALID_BILLIDENTIFICATION_CODE = "InvalidBillIdentification";
        public static string INVALID_BILLIDENTIFICATION => GetFaMessageText(INVALID_BILLIDENTIFICATION_CODE);
        public static string INVALID_INVOICE_TO_VERIFY_CODE = "InvalidInvoiceToVerify";
        public static string INVALID_INVOICE_TO_VERIFY => GetFaMessageText(INVALID_INVOICE_TO_VERIFY_CODE);
        public static string INVALID_BILL_COMPANY_CODE = "InvalidBillCompany";
        public static string INVALID_BILL_COMPANY => GetFaMessageText(INVALID_BILL_COMPANY_CODE);
        public static string INVALID_TRANSACTION_CODE = "ErrorTransactionInvalid";
        public static string INVALID_TRANSACTION => GetFaMessageText(INVALID_TRANSACTION_CODE);
        public static string INVALID_MOBILENUMBER_FORMAT_CODE = "InvalidMobileNumberFormat";
        public static string INVALID_MOBILENUMBER_FORMAT => GetFaMessageText(INVALID_MOBILENUMBER_FORMAT_CODE);
        public static string IPGDASHBOARD_USER_ACCESS_CHANGES_SAVED_SUCCESSFULY_CODE = "IpgDashboardUserAccessChangesSavedSuccessfuly";
        public static string IPGDASHBOARD_USER_ACCESS_CHANGES_SAVED_SUCCESSFULY => GetFaMessageText(IPGDASHBOARD_USER_ACCESS_CHANGES_SAVED_SUCCESSFULY_CODE);
        public static string ERROR_IN_SENDING_VERICIFATION_SMS_CODE = "ErrorInSendingVericifationSms";
        public static string ERROR_IN_SENDING_VERICIFATION_SMS => GetFaMessageText(ERROR_IN_SENDING_VERICIFATION_SMS_CODE);
        public static string MERCHANT_URL_IS_INVALID_CODE = "MerchantUrlIsInvalid";
        public static string MERCHANT_URL_IS_INVALID => GetFaMessageText(MERCHANT_URL_IS_INVALID_CODE);
        public static string INVALID_INPUT_AMOUNT_CODE = "InvalidInputAmount";
        public static string INVALID_INPUT_AMOUNT => GetFaMessageText(INVALID_INPUT_AMOUNT_CODE);
        public static string TRANSACTION_ID_NOT_FOUND_CODE = "TransactionIdNotFound";
        public static string TRANSACTION_ID_NOT_FOUND => GetFaMessageText(TRANSACTION_ID_NOT_FOUND_CODE);
        public static string DUPLICATE_TRANSACTION_ID_CODE = "DuplicateTransactionId";
        public static string DUPLICATE_TRANSACTION_ID => GetFaMessageText(DUPLICATE_TRANSACTION_ID_CODE);
        public static string WRONG_INPUT_ACCOUNT_IN_SUBPAYMENT_CODE = "WrongInputAccountInSubPayment";
        public static string WRONG_INPUT_ACCOUNT_IN_SUBPAYMENT => GetFaMessageText(WRONG_INPUT_ACCOUNT_IN_SUBPAYMENT_CODE);
        public static string NO_SUCCESS_TRANS_TO_REFUND_CODE = "NoSuccessTransToRefund";
        public static string NO_SUCCESS_TRANS_TO_REFUND => GetFaMessageText(NO_SUCCESS_TRANS_TO_REFUND_CODE);
        public static string JUST_ONE_CARD_ADD_CANNOT_DELETE_CODE = "JustOneCardAddCannotDelete";
        public static string JUST_ONE_CARD_ADD_CANNOT_DELETE => GetFaMessageText(JUST_ONE_CARD_ADD_CANNOT_DELETE_CODE);
        public static string TRY_AGAIN_CODE = "TryAgain";
        public static string TRY_AGAIN => GetFaMessageText(TRY_AGAIN_CODE);
        public static string NOT_ENOUGH_MONEY_IN_CARD_CODE = "InsufficiantAmount";
        public static string NOT_ENOUGH_MONEY_IN_CARD => GetFaMessageText(NOT_ENOUGH_MONEY_IN_CARD_CODE);
        public static string CARD_NUMBER_LIST_IS_EMPTY_CODE = "CardNumberListIsEmpty";
        public static string CARD_NUMBER_LIST_IS_EMPTY => GetFaMessageText(CARD_NUMBER_LIST_IS_EMPTY_CODE);

        public static string CONFIRMED_INVOICE_IS_NOT_ALLOWED_CODE = "ConfirmedInvoiceIsNotAllowed";
        public static string CONFIRMED_INVOICE_IS_NOT_ALLOWED => GetFaMessageText(CONFIRMED_INVOICE_IS_NOT_ALLOWED_CODE);

        public static string TOPUP_UNKNOWN_RESULT => GetFaMessageText(TOPUP_UNKNOWN_RESULT_CODE);
        public static string TOPUP_UNKNOWN_RESULT_CODE = "TopupUnknownResult";
        #endregion

        #region InterfaceMessages

        //public static string INVALID_JSONDATA_FORMAT_CODE = "INVALID_JSONDATA_FORMAT";
        public static string INVALID_CARD_REQUESTED_CODE = "InvalidCardRequested";
        public static string INVALID_CARD_REQUESTED => GetFaMessageText(INVALID_CARD_REQUESTED_CODE);

        public static string INVALID_PAYMENTIDENTIFICATION_CODE = "InvalidPaymentIdentification";
        public static string INVALID_PAYMENTIDENTIFICATION => GetFaMessageText(INVALID_PAYMENTIDENTIFICATION_CODE);

        public static string DUPLICATE_ITEM_CODE = "DuplicateItem";
        public static string DUPLICATE_ITEM => GetFaMessageText(DUPLICATE_ITEM_CODE);

        public static string OUT_OF_DATE_CODE = "OutOfDate";
        public static string OUT_OF_DATE => GetFaMessageText(OUT_OF_DATE_CODE);

        public static string INVALID_DATA_CODE = "InvalidData";
        public static string INVALID_DATA => GetFaMessageText(INVALID_DATA_CODE);

        public static string DUPLICATE_REQUEST_CODE = "DuplicateRequest";
        public static string DUPLICATE_REQUEST => GetFaMessageText(DUPLICATE_REQUEST_CODE);

        public static string FORBIDDEN_VISIT_CODE = "ForbiddenVisit";
        public static string FORBIDDEN_VISIT => GetFaMessageText(FORBIDDEN_VISIT_CODE);

        public static string FILE_WRONG_SIZE_CODE = "FileWrongSize";
        public static string FILE_WRONG_SIZE => GetFaMessageText(FILE_WRONG_SIZE_CODE);
        public static string FILE_WRONG_Type_CODE = "FileWrongType";
        public static string FILE_WRONG_Type => GetFaMessageText(FILE_WRONG_Type_CODE);
        public static string CYBER_CARD_VERIFICATION_MISMATCH_CODE = "CyberCardVerificationMismatch";
        public static string CYBER_CARD_VERIFICATION_MISMATCH => GetFaMessageText(CYBER_CARD_VERIFICATION_MISMATCH_CODE);
        //public static string VERIFICATION_MESSAGE_SENT_SUCCESSFULY_CODE = "VerificationMessageSentSuccessfuly";
        //public static string VERIFICATION_MESSAGE_SENT_SUCCESSFULY => GetFaMessageText(VERIFICATION_MESSAGE_SENT_SUCCESSFULY_CODE);
        public static string INVALID_MERCHANT_DATA_FORMAT_CODE = "InvalidMerchantDataFormat";
        public static string INVALID_MERCHANT_DATA_FORMAT => GetFaMessageText(INVALID_MERCHANT_DATA_FORMAT_CODE);
        public static string INSUFFICIENT_INVOICE_AMOUNT_CODE = "InsufficientInvoiceAmount";
        public static string INSUFFICIENT_INVOICE_AMOUNT => GetFaMessageText(INSUFFICIENT_INVOICE_AMOUNT_CODE);
        public static string DOPAYMENT_TIMEOUT_CODE = "DoPaymentTimeout";
        public static string DOPAYMENT_TIMEOUT => GetFaMessageText(DOPAYMENT_TIMEOUT_CODE);
        public static string UNSUCCESS_PAYMENT_CODE = "UnsuccessPayment";
        public static string UNSUCCESS_PAYMENT => GetFaMessageText(UNSUCCESS_PAYMENT_CODE);
        public static string FORBIDDEN_CHARACTERS_CODE = "ForbiddenCharacters";
        public static string FORBIDDEN_CHARACTERS => GetFaMessageText(FORBIDDEN_CHARACTERS_CODE);

        public static string NO_RESPONSE_FROM_PAYVAND_CODE = "NoResponseFromPayvand";
        public static string NO_RESPONSE_FROM_PAYVAND => GetFaMessageText(NO_RESPONSE_FROM_PAYVAND_CODE);

        public static string WRONG_PAYVAND_RESULT_CODE = "WrongPayvandResult";
        public static string WRONG_PAYVAND_RESULT => GetFaMessageText(WRONG_PAYVAND_RESULT_CODE);

        #endregion

        #region Common

        public static string INVALID_DEPOSITNUMBER_CODE = "InvalidDepositNumber";
        public static string INVALID_DEPOSITNUMBER => GetFaMessageText(INVALID_DEPOSITNUMBER_CODE);
        public static string INVALID_CARD_INFORMATION_CODE = "NotApproval";
        public static string INVALID_CARD_INFORMATION => GetFaMessageText(INVALID_CARD_INFORMATION_CODE);
        public static string INVALID_IBAN_INFORMATION_CODE = "InvalidIBanNumber"; 
        public static string INVALID_IBAN_INFORMATION => GetFaMessageText(INVALID_IBAN_INFORMATION_CODE);

        public static string ERROR_IN_EXPORT_TO_EXCEL_CODE = "ErrorInExportToExcel";
        public static string ERROR_IN_EXPORT_TO_EXCEL => GetFaMessageText(ERROR_IN_EXPORT_TO_EXCEL_CODE);
        public static string EXCEL_2003_LIMITATION_OF_NUMBER_OF_ROWS_CODE = "Excel2003LimitationOfNumberOfRows";
        public static string EXCEL_2003_LIMITATION_OF_NUMBER_OF_ROWS => GetFaMessageText(EXCEL_2003_LIMITATION_OF_NUMBER_OF_ROWS_CODE);

        #endregion

        #region Dashboard

        public static string ERROR_IN_LOGGING_IN_CODE = "ErrorInLoggingIn";
        public static string ERROR_IN_LOGGING_IN => GetFaMessageText(ERROR_IN_LOGGING_IN_CODE);
        public static string CAPTCHA_IS_WRONG_CODE = "CaptchaIsWrong";
        public static string CAPTCHA_IS_WRONG => GetFaMessageText(CAPTCHA_IS_WRONG_CODE);
        public static string ERROR_IN_GETTING_DASHBOARD_SUBSYSTEM_ACCESSES_CODE = "ErrorInGettingDashboardSubsystemAccesses";
        public static string ERROR_IN_GETTING_DASHBOARD_SUBSYSTEM_ACCESSES => GetFaMessageText(ERROR_IN_GETTING_DASHBOARD_SUBSYSTEM_ACCESSES_CODE);

        public static string INVALID_DATETIME_CODE = "InvalidDatetime";
        public static string INVALID_DATETIME => GetFaMessageText(INVALID_DATETIME_CODE);


        #endregion

        #region OCP

        public static string OCP_NULL_CUSTOMER_CODE = "OcpNullCustomer";
        public static string OCP_NULL_CUSTOMER => GetFaMessageText(OCP_NULL_CUSTOMER_CODE);

        public static string OCP_DUPLICATE_CUSTOMERID_CODE = "OcpDuplicateCustomerId";
        public static string OCP_DUPLICATE_CUSTOMERID => GetFaMessageText(OCP_DUPLICATE_CUSTOMERID_CODE);

        public static string OCP_NULL_SSO_RESPONSE_CODE = "OcpNullSsoResponse";
        public static string OCP_NULL_SSO_RESPONSE => GetFaMessageText(OCP_NULL_SSO_RESPONSE_CODE);

        public static string OCP_INSTALLMENT_CONTRACT_DATE_VIOLATION_CODE = "OcpInstallmentContractDateViolation";
        public static string OCP_INSTALLMENT_CONTRACT_DATE_VIOLATION => GetFaMessageText(OCP_INSTALLMENT_CONTRACT_DATE_VIOLATION_CODE);

        public static string OCP_NULL_INSTALLMENT_AND_SETTLEMENT_DATA_CODE = "OcpNullInstallmentAndSettlementData";
        public static string OCP_NULL_INSTALLMENT_AND_SETTLEMENT_DATA => GetFaMessageText(OCP_INSTALLMENT_CONTRACT_DATE_VIOLATION_CODE);

        public static string OCP_NOT_REGISTERED_USER_IN_PLAN_CODE = "OcpNotRegisteredUserInPlan";
        public static string OCP_NOT_REGISTERED_USER_IN_PLAN => GetFaMessageText(OCP_NOT_REGISTERED_USER_IN_PLAN_CODE);

        public static string OCP_NOT_ENOUGH_CREDIT_CODE = "OcpNotEnoughCredit";
        public static string OCP_NOT_ENOUGH_CREDIT => GetFaMessageText(OCP_NOT_ENOUGH_CREDIT_CODE);

        public static string OCP_CUSTOMER_HAS_NO_CREDIT_CODE = "OcpCustomerHasNoCredit";
        public static string OCP_CUSTOMER_HAS_NO_CREDIT => GetFaMessageText(OCP_CUSTOMER_HAS_NO_CREDIT_CODE);

        public static string OCP_INVALID_INSTALLMENT_FORMAT_CODE = "OcpInvalidInstallmentFormat";
        public static string OCP_INVALID_INSTALLMENT_FORMAT => GetFaMessageText(OCP_INVALID_INSTALLMENT_FORMAT_CODE);

        public static string OCP_INVALID_SETTLEMENT_FORMAT_CODE = "OcpInvalidSettlementFormat";
        public static string OCP_INVALID_SETTLEMENT_FORMAT => GetFaMessageText(OCP_INVALID_SETTLEMENT_FORMAT_CODE);

        public static string OCP_SSO_SESSION_EXPIRED_CODE = "OcpSsoSessionExpired";
        public static string OCP_SSO_SESSION_EXPIRED => GetFaMessageText(OCP_SSO_SESSION_EXPIRED_CODE);


        public static string OCP_NEGATIVE_CREDIT_CODE = "OcpNegativeCredit";
        public static string OCP_NEGATIVE_CREDIT => GetFaMessageText(OCP_NEGATIVE_CREDIT_CODE);

        public static string OPERATION_HAS_BEEN_DONE_SUCCESSFULLY_CODE = "SuccessResult";
        public static string OPERATION_HAS_BEEN_DONE_SUCCESSFULLY => GetFaMessageText(OPERATION_HAS_BEEN_DONE_SUCCESSFULLY_CODE);


        public static string OCP_SSO_MORE_THAN_ONE_NOT_RETURNED_RESPONSE_IS_NOT_SUPPORTED_CODE = "OcpSsoMoreThanOneNotReturnedResponseIsNotSupported";
        public static string OCP_SSO_MORE_THAN_ONE_NOT_RETURNED_RESPONSE_IS_NOT_SUPPORTED => GetFaMessageText(OCP_SSO_MORE_THAN_ONE_NOT_RETURNED_RESPONSE_IS_NOT_SUPPORTED_CODE);


        public static string OCP_UPDATE_INSTALLMENT_INVALID_TOTAL_AMOUNT_FOR_COMMISSION_CODE = "OcpUpdateInstallmentInvalidTotalAmountForCommissionError";
        public static string OCP_UPDATE_INSTALLMENT_INVALID_TOTAL_AMOUNT_FOR_COMMISSION_ERROR => GetFaMessageText(OCP_UPDATE_INSTALLMENT_INVALID_TOTAL_AMOUNT_FOR_COMMISSION_CODE);


        public static string OCP_UPDATE_PRESETTLEMENT_CHANGE_NOT_ALLOWED_CODE = "OcpUpdatePresettlementChangeNotAllowedError";
        public static string OCP_UPDATE_PRESETTLEMENT_CHANGE_NOT_ALLOWED_ERROR => GetFaMessageText(OCP_UPDATE_PRESETTLEMENT_CHANGE_NOT_ALLOWED_CODE);


        public static string OCP_UPDATE_PRESETTLEMENT_INVALID_PAIDS_ORDER_CODE = "OcpUpdatePresettlementInvalidPaidsOrderError";
        public static string OCP_UPDATE_PRESETTLEMENT_INVALID_PAIDS_ORDER_ERROR => GetFaMessageText(OCP_UPDATE_PRESETTLEMENT_INVALID_PAIDS_ORDER_CODE);

        public static string OCP_UPDATE_PRESETTLEMENT_INVALID_TOTAL_AMOUNT_FOR_COMMISSION_CODE = "OcpUpdatePresettlementInvalidTotalAmountForCommissionError";
        public static string OCP_UPDATE_PRESETTLEMENT_INVALID_TOTAL_AMOUNT_FOR_COMMISSION_ERROR => GetFaMessageText(OCP_UPDATE_PRESETTLEMENT_INVALID_TOTAL_AMOUNT_FOR_COMMISSION_CODE);


        public static string OCP_UPDATE_PRESETTLEMENT_INSTALLMENT_COUNT_MISMATCH_CODE = "OcpUpdatePresettlementInstallmentCountMismatchError";
        public static string OCP_UPDATE_PRESETTLEMENT_INSTALLMENT_COUNT_MISMATCH_ERROR => GetFaMessageText(OCP_UPDATE_PRESETTLEMENT_INSTALLMENT_COUNT_MISMATCH_CODE);


        public static string OCP_UPDATE_PRESETTLEMENT_INVALID_AMOUNT_ORDER_CODE = "OcpUpdatePresettlementInvalidAmountOrderError";
        public static string OCP_UPDATE_PRESETTLEMENT_INVALID_AMOUNT_ORDER_ERROR => GetFaMessageText(OCP_UPDATE_PRESETTLEMENT_INVALID_AMOUNT_ORDER_CODE);


        #endregion

        //Remove them from db
        //public static string Header_BILLID_CODE = "BILLID";
        //public static string Header_DATE_CODE = "DATE";
        //public static string Header_MESSAGE_CODE = "MESSAGE";
        //public static string Header_PAYID_CODE = "PAYID";
        //public static string Header_PAYMENT_RESULT_CODE = "PAYMENT_RESULT";
        //public static string Header_REFRENCE_NUMBER_CODE = "REFRENCE_NUMBER";
        //public static string Header_ROWNUMBER_CODE = "ROWNUMBER";
        //public static string Header_TRACKCODE_CODE = "TRACK_CODE";
        //public static string SELECT_A_CARD_CODE = "SELECT_A_CARD";
        //public static string PREFIX_SUM_CODE = "PREFIX_SUM";
        //public static string SUFFIX_ROYAL_CODE = "SUFFIX_ROYAL";
        //public static string Info_Succeeded_CODE = "INFO_Succeeded";
        //public static string Info_Failed_CODE = "INFO_FAILED";
        //public static string Info_NO_MBS_RESULT_CODE = "NO_MBS_RESULT";
        //public static string IRANINAN_ORDER_DOCUMENT_CODE = "IRANINAN_ORDER_DOCUMENT";
        //public static string IRANINAN_ORDER_DOCUMENT => GetFaMessageText(IRANINAN_ORDER_DOCUMENT_CODE);
        //public static string NO_RESPONSE_CODE = "NO_RESPONSE";
        //public static string NO_RESPONSE => GetFaMessageText(NO_RESPONSE_CODE);
        //public static string NO_SERVER_CONNECTION_CODE = "NO_SERVER_CONNECTION";
        //public static string NO_SERVER_CONNECTION => GetFaMessageText(NO_SERVER_CONNECTION_CODE);
        //public static string ORDER_DOCUMENT_CODE = "ORDER_DOCUMENT";
        //public static string ORDER_DOCUMENT => GetFaMessageText(ORDER_DOCUMENT_CODE);
        //public static string PROVIDER_IS_NOT_AVAILABLE_CODE = "PROVIDER_IS_NOT_AVAILABLE";
        //public static string PROVIDER_IS_NOT_AVAILABLE => GetFaMessageText(PROVIDER_IS_NOT_AVAILABLE_CODE);
        //public static string TRANSACTION_DATE_CODE = "TRANSACTION_DATE";
        //public static string TRANSACTION_DATE => GetFaMessageText(TRANSACTION_DATE_CODE);
        #endregion

        private static string GetFaMessageText(string title)
        {
            var result = "";
            try
            {
                var message = Messages.GetIPGMessageByTitle(title);
                if (message == null) throw new LocalException("Message does not exists in dictionary", "متن پیغام یافت نشد", "title", title);

                result = message.Message;
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, "GetFaMessageText");
            }
            catch (Exception ex)
            {
                ex.Data.Add("title", title);
                StaticLogger.Logger.Error(ex, "GetFaMessageText");
            }

            return result;
        }


        public static string GetMessageText(string title, UiLanguages language)
        {
            var result = "";
            try
            {
                language.Set();
                var msg = Messages.GetIPGMessageByTitle(title);
                if (msg == null) throw new LocalException("Message does not exists in dictionary", "متن پیغام یافت نشد", "title", title);

                result = msg.Message;
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, "GetMessageText");
            }
            catch (Exception ex)
            {
                ex.Data.Add("title", title);
                ex.Data.Add("Language", language);
                StaticLogger.Logger.Error(ex, "IPG.Interface.GetMessageText Method");
            }
            return result;
        }
        public static string GetMaknaMessageText(string code)
        {
            StaticLogger.Logger.Information($"Try to GetMaknaMessageText.code : MaknaRSCode{code} and GetMessageText.");
            var result = "";
            try
            {
                var msg = SystemMessages.SingleOrDefault(e => e.Code == "MaknaRSCode" + code);
                if (msg == null) throw new LocalException("Message does not exists in dictionary", "متن پیغام یافت نشد", "code", code);
                result = msg.FaMessage;
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, "GetMaknaMessageText");
            }
            catch (Exception ex)
            {
                ex.Data.Add("code", code);
                StaticLogger.Logger.Error(ex, "IPG.Interface.GetMaknaMessageText Method");
            }
            return result;

        }
        private static void SetTypedMessages()
        {
            StaticLogger.Logger.Information("Start Getting Typed Messages");
            try
            {
                MaknaRSCodeMessages = SystemMessages.Where(e => e.Type == (int)MessageDictionaryType.MaknaRSCode).ToList();
                StaticLogger.Logger.Information("Finish Getting Typed Messages");
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "Fanap.IPG.Common SetTypedMessages", false);

            }
        }
        private static void LoadMessageTextsFromUtilityService(bool isInitializing)
        {
            StaticLogger.Logger.Information("Try to LoadMessageTextsFromUtilityService");
            var result = new List<MessageDictionaryHelper>();

            try
            {
                Mutex.WaitOne();

                if (_systemMessages != null && isInitializing)
                    StaticLogger.Logger.Information("Static List<MessageDictionaryHelper> has been already loaded.");
                else
                {
                    StaticLogger.Logger.Information("Calling UtilityService.GetDictionaryMessageData to retreive data from UtilityService");


                    var request = new System.Net.Http.HttpRequestMessage
                    {
                        RequestUri = new Uri(System.Configuration.ConfigurationManager.AppSettings["UtilityServiceAddress"] +  "GetDictionaryMessageData"),
                        Method = System.Net.Http.HttpMethod.Post
                    };

                    var client = new System.Net.Http.HttpClient();
                    client.DefaultRequestHeaders.Accept.Add( new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    var response = client.SendAsync(request).Result;

                    if (!response.IsSuccessStatusCode)
                        throw new Exception($"Bad response from utility service. [response.StatusCode]: {response.StatusCode}, requestUri: {request.RequestUri.AbsoluteUri}.");

                   // var serviceResult = response.Content.ToActionResult<List<Models.Common.UtilityServiceModels.GetDictionaryMessageResponse>>();

                    //foreach (var item in serviceResult.ResultData)
                    //    result.Add(new MessageDictionaryHelper
                    //    {
                    //        Code = item.Code,
                    //        EnMessage = item.EnMessage,
                    //        FaMessage = item.FaMessage,
                    //        Type = !item.Type.HasValue ? (byte?)null : Convert.ToByte(item.Type),
                    //        Description = item.Description
                    //    });

                    //_systemMessages = result;
                    //CurrentVersionDateTime = serviceResult.ExtraData[0].JsonDeserialize<DateTime>();
                }
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex,ex.Message);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }
            finally
            {
                Mutex.ReleaseMutex();
            }

            StaticLogger.Logger.Information("End of LoadMessageTextsFromUtilityService");
        }
    }

    public class MessageDictionaryHelper
    {
        public string Code { get; set; }
        public string EnMessage { get; set; }
        public string FaMessage { get; set; }
        public byte? Type { get; set; }
        public string Description { get; set; }
    }

    //public class BilingualMessages
    //{
    //    public string EnMessage { get; set; }
    //    public string FaMessage { get; set; }


    //    public BilingualMessages()
    //    {

    //    }

    //    public BilingualMessages(string en, string fa)
    //    {
    //        this.EnMessage = en;
    //        this.FaMessage = fa;
    //    }
    //}
}
