using System;

namespace Fanap.IPG.Common.IPGApplication
{
    public class ConfigSetting
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class DefaultSetting : IDefaultSetting
    {
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string SettingsStorage { get; set; }
        public string InvalidCharsInDesc { get; set; }
        public string BankType { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public string DepositNumRegex { get; set; }
        public string AccountNumRegex { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }
        public string Pin2Pattern { get; set; }
        public string Cvv2Pattern { get; set; }
        public string UtilityServiceAddress { get; set; }
        [IsEncrypted]
        public string IPGDBConnectionString { get; set; }
        public int DBTimeout { get; set; }
        public int ReportDBTimeout { get; set; }
        public int SchedulerDBTimeout { get; set; }
        public int InsertLogDBTimeout { get; set; }
        public bool CheckIPSigntureInChannelSignture { get; set; }
        public bool CheckTimeStampInClientAuthenticate { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public bool SkipAuthorizationInLocal { get; set; }
        public string IpForwardHeaderName { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
    }
   
    public class InterfaceSetting : IInterfaceSetting
    {
        public string DefaultLanguage { get; set; }
        public string EnBankName { get; set; }
        public string BankName { get; set; }
        public bool GetBalanceAuthenticate { get; set; }
        public bool CheckShetabCards { get; set; }
        public string BankWebsite { get; set; }
        public string WebSite { get; set; }
        public string MainPageAddress { get; set; }
        public string CssType { get; set; }
        public bool ShowTripleAccountNumber { get; set; }
        public bool ShowMerchantCaptchaImage { get; set; }
        public int MonthLimitation { get; set; }
        public long MaxFileSize { get; set; }
        public int MaxBillCount { get; set; }
        public string ShowShaparakLogoInReceipt { get; set; }
        public bool ShowLatestTransactions { get; set; }
        public int MaxTransferCount { get; set; }
        public bool ShowCaptchaImage { get; set; }
        public int BillIdMaxLength { get; set; }
        public int PayIdMaxLength { get; set; }
        public bool MobileBillPayment { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public string EdqamBins { get; set; }
        public bool CheckShetabChargeCCards { get; set; }
        public string CCValidCards { get; set; }
        public bool CheckForTransfer { get; set; }
        public int MtnMaxCount { get; set; }
        public bool SaveFullCardInfo { get; set; }
        public int PayvandVerificationCodeTimeOut { get; set; }
        public bool RequeredActivation { get; set; }
        public string AbsolutePath { get; set; }
        public bool HasInsuredPersonName { get; set; }
        public int InvoiceExpireTime { get; set; }
        public int CCMaxAmount { get; set; }
        public int CCMinAmount { get; set; }
        public bool CheckShetabExtendCCards { get; set; }
        public int ZainCompCode { get; set; }
        public bool ForgotPasswordSendSMS { get; set; }
        public int SmsExpireTime { get; set; }
        public int EmailExpireTime { get; set; }
        public bool HasCardListDom { get; set; }
        public int InvoiceMinAmount { get; set; }
        public int MerchantLogoCacheExpireTime { get; set; }
        public bool IsResponsiveGateway { get; set; }
        public bool CheckShetabIssueCCards { get; set; }
        public bool SendVerificationCodeForIssueCC { get; set; }
        public int CyberVerificationCodeTimeOut { get; set; }
        public bool CheckForStatement { get; set; }
        public bool GetStatementAuthenticate { get; set; }
        public string IRPeriodTime { get; set; }
        public bool IsBilingual { get; set; }
        public string HasBilingualTag { get; set; }
        public string WithoutRefreshPages { get; set; }
        public bool CheckIranIPCount { get; set; }
        public bool BlockForeign { get; set; }
        public bool BlkForeignByCnt { get; set; }
        public bool BlockVPN { get; set; }
        public int MaxIPRequestCount { get; set; }
        public bool SendSmsForAttack { get; set; }
        public int ClientCacheExpireTime { get; set; }
        public string SecurityMobiles { get; set; }
        public string SecuritySMSText { get; set; }
        public bool HaveLogin { get; set; }
        public bool HasMarqueeTag { get; set; }
        public bool HaveVerticalMenu { get; set; }
        public bool HaveHorizentalMenu { get; set; }
        public bool ChangeEpayHeader { get; set; }
        public int ShowCaptchaTryIndex { get; set; }
        public bool SendLoginSms { get; set; }
        public string MCI1000Visibility { get; set; }
        public string ExtraMciChargeCards { get; set; }
        public int MciMaxCount { get; set; }
        public string md5sumPath { get; set; }
        public string JsFolder { get; set; }
        public string BankType { get; set; }
        public bool ShowHelpIcon { get; set; }
        public string PaymentGatewayUrl { get; set; }
        public string ShowSupportInfo { get; set; }
        public string supportInfoText { get; set; }
        public string EnsupportInfoText { get; set; }
        public string supportPhoneNumber { get; set; }
        public string EnSupportPhoneNumber { get; set; }
        public string ShowEmailInEpayment { get; set; }
        public string MPaymentJarLink { get; set; }
        public string MPaymentJadLink { get; set; }
        public string MPayAPk { get; set; }
        public int MaxRialAmountToTransferOnPayOrder { get; set; }
        public string IBankAddress { get; set; }
        public string DisplayDiscription { get; set; }
        public string MailAddress { get; set; }
        public string ShowEpaymentHelps { get; set; }
        public string ForgetPasswordAddress { get; set; }
        public int RightelMaxCount { get; set; }
        public bool HaveBacthBillByBillPayment { get; set; }
        public bool HasNotContractedShaparakBatchBillPayment { get; set; }
        public string InvalidCharsInDesc { get; set; }
        public bool CheckInvalidCharacterForInputs { get; set; }
        public string ValidListofAmountforExternal { get; set; }
        public string ValidListofAmountforMCI { get; set; }
        public string ValidListofAmountforRightel { get; set; }
        public string ValidListofAmountforTaliya { get; set; }
        public string ValidListofAmountforIrancell { get; set; }
        public string PaymentGatewayCertificationPath { get; set; }
        public string CheckResultTimeOutSMSText { get; set; }
        public int CheckResultRetryCount { get; set; }
        public string CheckResultTimeOutMobiles { get; set; }
        public int CheckResultTimeOutCountToSMS { get; set; }
        public string VerifyPaymentUrl { get; set; }
        public string CheckPaymentResultUrl { get; set; }
        public string DoRefundUrl { get; set; }
        public int ExternalChargeCardReverseRetryCount { get; set; }
        public bool ShaparakTwoStepsVerification { get; set; }
        public string DontCheckNameList { get; set; }
        public bool ChangeEpayTerminal { get; set; }
        public string MailServerUsername { get; set; }
        public string MailServerPassword { get; set; }
        public bool MailServerUseRegisteredAccount { get; set; }
        public int MailPortNumber { get; set; }
        public string MailServerAddress { get; set; }
        public string MailFromAddress { get; set; }
        public string MailFromAddressEn { get; set; }
        public bool FullCompanyName { get; set; }
        public bool StopConcurrentLogin { get; set; }
        public string AvailableInsuranceComCode { get; set; }
        public int NumberOfMonthsInLatestReports { get; set; }
        public int TaliyaMaxCount { get; set; }
        public bool ShetabCardAllowedForTransferToAccount { get; set; }
        public bool DisplayCardBalance { get; set; }
        public int MenuBarMaxOpenedItem { get; set; }
        public bool ShowUnsuccessfulLogin { get; set; }
        public bool ShowLoginLogs { get; set; }
        public int RegisterPayAmount { get; set; }
        public string DisplaySettleDateFilter { get; set; }
        public int GetInvoiceDayLimitation { get; set; }
        public string PosReportDisplay { get; set; }
        public int SmallLogoMaxSize { get; set; }
        public int LargeLogoMaxSize { get; set; }
        public string MerchantPanelLoginPage { get; set; }
        public string TimerStamp { get; set; }
        public int Mtn10000 { get; set; }
        public int Mtn20000 { get; set; }
        public int Mtn50000 { get; set; }
        public int Mtn100000 { get; set; }
        public int Mtn200000 { get; set; }
        public int Mtn500000 { get; set; }
        public int Mtn1000000 { get; set; }
        public int Mci10000 { get; set; }
        public int Mci20000 { get; set; }
        public int Mci50000 { get; set; }
        public int Mci100000 { get; set; }
        public int Mci200000 { get; set; }
        public int Mci500000 { get; set; }
        public int Mci1000000 { get; set; }
        public int R20000 { get; set; }
        public int R50000 { get; set; }
        public int R100000 { get; set; }
        public int T20000 { get; set; }
        public int T50000 { get; set; }
        public int T100000 { get; set; }
        public int T200000 { get; set; }
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string SettingsStorage { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public string DepositNumRegex { get; set; }
        public string AccountNumRegex { get; set; }
        public string UIKeyContainer { get; set; }
        [IsEncrypted]
        public string AesKey { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }
        public string Pin2Pattern { get; set; }
        public string Cvv2Pattern { get; set; }
        public string UtilityServiceAddress { get; set; }
        public int CaptchaWidth { get; set; }
        public int CaptchaHeight { get; set; }
        public bool SkipCaptcha { get; set; }
        public int DayLimitationOnShaparakIdReport { get; set; }
        public int DayLimitationOnGroupReport { get; set; }
        public string PaymentServicesUrl { get; set; }
        public string ReportPaymentUrl { get; set; }
        public string InternetServicesUrl { get; set; }
        public string UserManagerServicesUrl { get; set; }
        public string MerchantManagerServisesUrl { get; set; }
        public string SwitchServicesUrl { get; set; }
        public int PaymentTimeout { get; set; }
        public int ReportPaymentTimeout { get; set; }
        public int InternetServicesTimeout { get; set; }
        public int UserManagerTimeout { get; set; }
        public int MerchantManagerTimeout { get; set; }
        public int SwitchServicesTimeout { get; set; }
        public bool DocDescVisibility { get; set; }
        public bool SaveWithOutClick { get; set; }
        public bool SwitchToUseLatesCard { get; set; }
        public bool CreateServerThemeFiles { get; set; }
        public string ThemeFiles { get; set; }
        public bool SkipCheckCardNumberOnUi { get; set; }
        public string CdnIpList { get; set; }
        public string SignalRServerPath { get; set; }
        public bool QrCodeEnabled { get; set; }
        public int ExpirePaymentCashMinutes { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public Boolean HasShetabCardOnLogin { get; set; }
        public Boolean HasDoHotCardOnBlockCard { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public bool HasAuthorizeCardOnShetab7 { get; set; }
        public string BankWebsiteEn { get; set; }
        public bool HasCheckBillCompany { get; set; }
        public bool HasMerchantSetCardNumber { get; set; }
        public int DefaultXssBehavior { get; set; }
        public bool HasTopupProductList { get; set; }
        [IsEncrypted]
        public string IpgInterfaceContainerName { get; set; }
        public int MBSCoreServicesTimeout { get; set; }
        public string MBSCoreServicesUrl { get; set; }
        public Boolean HasJsonOnTransactionList { get; set; }
        public string OtpMinutesExp { get; set; }
        public string InsuredServiceUrl { get; set; }
        public int InsuredServiceTimeOut { get; set; }
        public string OtpIIN { get; set; }
        public string OtpBusinessCategoryCode { get; set; }
        public string OtpBusinessSubCategoryCode { get; set; }
        public bool HarimHasSign { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
        public string CardAcceptorEmail { get; set; }
        public string EsbUrl { get; set; }
        public string ApiKeyESB { get; set; }
        [IsEncrypted]
        public string ESBContainerName { get; set; }
        public string EsbMainUrl { get; set; }
        public string EsbInquiryPath { get; set; }
        public string ValidHostUrls { get; set; }
        public string ForbiddenCharsUrl { get; set; }
        public bool HasColorFullCaptcha { get; set; }
        public bool CheckXss { get; set; }
        public int HarimVersion { get; set; } = 1;
        public string OtpRequesterId { get; set; }
        public string AcceptorTerminalId { get; set; }
        public bool ShowChargeCardMenu { get; set; } = true;
        public bool ShowTopUpChargeMenu { get; set; } = true;
        public string HasShetabOtpPages { get; set; }
    }
  
    public class ThirdPartySetting : IThirdPartySetting
    {
        public string AyandehUserName { get; set; }
        public string AyandehPassword { get; set; }
        public string AyandehCardInfoUrl { get; set; }
        public string AyandehTransferCardToCardUrl { get; set; }
        public string AyandehClientId { get; set; }
        public string KeshavarziHostId { get; set; }
        public string KeshavarziHostApiKey { get; set; }
        public string KeshavarziCardInfoUrl { get; set; }
        public string KeshavarziTransferToCardUrl { get; set; }
        [IsEncrypted]
        public string ThirdPartyKeyContainerName { get; set; }
        public string KeshavarziCertificateLocation { get; set; }
        public string MellatTransferCardToCardUrl { get; set; }
        public string MellatCardInfoUrl { get; set; }
        public string MellatApiKey { get; set; }
        public string MellatKeyContainerName { get; set; }
        public string MelliTransferCardToCardUrl { get; set; }
        public string MelliGetTokenUrl { get; set; }
        public string MelliClientKey { get; set; }
        public string MelliClientSecret { get; set; }
        public string MelliGrantType { get; set; }
        public string MelliCardInfoUrl { get; set; }
        public string MelliBranchCode { get; set; }
        public string MelliUserName { get; set; }
        public string MelliScope { get; set; }
        public int ThirdPartyServiceTimeout { get; set; }
        public string ParsianUserName { get; set; }
        public string ParsianPassword { get; set; }
        public string SamanChannelCode { get; set; }
        public string ThirdPartyTransferTerminals { get; set; }
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string SettingsStorage { get; set; }
        public string InvalidCharsInDesc { get; set; }
        public string BankType { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public string DepositNumRegex { get; set; }
        public string AccountNumRegex { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }
        public string Pin2Pattern { get; set; }
        public string Cvv2Pattern { get; set; }
        public string UtilityServiceAddress { get; set; }
        [IsEncrypted]
        public string IPGDBConnectionString { get; set; }
        public int DBTimeout { get; set; }
        public int ReportDBTimeout { get; set; }
        public int SchedulerDBTimeout { get; set; }
        public int InsertLogDBTimeout { get; set; }
        public bool CheckIPSigntureInChannelSignture { get; set; }
        public bool CheckTimeStampInClientAuthenticate { get; set; }
        public string IranzaminBankId { get; set; }
        public string PostBankBankId { get; set; }
        public string SinaUserName { get; set; }
        public string SinaPassword { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        [IsEncrypted]
        public string KeyContainerName1024 { get; set; }
        public string TejaratPassword { get; set; }
        public string EghtesadNovinBankId { get; set; }
        public string ToseeBankId { get; set; }
        public string TosanCardInfoUrl { get; set; }
        public string TosanTransferUrl { get; set; }
        public string TosanAppKey { get; set; }
        public string TosanTokenId { get; set; }
        public string TosanDeviceId { get; set; }
        public string PasargadUserName { get; set; }
        public string PasargadServiceUrl { get; set; }
        public string ToseeTaavonServiceUrl { get; set; }
        public string ToseeTaavonUserName { get; set; }
        public string DeyBankId { get; set; }
        public string NoorApplicationCode { get; set; }
        public string NoorUserName { get; set; }
        public string NoorPassword { get; set; }
        public string NoorGetTokenUrl { get; set; }
        public string NoorCardInfoUrl { get; set; }
        public string Noor3DesKey { get; set; }
        public string NoorTransferUrl { get; set; }
        public string AnsarBankId { get; set; }
        public int MaxTransferAmount { get; set; }
        public string SepahUserName { get; set; }
        public string SepahPassword { get; set; }
        public string KhavarmianehKey { get; set; }
        public string KhavarmianehCustomer { get; set; }
        public string KhavarmianehServerAddress { get; set; }
        public int SepahGateIndex { get; set; }
        public int SepahshetabVersion { get; set; }
        public bool SkipAuthorizationInLocal { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public string SepahCardAcceptorName { get; set; }
        public string SepahPostalCode { get; set; }
        public string SepahContactInformation { get; set; }
        public int MelliActiveService { get; set; }
        public string MelliPardakhtUserName { get; set; }
        public string MelliPardakhtPassword { get; set; }
        public string MelliPardakhtEncriptionKey { get; set; }
        public string MelliPardakhtCardInfoUrl { get; set; }
        public string MelliPardakhtTransfer { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        public string GardeshgariServiceUrl { get; set; }
        public string GardeshgariUserName { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
        public string IpForwardHeaderName { get; set; }
    }
    
    public class IPGDashboardSetting : IIPGDashboardSetting
    {
        public string BankName { get; set; }
        public string WebSite { get; set; }
        public string CssType { get; set; }
        public int ErrorLogReportDateRange { get; set; }
        public bool ReportsCaptchaVisible { get; set; }
        public bool ReportsHaveEmail { get; set; }
        public bool ShowCaptchaImage { get; set; }
        public string IPV4ValidFormat { get; set; }
        public string ValidMobileNumberFormat { get; set; }
        public string MailServerAddress { get; set; }
        public string MailFromAddress { get; set; }
        public int MailPortNumber { get; set; }
        public string OcpIpgDashboardUrl { get; set; }
        public bool UseHardCodedCoreSso { get; set; }
        public string CoreSsoUrl { get; set; }
        public string DefaultLanguage { get; set; }
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string SettingsStorage { get; set; }
        public string InvalidCharsInDesc { get; set; }
        public string BankType { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public string DepositNumRegex { get; set; }
        public string AccountNumRegex { get; set; }
        public string TDESKey { get; set; } // not exits in web.config
        public string Pin2Pattern { get; set; }
        public string Cvv2Pattern { get; set; }
        public string IPGDBConnectionString { get; set; } // not exits in web.config
        public int DBTimeout { get; set; }
        public int ReportDBTimeout { get; set; }
        public int SchedulerDBTimeout { get; set; }
        public int InsertLogDBTimeout { get; set; }
        public bool CheckIPSigntureInChannelSignture { get; set; }
        public bool CheckTimeStampInClientAuthenticate { get; set; }
        public bool IsResponsiveGateway { get; set; }
        public int CaptchaWidth { get; set; }
        public int CaptchaHeight { get; set; }
        public bool SkipCaptcha { get; set; }
        public string AdjustTimeToCompareToCoreServer { get; set; }
        public string MBPassword { get; set; }
        public string HardCodedCoreSsoData { get; set; }
        public string TempCreditorsBankAccount { get; set; }
        public decimal AssuranceCreditRatio { get; set; }
        public string UtilityServiceAddress { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public bool SkipAuthorizationInLocal { get; set; }
        public string IpForwardHeaderName { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
        public bool HasColorFullCaptcha { get; set; }
    }
    
    public class GatewaySetting : IGatewaySetting
    {
        public bool DoMultiPayment { get; set; }
        public bool DoRedisHeartbeat { get; set; }
        public int MinPin2Length { get; set; }
        public string DontCheckNameList { get; set; }
        public int UdBillKind { get; set; }
        public int MyTerminalID { get; set; }
        public int EpaymentTopupTerminalID { get; set; }
        public long MyMerchantID { get; set; }
        public long EpaymentTopupMerchantID { get; set; }
        public bool CheckIPSigntureInChannelSignture { get; set; }
        public bool SetSeqNumberTranDateByCaller { get; set; }
        public bool SecurePassword { get; set; }
        public string SecurePasswordSteps { get; set; }
        public string ExtraWords { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public string EdqamBins { get; set; }
        public bool ShetabCardAllowedForTransferToAccount { get; set; }
        public string AvailableInsuranceComCode { get; set; }
        public string ArchiveTransactionServiceUrl { get; set; }
        public string ArchivePOSTerminalTransaction { get; set; }
        public string ArchiveSwitchInternalServicesUrl { get; set; }
        public bool DoReversePayment { get; set; }
        public bool DoCCSettlment { get; set; }
        public bool DoGiftCardSettlment { get; set; }
        public bool DoReverseTransaction { get; set; }
        public bool DoConfirmation { get; set; }
        public bool DoUpdatePayaStatus { get; set; }
        public bool LaunchAutomaticTestSwitch { get; set; }
        public string TestSwitchPath { get; set; }
        public string USSDCodeCharacters { get; set; }
        public int USSDCodeLenght { get; set; }
        public string LoginSMSMessage { get; set; }
        public int ForgottenCodeLenght { get; set; }
        public string FarsiBankName { get; set; }
        public string ForgottenCodeCharacters { get; set; }
        public string VerificationCodeMessage { get; set; }
        public bool ckeckUsernameForMPayUser { get; set; }
        public string CodeCharacter { get; set; }
        public int MPaymentCodeLenght { get; set; }
        public int WebBlockCount { get; set; }
        public int DeviceBlockCount { get; set; }
        [IsEncrypted]
        public string SwitchContainerName { get; set; }
        public int ExternalChargeCardGetAndLockRetryCount { get; set; }
        public int ExternalChargeCardConfirmRetryCount { get; set; }
        public int ExternalChargeCardReleaseRetryCount { get; set; }
        public string SMSSenderAddress { get; set; }
        public int SMSSenderPort { get; set; }
        public DateTime TransArchiveDate { get; set; }
        public int NumOfLatestTrans { get; set; }
        public int NumOfLatestBatchTrans { get; set; }
        public bool CheckShaparakPursuit { get; set; }
        public DateTime ShaparakPursuitStartDate { get; set; }
        public int BankAndShaparakOverlappedMonths { get; set; }
        public int NumberOfTerminalTransactionsByDate { get; set; }
        public int TerminalTransactionsByDateMaxDuration { get; set; }
        public string PayvandPortalAddress { get; set; }
        [IsEncrypted]
        public string PayvandPortalPassword { get; set; }
        public string PayvandInitializationVector { get; set; }
        public string PayvandPortalKey { get; set; }
        public bool UsePayPalTermID { get; set; }
        public string PaymentServiceValidTerminals { get; set; }
        public bool CheckMerchantWebSiteUrl { get; set; }
        public int GiftCardMaxCount { get; set; }
        public decimal GiftCardMaxAmount { get; set; }
        public decimal GiftCardComission { get; set; }
        public string GiftCardBillCompanyDepositNumber { get; set; }
        public string ValidMobileNumberFormat { get; set; }
        public int SamsungMerchID { get; set; }
        public int SamsungTermID { get; set; }
        [IsEncrypted]
        public string SamsungContainerName { get; set; }
        public int EpaymentMerchID { get; set; }
        public int EpaymentTermID { get; set; }
        [IsEncrypted]
        public string EpaymentContainerName { get; set; }
        [IsEncrypted]
        public string EpaymentTopupContainerName { get; set; }
        public bool ChangeMobileGPRSInGetBalance { get; set; }
        public bool AcceptMultiTransferTypeInMultiPayment { get; set; }
        public int MaxTopupChargeAmount { get; set; }
        public int MinTopupChargeAmount { get; set; }
        public string CutOffTime { get; set; }
        public int AfterCutOffRestrictMins { get; set; }
        //public int MaxCountRetryCofirmCardCharge { get; set; }
        public int ExternalChargeCardMerchID { get; set; }
        public int ExternalChargeCardTermID { get; set; }
        [IsEncrypted]
        public string ExternalChargeCardContainerName { get; set; }
        public int FinixCyberCardComission { get; set; }
        public long BankCardGroupID { get; set; }
        public long FinixCardGroupID { get; set; }
        public bool HasBatchBill { get; set; }
        public int BillIdMaxLength { get; set; }
        public int PayIdMaxLength { get; set; }
        public string DotinCommissionDepositNameShetabCard { get; set; }
        public string CyberDechargeDepositNumber { get; set; }
        public bool ChangeMobileGPRSInPayOrder { get; set; }
        public string GiftCardUdBillCompany { get; set; }
        public string CyberCardUDBillCompany { get; set; }
        public string CyberCardUDBillKind { get; set; }
        public int MerchandCode { get; set; }
        public int TerminalCode { get; set; }
        public int CyberCardThirdPartyCompany { get; set; }
        public bool AllowThirdPartyTransfer { get; set; }
        public bool EnableGetCardFormPayvand { get; set; }
        public bool SendDestCommandIDToSW { get; set; }
        public bool CheckShetabGiftCard { get; set; }
        public string GiftCardIssueValidCards { get; set; }
        public string CCRealAmountAccount { get; set; }
        public string CCComissionAccount { get; set; }
        public decimal CardAuthenticatePayAmount { get; set; }
        public bool CheckShetabCards { get; set; }
        public string GetBalanceAccessList { get; set; }
        [IsEncrypted]
        public string CyberKeyContainerName { get; set; }
        public int TransferMerchantCode { get; set; }
        public int TransferTerminalCode { get; set; }
        [IsEncrypted]
        public string TransferKeyContainerName { get; set; }
        public int CardAuthenticateMerchantID { get; set; }
        public int CardAuthenticateTerminalID { get; set; }
        [IsEncrypted]
        public string CardAuthenticateContainerName { get; set; }
        public string DotinCommissionShebaShetabCard { get; set; }
        public string TransferToAccountAccessList { get; set; }
        public string BillPaymentAccessList { get; set; }
        public string GBCardNumber { get; set; }
        public string GBPin2 { get; set; }
        public string GBCvv2 { get; set; }
        public string GBExpireMonth { get; set; }
        public string GBExpireYear { get; set; }
        public int TelInvoiceExpireTime { get; set; }
        public int TimeOutCountToSMS { get; set; }
        public string TimeOutMobiles { get; set; }
        public string TimeOutSMSText { get; set; }
        public int ReverseTimerInterval { get; set; }
        public string GetVoucherAccessList { get; set; }
        public int MaxChargeCount { get; set; }
        public bool ChangeCompanyToFanapIC { get; set; }
        public bool ChangeMCI1000Company { get; set; }
        public decimal CCMaxComission { get; set; }
        public decimal CCMinComission { get; set; }
        public decimal CCComissionPercent { get; set; }
        public decimal ChCCMaxComission { get; set; }
        public decimal ChCCMinComission { get; set; }
        public decimal ChCCComissionPercent { get; set; }
        public decimal CyberCardMaxAmount { get; set; }
        public decimal CyberCardMinAmount { get; set; }
        public decimal FinixCyberCardMinAmount { get; set; }
        public string cardNumber { get; set; }
        public int CyberCardLifeTime { get; set; }
        public string DotinCommissionDepositNumber { get; set; }
        public string AccountPattern { get; set; }
        public bool AllowInBankTransfer { get; set; }
        public string PayOrderAccessList { get; set; }
        public int MobileCardExpMonth { get; set; }
        public int MobileCardExpYear { get; set; }
        public double UserSessionTimeout { get; set; }
        public int NumberOfSubPays { get; set; }
        public int PayaNumberOfDaysToBeConsideredInUpdateJob { get; set; }
        public int MaxTransFromSwitch { get; set; }
        public double GetTransInterval { get; set; }
        public string DontCheckLimitMerchantParents { get; set; }
        [IsEncrypted]
        public string IPGDBConnectionString { get; set; }
        public int MaxPaymentTrans { get; set; }
        public string AppendingByteArrayToCard { get; set; }
        public int MaxBillPrsByDateCount { get; set; }
        public string ServiceUserName { get; set; }
        [IsEncrypted]
        public string ServicePassword { get; set; }
        public string EPaymentUserName { get; set; }
        [IsEncrypted]
        public string MBSKeyContainerName { get; set; }
        public int GetDepositListInfoMaxCount { get; set; }
        public int ReverseTransferMoneyTryCount { get; set; }
        public string DotinCommissionDepositName { get; set; }
        [IsEncrypted]
        public string AesKey { get; set; }
        [IsEncrypted]
        public string MessageTripleDesKey { get; set; }
        public bool HasBillBankIdToSW { get; set; }
        public bool SendingInvoiceUIDToSwitch { get; set; }
        public bool HasMultiPaymentDataTagToSW { get; set; }
        public bool HasDocDescription { get; set; }
        public bool HasThirdPartyMultiPaymentTagToSwitch { get; set; }
        public int CCSettlmentTimerInterval { get; set; }
        public string CCSettlmentST { get; set; }
        public string PaymaUdBillAccount { get; set; }
        public int TransfersTimerInterval { get; set; }
        public int RedisHeartbeatTimerInterval { get; set; }
        public string DesShebaFirstNameMultiPay { get; set; }
        public string DesShebaLastNameMultiPay { get; set; }
        public int PayaTimerInterval { get; set; }
        public int ReverseTransTimerInterval { get; set; }
        public int ConfirmationTimerInterval { get; set; }
        public int DelayTimeBeforeStartingEachReverseThread { get; set; }
        public int NumberOfReverseThreads { get; set; }
        public string ReverseTranExceptionOccuredSMSText { get; set; }
        public string ConfirmationExceptionOccuredSMSText { get; set; }
        public int NumberOfReversedToUseMultiThreads { get; set; }
        public int MaxTransReverseCountOnJob { get; set; }
        public int MaxConfirmationCountOnJob { get; set; }
        public string PaymaThirdPartyAccount { get; set; }
        public string MultiPaymentST { get; set; }
        public string RedisHeartbeatST { get; set; }
        public int WaitingForAnswer { get; set; }
        public int WaitingForReverse { get; set; }
        public int MaxReverseSendCount { get; set; }
        public string NotReversibleTrx { get; set; }
        public int SocketBackLog { get; set; }
        public int NoResFromSwDurToNotSendNewMsg { get; set; }
        public int DontSentMsgToSwDuration { get; set; }
        public string DontSendMessageToSwitchSMSText { get; set; }
        public bool DontSendTopupReverse { get; set; }
        public string UpdatePayaStatusST { get; set; }
        public string ReversePaymentST { get; set; }
        public string ReverseTransacionST { get; set; }
        public string ConfirmationST { get; set; }
        public int NumberOfTransfers { get; set; }
        public int NumberOfBills { get; set; }
        public int NumberOfCards { get; set; }
        public int NumberOfPayOrders { get; set; }
        public int NumberOfCyberCards { get; set; }
        public int NumberOfPayment { get; set; }
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string SettingsStorage { get; set; }
        public string InvalidCharsInDesc { get; set; }
        public string BankType { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public string DepositNumRegex { get; set; }
        public string AccountNumRegex { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }
        public string Pin2Pattern { get; set; }
        public string Cvv2Pattern { get; set; }
        public int DBTimeout { get; set; }
        public int ReportDBTimeout { get; set; }
        public int SchedulerDBTimeout { get; set; }
        public int InsertLogDBTimeout { get; set; }
        public bool CheckTimeStampInClientAuthenticate { get; set; }
        public int FinixMerchant { get; set; }
        public int FinixTerminal { get; set; }
        public long FinixOrganization { get; set; }
        [IsEncrypted]
        public string FinixKeyContainerName { get; set; }
        public string BankName { get; set; }
        public int SwitchTimeout { get; set; }
        public bool HasVoucherBankIdToSW { get; set; }
        public int IPGMerchantReportMonthLimitation { get; set; }
        public string UtilityServiceAddress { get; set; }
        public int DayLimitationOnShaparakIdReport { get; set; }
        public int PursuitMonthLimitationRange { get; set; }
        public int ThirdPartyReportMonthLimitation { get; set; }
        public int ThirdPartyReportCountLimitation { get; set; }
        public bool AllowShetabCardInstallmentPayment { get; set; }
        public bool EnableGiftCardShetabComission { get; set; }
        public bool EnableGiftCardComission { get; set; }
        public int GiftCardSettlmentTimerInterval { get; set; }
        public string GiftCardComissionAccount { get; set; }
        public string ExtraServicesReverseJobST { get; set; }
        public string GiftCardSettlementST { get; set; }
        public int ExtraServicesReverseJobInterval { get; set; }
        public bool DoExtraServicesReverse { get; set; }
        public int MaxRevCntOnExtraServicesReverseJob { get; set; }
        public string ShaparakRepServicesUrl { get; set; }
        public string POSTermResetCodeUrl { get; set; }
        public string ModernBankingServiceUrl { get; set; }
        public string SWInternalSrvUrl { get; set; }
        public string ThirdPartyTransferServicesUrl { get; set; }
        public string BillServicesUrl { get; set; }
        public string XRMServicesUrl { get; set; }
        public string PosTransactionReportUrl { get; set; }
        public string ShaparakServiceUrl { get; set; }
        public string TransactionServiceUrl { get; set; }
        public string SwitchExternalServicesUrl { get; set; }
        public string ShaparakPayvandServiceUrl { get; set; }
        public string InsuranceSevicesUrl { get; set; }
        public string SwitchInternalServicesUrl { get; set; }
        public int BillPaymentServiceTimeout { get; set; }
        public int InsuranceServiceTimeout { get; set; }
        public int ShaparakPayvandServiceTimeout { get; set; }
        public int ShaparakRepServicesTimeout { get; set; }
        public int ShaparakServicesTimeout { get; set; }
        public int ThirdPartyTransferServicesTimeout { get; set; }
        public int ModernBankingServiceTimeout { get; set; }
        public int POSTermResetCodeTimeout { get; set; }
        public int SwitchInternalServicesTimeout { get; set; }
        public int SwitchExternalServicesTimeout { get; set; }
        public int PosTransactionReportTimeout { get; set; }
        public int XRMServicesTimeout { get; set; }
        public int SWInternalSrvTimeout { get; set; }
        public int TransactionServiceTimeOut { get; set; }
        public int GetMpayTrxDays { get; set; }
        public bool UseRedis { get; set; }
        public int RedisLockWhileMaxTries { get; set; }
        public int RedisLockWhileWaitMillisecs { get; set; }
        public int RedisLockTimeoutSeconds { get; set; }
        public string RedisClientName { get; set; }
        public string RedisClientPort { get; set; }
        public string RedisEndPoints { get; set; }
        public string RedisPassword { get; set; }
        public string RedisUsedKeys { get; set; }
        public int TransReportByOrgDayLimitation { get; set; }
        public bool QrCodeEnabled { get; set; }
        public string SignalRServerPath { get; set; }
        public bool HasPIDN { get; set; }
        public bool AppNameEnabled { get; set; }
        public int MerchantCustomCompany { get; set; }
        public int RedisReferenceNumberBatchModeSize { get; set; }
        public int RedisSeqCounterBatchModeSize { get; set; }
        public int RedisInvoiceUidTicksPrefix { get; set; }
        public bool RedisInvoiceUidTicksPrefixCheckDuplicates { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public bool SkipAuthorizationInLocal { get; set; }
        public string IpForwardHeaderName { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        public bool AllowTextOnGiftCard { get; set; }
        public bool HasTopupExtraFields { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool HasAuthorizeCardOnShetab7 { get; set; }

        public bool PayvandHardCoded { get; set; }
        public bool HasTwoStepTopup { get; set; }
        public int ClearRedisTransactionTimeout { get; set; }
        public int InsertTransactionTryCount { get; set; }
        public int InsertTransactionInterval { get; set; }
        public bool UseRedisForTransaction { get; set; }
        public string CachedTransactionST { get; set; }
        public int CachedTransactionTimerInterval { get; set; }
        public bool DoCachedTransactionJob { get; set; }
        public double DelayTimeBeforeHandleRedisTransactions { get; set; }
        public int CoreBankingServiceTimeout { get; set; }
        public string CoreBankingServiceUrl { get; set; }
        public string MBSClientUsername { get; set; }
        public string MBSBSChannelKeyContainerName { get; set; }
        public string CorePassword { get; set; }
        public string CoreUserName { get; set; }
        public string CoreBranchCode { get; set; }
        public bool ShowCoreException { get; set; }
        public string CoreServiceAddress { get; set; }
        public double RrnCacheTimeOut { get; set; }
        public string EsbTransferReportUrl { get; set; }
        public string EsbChargeReportUrl { get; set; }
        public string EsbApiKey { get; set; }
        public string EsbBillReportUrl { get; set; }
        public string DontSendCardDetailSwTerminals { get; set; }
        public int EsbTimeout { get; set; }
        [IsEncrypted]
        public string EsbContainerName { get; set; }
        public bool PhoneNumberForMessagesEnabled { get; set; }
        public int MobileMerchantId { get; set; }
        public int MobileTerminalId { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
    }

    public class InsuredServiceSetting : IInsuredServiceSetting
    {
        public string AccountNumRegex { get; set; }
        public string BankType { get; set; }
        public bool CheckIPSigntureInChannelSignture { get; set; }
        public bool CheckTimeStampInClientAuthenticate { get; set; }
        public string Cvv2Pattern { get; set; }
        public string UtilityServiceAddress { get; set; }
        public int DBTimeout { get; set; }
        public string DepositNumRegex { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public int InsertLogDBTimeout { get; set; }
        public string InsurancePassWord { get; set; }
        public string InsuranceUserName { get; set; }
        public int InsuredNameTimeOutException { get; set; }
        public string InvalidCharsInDesc { get; set; }
        [IsEncrypted]
        public string IPGDBConnectionString { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string Pin2Pattern { get; set; }
        public int ReportDBTimeout { get; set; }
        public int SchedulerDBTimeout { get; set; }
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public string SettingsStorage { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }
        public int PayvandPortalTimeOut { get; set; }
        public string PayvandPortalAddress { get; set; }
        public string PayvandPortalPassword { get; set; }
        public string PayvandInitializationVector { get; set; }
        public string PayvandPortalKey { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public string TaavonTopUpUrl { get; set; }
        public bool SkipAuthorizationInLocal { get; set; }
        public string IpForwardHeaderName { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }


        public string HarimAuthUsername { get; set; }
        //[IsEncrypted]
        public string HarimAuthPassword { get; set; }
        public string HarimUrl { get; set; }

        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }

    }

    public class AdministrationServiceSetting : IAdministrationServiceSetting
    {
        public string AccountNumRegex { get; set; }
        public string BankType { get; set; }
        public bool CheckIPSigntureInChannelSignture { get; set; }
        public bool CheckTimeStampInClientAuthenticate { get; set; }
        public string AppendingByteArrayToCard { get; set; }
        public bool CheckUserClientIP { get; set; }
        public string Cvv2Pattern { get; set; }
        public string UtilityServiceAddress { get; set; }
        public int DBTimeout { get; set; }
        public string DepositNumRegex { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public int InsertLogDBTimeout { get; set; }
        public string InvalidCharsInDesc { get; set; }
        [IsEncrypted]
        public string IPGDBConnectionString { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string Pin2Pattern { get; set; }
        public int ReportDBTimeout { get; set; }
        public int SchedulerDBTimeout { get; set; }
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public string SettingsStorage { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }
        public DateTime TransArchiveDate { get; set; }
        public int MaxLoginTry { get; set; }
        public string MaxReportRowCount { get; set; }
        public string MainAccessList { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public bool SkipAuthorizationInLocal { get; set; }
        public string IpForwardHeaderName { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
    }

    public class InterfaceOCPSetting : IInterfaceOCPSetting
    {
        public string OcpInterfaceUrl { get; set; }
        public string MerchantSimulatorUrl { get; set; }
        public string OcpPageName { get; set; }
        public string SSoRedirectAfrerMbsSuccess { get; set; }
        public string PodRedirectAfterSSoCallbackMvc { get; set; }
        public string PodRedirectAfterSSoCallback { get; set; }
        public string PodDotinApiToken { get; set; }
        public string PodGateway_client_id { get; set; }
        public string PodGateway_client_secret { get; set; }
        public string PodApiTokenUrl { get; set; }
        public string PodOAuthUrl { get; set; }
        public string PodBaseFanapiumApiUrl { get; set; }
        public string PodBaseFanapiumApiUrlSandbox { get; set; }
        public string PodUseSandbox { get; set; }
        public string UseHardCodedCustInfoInsteadOfMbsSso { get; set; }
        public string UseHardCodedCustInfoInsteadOfMbsSsoData { get; set; }
        public string MbsSsoUrl { get; set; }
        public string MbsPublicKey { get; set; }
        public string MbsExponent { get; set; }
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string SettingsStorage { get; set; }
        public string InvalidCharsInDesc { get; set; }
        public string BankType { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public string DepositNumRegex { get; set; }
        public string AccountNumRegex { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }
        public string Pin2Pattern { get; set; }
        public string Cvv2Pattern { get; set; }
        public string UtilityServiceAddress { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
    }

    public class GatewayOCPSetting : IGatewayOCPSetting
    {
        public string OcpTestAccountToTransferInstallment { get; set; }
        public string DoOcpInstallmentPayment { get; set; }
        public string DoReversePayment { get; set; }
        public string OcpManagementST { get; set; }
        public string BypassMbsTransferResultIfWeAreInLocalMachines { get; set; }
        public string DontCheckLimitMerchantParents { get; set; }
        public int IPGMerchantReportMonthLimitation { get; set; }
        public DateTime TransArchiveDate { get; set; }
        public int GetTransInterval { get; set; }
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string SettingsStorage { get; set; }
        public string InvalidCharsInDesc { get; set; }
        public string BankType { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public string DepositNumRegex { get; set; }
        public string AccountNumRegex { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }
        public string Pin2Pattern { get; set; }
        public string Cvv2Pattern { get; set; }
        public string UtilityServiceAddress { get; set; }
        [IsEncrypted]
        public string IPGDBConnectionString { get; set; }
        public int DBTimeout { get; set; }
        public int ReportDBTimeout { get; set; }
        public int SchedulerDBTimeout { get; set; }
        public int InsertLogDBTimeout { get; set; }
        public bool CheckIPSigntureInChannelSignture { get; set; }
        public bool CheckTimeStampInClientAuthenticate { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public bool SkipAuthorizationInLocal { get; set; }
        public string IpForwardHeaderName { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
    }

    public class MerchantWebAppSimulatorSetting : IMerchantWebAppSimulatorSetting
    {
        public string OcpInterfaceUrl { get; set; }
        public string MerchantSimulatorUrl { get; set; }
        public string OcpPageName { get; set; }
        public string SSoRedirectAfrerMbsSuccess { get; set; }
        public string PodRedirectAfterSSoCallbackMvc { get; set; }
        public string PodRedirectAfterSSoCallback { get; set; }
        public string PodDotinApiToken { get; set; }
        public string PodGateway_client_id { get; set; }
        public string PodGateway_client_secret { get; set; }
        public string PodApiTokenUrl { get; set; }
        public string PodOAuthUrl { get; set; }
        public string PodBaseFanapiumApiUrl { get; set; }
        public string PodBaseFanapiumApiUrlSandbox { get; set; }
        public string PodUseSandbox { get; set; }
        public string MbsSsoUrl { get; set; }
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string SettingsStorage { get; set; }
        public string InvalidCharsInDesc { get; set; }
        public string BankType { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public string DepositNumRegex { get; set; }
        public string AccountNumRegex { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }
        public string Pin2Pattern { get; set; }
        public string Cvv2Pattern { get; set; }
        public string UtilityServiceAddress { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }

    }

    public class MerchantPanelServiceSetting : IMerchantPanelServiceSetting
    {
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string SettingsStorage { get; set; }
        public string InvalidCharsInDesc { get; set; }
        public string BankType { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public string DepositNumRegex { get; set; }
        public string AccountNumRegex { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }
        public string Pin2Pattern { get; set; }
        public string Cvv2Pattern { get; set; }
        public string UtilityServiceAddress { get; set; }
        [IsEncrypted]
        public string IPGDBConnectionString { get; set; }
        public int DBTimeout { get; set; }
        public int ReportDBTimeout { get; set; }
        public int SchedulerDBTimeout { get; set; }
        public int InsertLogDBTimeout { get; set; }
        public bool CheckIPSigntureInChannelSignture { get; set; }
        public bool CheckTimeStampInClientAuthenticate { get; set; }


        public string ServiceUserName { get; set; }
        public string ServicePassword { get; set; }
        public int DayLimitationOnShaparakIdReport { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public bool SkipAuthorizationInLocal { get; set; }
        public string IpForwardHeaderName { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        public int GetTransactionCardNumberDayLimitation { get; set; }

        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
    }

    public class MerchantPanelSetting : IMerchantPanelSetting
    {
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string SettingsStorage { get; set; }
        public string InvalidCharsInDesc { get; set; }
        public string BankType { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public string DepositNumRegex { get; set; }
        public string AccountNumRegex { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }
        public string Pin2Pattern { get; set; }
        public string Cvv2Pattern { get; set; }
        public string UtilityServiceAddress { get; set; }
        [IsEncrypted]
        public string IPGDBConnectionString { get; set; }//not used
        public int DBTimeout { get; set; }
        public int ReportDBTimeout { get; set; }
        public int SchedulerDBTimeout { get; set; }
        public int InsertLogDBTimeout { get; set; }
        public bool CheckIPSigntureInChannelSignture { get; set; }
        public bool CheckTimeStampInClientAuthenticate { get; set; }
        public bool IsResponsiveGateway { get; set; }
        public int CaptchaWidth { get; set; }
        public int CaptchaHeight { get; set; }
        public bool SkipCaptcha { get; set; }
        public string BankName { get; set; }
        public string WebSite { get; set; }
        public string CssType { get; set; }
        public int ErrorLogReportDateRange { get; set; }
        public bool ReportsCaptchaVisible { get; set; }
        public bool ReportsHaveEmail { get; set; }
        public bool ShowCaptchaImage { get; set; }
        public string IPV4ValidFormat { get; set; }
        public string ValidMobileNumberFormat { get; set; }
        public string MailServerAddress { get; set; }
        public string MailFromAddress { get; set; }
        public int MailPortNumber { get; set; }
        public string OcpIpgDashboardUrl { get; set; }
        public bool UseHardCodedCoreSso { get; set; }
        public string CoreSsoUrl { get; set; }
        public string AdjustTimeToCompareToCoreServer { get; set; }

        public string MBPassword { get; set; }
        public int GetTransInterval { get; set; }
        public string DontCheckLimitMerchantParents { get; set; }
        public int IPGMerchantReportMonthLimitation { get; set; }
        public DateTime TransArchiveDate { get; set; }

        public string AppendingByteArrayToCard { get; set; }
        public int MaxBillPrsByDateCount { get; set; }
        public string ServiceUserName { get; set; }
        public string ServicePassword { get; set; }
        public bool ShowMerchantCaptchaImage { get; set; }
        public int EmailExpireTime { get; set; }
        public string AbsolutePath { get; set; }
        public string MainPageAddress { get; set; }
        public int GetInvoiceDayLimitation { get; set; }
        public string IRPeriodTime { get; set; }
        public bool IsBilingual { get; set; }
        public string HasBilingualTag { get; set; }
        public string WithoutRefreshPages { get; set; }
        public bool CheckIranIPCount { get; set; }
        public bool BlockForeign { get; set; }
        public bool BlkForeignByCnt { get; set; }
        public bool BlockVPN { get; set; }
        public int MaxIPRequestCount { get; set; }
        public bool SendSmsForAttack { get; set; }
        public int ClientCacheExpireTime { get; set; }
        public string SecurityMobiles { get; set; }
        public string SecuritySMSText { get; set; }
        public string DefaultLanguage { get; set; }
        public int MonthLimitation { get; set; }
        public int SmallLogoMaxSize { get; set; }
        public int LargeLogoMaxSize { get; set; }
        public string PosReportDisplay { get; set; }
        public string MerchantPanelLoginPage { get; set; }
        public string ForgetPasswordAddress { get; set; }
        public bool StopConcurrentLogin { get; set; }
        public string EnBankName { get; set; }
        public bool FullCompanyName { get; set; }
        public string MailFromAddressEn { get; set; }
        public bool MailServerUseRegisteredAccount { get; set; }
        public string MailServerUsername { get; set; }
        public string MailServerPassword { get; set; }
        [IsEncrypted]
        public string AesKey { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public string PaymentGatewayUrl { get; set; }
        public string CheckPaymentResultUrl { get; set; }
        public int CheckResultRetryCount { get; set; }
        public string VerifyPaymentUrl { get; set; }
        public string PaymentGatewayCertificationPath { get; set; }
        public bool CheckInvalidCharacterForInputs { get; set; }
        public int NumberOfSubPays { get; set; }
        public int PayaNumberOfDaysToBeConsideredInUpdateJob { get; set; }
        public int MaxTransFromSwitch { get; set; }
        public string ArchiveSwitchDataBaseTerminalTransaction { get; set; }
        public string ArchiveSwitchDataBasePOSTerminalTransaction { get; set; }
        public string ArchiveSwitchDataBaseIPGInternalServices { get; set; }
        public string JsFolder { get; set; }
        public string DisplaySettleDateFilter { get; set; }
        public int DayLimitationOnShaparakIdReport { get; set; }
        public string MerchantManagerCetificate { get; set; }
        public int DayLimitationOnGroupReport { get; set; }
        public bool SkipAuthorizationInLocal { get; set; }
        public string IpForwardHeaderName { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
        public bool HasColorFullCaptcha { get; set; }
    }

    public class SWServiceSetting : ISWService
    {
        public int ApplicationManagerJobInterval { get; set; }

        public string ApplicationManagerJobStartTime { get; set; }

        public bool EnableApplicationManagerJob { get; set; }

        public string SettingsStorage { get; set; }

        public string InvalidCharsInDesc { get; set; }

        public string BankType { get; set; }

        public string MsoNumberColumnList { get; set; }

        public string MsoNumberFormat { get; set; }

        public string ExcelEnglishColumnsList { get; set; }

        public string DepositNumRegex { get; set; }

        public string AccountNumRegex { get; set; }
        [IsEncrypted]
        public string TDESKey { get; set; }

        public string Pin2Pattern { get; set; }

        public string Cvv2Pattern { get; set; }

        public string UtilityServiceAddress { get; set; }

        public string FirstBin { get; set; }

        public string SecondBin { get; set; }
        [IsEncrypted]
        public string IPGDBConnectionString { get; set; }

        public int DBTimeout { get; set; }

        public int ReportDBTimeout { get; set; }

        public int SchedulerDBTimeout { get; set; }

        public int InsertLogDBTimeout { get; set; }

        public bool CheckIPSigntureInChannelSignture { get; set; }

        public bool CheckTimeStampInClientAuthenticate { get; set; }

        public int TransReportByOrgDayLimitation { get; set; }

        public int MaxDecryptAppPanList { get; set; }

        public string InsertUpdateInternetAndMobileTerminalsUrl { get; set; }
        public string SwitchServiceUserName { get; set; }
        public string SwitchServicePassword { get; set; }
        [IsEncrypted]
        public string AesKey { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        public int MaxNumberOfTrx { get; set; }
        public bool SkipAuthorizationInLocal { get; set; }
        public string IpForwardHeaderName { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public int GetTransactionsDayLimitation { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
    }

    public class ClientNotifierSetting : IClientNotifierSetting
    {
        public string QRLevel { get; set; }
        public int QRIconSize { get; set; }
        public int QRPixelsPerModule { get; set; }
        [IsEncrypted]
        public string AesKey { get; set; }
        public int ApplicationManagerJobInterval { get; set; }
        public string ApplicationManagerJobStartTime { get; set; }
        public bool EnableApplicationManagerJob { get; set; }
        public string SettingsStorage { get; set; }
        public string InvalidCharsInDesc { get; set; }
        public string BankType { get; set; }
        public string MsoNumberColumnList { get; set; }
        public string MsoNumberFormat { get; set; }
        public string ExcelEnglishColumnsList { get; set; }
        public string DepositNumRegex { get; set; }
        public string AccountNumRegex { get; set; }

        public string TDESKey { get; set; } // not exits in web.config
        public string Pin2Pattern { get; set; }
        public string Cvv2Pattern { get; set; }
        public string UtilityServiceAddress { get; set; }
        public string FirstBin { get; set; }
        public string SecondBin { get; set; }
        public string ForbiddenCharsForApi { get; set; }
        public bool EnableAppSettingsEncryption { get; set; }
        public string cfp { get; set; }
        public int DefaultXssBehavior { get; set; }
        public string CdnIpList { get; set; }
        [IsEncrypted]
        public string HarimPSPContainerName { get; set; }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class IsEncryptedAttribute : Attribute { }
}
