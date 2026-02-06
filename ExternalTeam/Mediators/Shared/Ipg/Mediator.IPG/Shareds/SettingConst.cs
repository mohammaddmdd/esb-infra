
namespace Mediator.IPG.Shareds
{
    public class SettingConst
    {
        public const string DbConnectionName = "ESBTrustConnectionName";
        public const string DbTimeOutCommand = "InquiryTrxTimeOutCommand";
        public const string DbMaxRetryCountExecute = "InquiryTrxMaxRetryCountExecute";
        public const string DbKind = "ESBTrustDbKind";
        public const string DbConnectionIsSingleton = "ESBTrustConnectionIsSingleton";
        public const string DbRequestQueueName = "IPG-DbRequestQueueName";

        public const string FirstBin = "FirstBin";
        public const string SecondBin = "SecondBin";
        public const string EdqamBins = "EdqamBins";
        public const string AccountNumRegex = "IPG-AccountNumRegex";

        public const string ESBPrivateKey = "ESBPrivateKey";

        public const string MinPin2Length = "IPG-MinPin2Length"; 
        public const string AllowThirdPartyTransfer = "IPG-AllowThirdPartyTransfer"; 
        public const string MobileMerchantId = "IPG-MobileMerchantId"; 
        public const string MobileTerminalId = "IPG-MobileTerminalId";
        public const string AllowInBankTransfer = "IPG-AllowInBankTransfer"; 
        public const string PayOrderAccessList = "IPG-PayOrderAccessList"; 
        public const string ChangeMobileGPRSInPayOrder = "IPG-ChangeMobileGPRSInPayOrder";
        public const string MyTerminalID = "IPG-MyTerminalID"; 
        public const string MyMerchantID = "IPG-MyMerchantID"; 
        public const string DontSendCardDetailSwTerminals = "IPG-DontSendCardDetailSwTerminals";
        public const string HasBillBankIdToSW = "IPG-HasBillBankIdToSW"; 
        public const string SendDestCommandIDToSW = "IPG-SendDestCommandIDToSW";
        public const string SendingInvoiceUIDToSwitch = "IPG-SendingInvoiceUIDToSwitch"; 
        public const string HasMultiPaymentDataTagToSW = "IPG-HasMultiPaymentDataTagToSW"; 
        public const string HasDocDescription = "IPG-HasDocDescription"; 
        public const string HasPIDN = "IPG-HasPIDN"; 
        public const string MerchantCustomCompany = "IPG-MerchantCustomCompany"; 
        public const string AppNameEnabled = "IPG-AppNameEnabled"; 
        public const string PhoneNumberForMessagesEnabled = "IPG-PhoneNumberForMessagesEnabled"; 
        public const string HasTopupExtraFields = "IPG-HasTopupExtraFields"; 
        public const string HasThirdPartyMultiPaymentTagToSwitch = "IPG-HasThirdPartyMultiPaymentTagToSwitch";
        public const string TDESKey = "IPG-TDESKey"; 
        public const string InvalidCharsInDesc = "IPG-InvalidCharsInDesc"; 
        public const string IgnoreCheckCardValuesByBankName = "IPG-IgnoreCheckCardValuesByBankName"; 
        public const string IpgWriteQueue = "Ex-Ipg-WriteQueue";
        public const string IpgReadQueue = "Ex-Ipg-ReadQueue";
        public const string IpgQueueUsername = "Ex-Ipg-QueueUsername";
        public const string IpgQueuePassword = "Ex-Ipg-QueuePassword";
        public const string IpgQueueConnectionName = "Ex-Ipg-QueueConnectionName";
        public const string PinBlockKey = "Ex-Ipg-CardAuth-PinBlockKey";
        public const string UseAuth = "Ex-Ipg-CardAuth-UseAuth";        
        public const string CheckShetabCards = "IPG-CheckShetabCards";        
        public const string IPGAccessList = "IPG-AccessList";        
        public const string IPGBankName = "IPG-BankName";        
        public const string ChangeMobileGPRSInGetBalance = "IPG-ChangeMobileGPRSInGetBalance";        
        public const string ShetabCardAllowedForTransferToAccount = "IPG-ShetabCardAllowedForTransferToAccount";   
        public const string GetBalanceAccessList = "IPG-GetBalanceAccessList";                
        public const string GetVoucherAccessList = "IPG-GetVoucherAccessList";        
        public const string MaxChargeCount = "IPG-MaxChargeCount";        
        public const string ChangeCompanyToFanapIC = "IPG-ChangeCompanyToFanapIC";        
        public const string ChangeMCI1000Company = "IPG-ChangeMCI1000Company";        
        
        public const string BillIdMaxLength = "Ex-Ipg-BillIdMaxLength";
        public const string PayIdMaxLength = "Ex-Ipg-PayIdMaxLength";
        public const string BillPaymentAccessList = "Ex-Ipg-BillPaymentAccessList";

        public const string TransDateExpireTime = "Ex-Ipg-TransDateExpireTime";
    }
}
