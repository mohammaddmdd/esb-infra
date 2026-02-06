using System;


namespace Fanap.IPG.Common.IPGApplication
{


    public interface IBaseSetting { }
    public interface ICommonLibrarySetting : IBaseSetting
    {
        string IPGDBConnectionString { get; }
        int DBTimeout { get; }
        int ReportDBTimeout { get; }
        int SchedulerDBTimeout { get; }
        int InsertLogDBTimeout { get; }
        bool CheckIPSigntureInChannelSignture { get; }
        bool CheckTimeStampInClientAuthenticate { get; }
        bool SkipAuthorizationInLocal { get; }
        string IpForwardHeaderName { get; }
    }

    public interface IFanapIpgCommonSetting : IBaseSetting
    {
        int ApplicationManagerJobInterval { get; }
        string ApplicationManagerJobStartTime { get; }
        bool EnableApplicationManagerJob { get; }
        string SettingsStorage { get; }
        string InvalidCharsInDesc { get; }
        string BankType { get; }
        string MsoNumberColumnList { get; }
        string MsoNumberFormat { get; }
        string ExcelEnglishColumnsList { get; }
        string DepositNumRegex { get; }
        string AccountNumRegex { get; }
        string TDESKey { get; }
        string Pin2Pattern { get; }
        string Cvv2Pattern { get; }
        string UtilityServiceAddress { get; }
        string FirstBin { get; }
        string SecondBin { get; }
        string ForbiddenCharsForApi { get; }
        bool EnableAppSettingsEncryption { get; }
        string cfp { get; }
        int DefaultXssBehavior { get; }
        string CdnIpList { get; }
        [IsEncrypted]
        string HarimPSPContainerName { get; }
    }
    public interface IDefaultSetting : IFanapIpgCommonSetting, ICommonLibrarySetting
    { }

    public interface IInterfaceSetting : IFanapIpgCommonSetting, ICaptchaControlSetting
    {
        string DefaultLanguage { get; }
        string EnBankName { get; }
        string BankName { get; }
        bool GetBalanceAuthenticate { get; }
        bool CheckShetabCards { get; }
        string BankWebsite { get; }
        string BankWebsiteEn { get; }
        string WebSite { get; }
        string MainPageAddress { get; }
        string CssType { get; }
        bool ShowTripleAccountNumber { get; }
        bool ShowMerchantCaptchaImage { get; }
        int MonthLimitation { get; }
        long MaxFileSize { get; }
        int MaxBillCount { get; }
        string ShowShaparakLogoInReceipt { get; }
        bool ShowLatestTransactions { get; }
        int MaxTransferCount { get; }
        bool ShowCaptchaImage { get; }
        int BillIdMaxLength { get; }
        int PayIdMaxLength { get; }
        bool MobileBillPayment { get; }
        string FirstBin { get; }
        string SecondBin { get; }
        string EdqamBins { get; }
        bool CheckShetabChargeCCards { get; }
        string CCValidCards { get; }
        bool CheckForTransfer { get; }
        int MtnMaxCount { get; }
        bool SaveFullCardInfo { get; }
        int PayvandVerificationCodeTimeOut { get; }
        bool RequeredActivation { get; }
        string AbsolutePath { get; }
        bool HasInsuredPersonName { get; }
        int InvoiceExpireTime { get; }
        int CCMaxAmount { get; }
        int CCMinAmount { get; }
        bool CheckShetabExtendCCards { get; }
        int ZainCompCode { get; }
        bool ForgotPasswordSendSMS { get; }
        int SmsExpireTime { get; }
        int EmailExpireTime { get; }
        bool HasCardListDom { get; }
        int InvoiceMinAmount { get; }
        int MerchantLogoCacheExpireTime { get; }
        bool CheckShetabIssueCCards { get; }
        bool SendVerificationCodeForIssueCC { get; }
        int CyberVerificationCodeTimeOut { get; }
        bool CheckForStatement { get; }
        bool GetStatementAuthenticate { get; }
        string IRPeriodTime { get; }
        bool IsBilingual { get; }
        string HasBilingualTag { get; }
        string WithoutRefreshPages { get; }
        bool CheckIranIPCount { get; }
        bool BlockForeign { get; }
        bool BlkForeignByCnt { get; }
        bool BlockVPN { get; }
        int MaxIPRequestCount { get; }
        bool SendSmsForAttack { get; }
        int ClientCacheExpireTime { get; }
        string SecurityMobiles { get; }
        string SecuritySMSText { get; }
        bool HaveLogin { get; }
        bool HasMarqueeTag { get; }
        bool HaveVerticalMenu { get; }
        bool HaveHorizentalMenu { get; }
        bool ChangeEpayHeader { get; }
        int ShowCaptchaTryIndex { get; }
        bool SendLoginSms { get; }
        string MCI1000Visibility { get; }
        string ExtraMciChargeCards { get; }
        int MciMaxCount { get; }
        string md5sumPath { get; }
        string JsFolder { get; }
        bool ShowHelpIcon { get; }
        string PaymentGatewayUrl { get; }
        string ShowSupportInfo { get; }
        string supportInfoText { get; }
        string EnsupportInfoText { get; }
        string supportPhoneNumber { get; }
        string EnSupportPhoneNumber { get; }
        string ShowEmailInEpayment { get; }
        string MPaymentJarLink { get; }
        string MPaymentJadLink { get; }
        string MPayAPk { get; }
        int MaxRialAmountToTransferOnPayOrder { get; }
        string IBankAddress { get; }
        string DisplayDiscription { get; }
        string MailAddress { get; }
        string ShowEpaymentHelps { get; }
        string ForgetPasswordAddress { get; }
        int RightelMaxCount { get; }
        bool HaveBacthBillByBillPayment { get; }
        bool HasNotContractedShaparakBatchBillPayment { get; }
        bool CheckInvalidCharacterForInputs { get; }
        string UIKeyContainer { get; }
        string AesKey { get; }
        string ValidListofAmountforExternal { get; }
        string ValidListofAmountforMCI { get; }
        string ValidListofAmountforRightel { get; }
        string ValidListofAmountforTaliya { get; }
        string ValidListofAmountforIrancell { get; }
        string PaymentGatewayCertificationPath { get; }
        string CheckResultTimeOutSMSText { get; }
        int CheckResultRetryCount { get; }
        string CheckResultTimeOutMobiles { get; }
        int CheckResultTimeOutCountToSMS { get; }
        string VerifyPaymentUrl { get; }
        string CheckPaymentResultUrl { get; }
        string DoRefundUrl { get; }
        int ExternalChargeCardReverseRetryCount { get; }
        bool ShaparakTwoStepsVerification { get; }
        string DontCheckNameList { get; }
        bool ChangeEpayTerminal { get; }
        string MailServerUsername { get; }
        string MailServerPassword { get; }
        bool MailServerUseRegisteredAccount { get; }
        int MailPortNumber { get; }
        string MailServerAddress { get; }
        string MailFromAddress { get; }
        string MailFromAddressEn { get; }
        bool FullCompanyName { get; }
        bool StopConcurrentLogin { get; }
        string AvailableInsuranceComCode { get; }
        int NumberOfMonthsInLatestReports { get; }
        int TaliyaMaxCount { get; }
        bool ShetabCardAllowedForTransferToAccount { get; }
        bool DisplayCardBalance { get; }
        int MenuBarMaxOpenedItem { get; }
        bool ShowUnsuccessfulLogin { get; }
        bool ShowLoginLogs { get; }
        int RegisterPayAmount { get; }
        string DisplaySettleDateFilter { get; }
        int GetInvoiceDayLimitation { get; }
        string PosReportDisplay { get; }
        int SmallLogoMaxSize { get; }
        int LargeLogoMaxSize { get; }
        string MerchantPanelLoginPage { get; }
        string TimerStamp { get; }
        int Mtn10000 { get; }
        int Mtn20000 { get; }
        int Mtn50000 { get; }
        int Mtn100000 { get; }
        int Mtn200000 { get; }
        int Mtn500000 { get; }
        int Mtn1000000 { get; }
        int Mci10000 { get; }
        int Mci20000 { get; }
        int Mci50000 { get; }
        int Mci100000 { get; }
        int Mci200000 { get; }
        int Mci500000 { get; }
        int Mci1000000 { get; }
        int R20000 { get; }
        int R50000 { get; }
        int R100000 { get; }
        int T20000 { get; }
        int T50000 { get; }
        int T100000 { get; }
        int T200000 { get; }
        int DayLimitationOnShaparakIdReport { get; }
        int DayLimitationOnGroupReport { get; }
        string PaymentServicesUrl { get; }
        string ReportPaymentUrl { get; }
        string InternetServicesUrl { get; }
        string UserManagerServicesUrl { get; }
        string MerchantManagerServisesUrl { get; }
        string SwitchServicesUrl { get; }

        int PaymentTimeout { get; }
        int ReportPaymentTimeout { get; }
        int InternetServicesTimeout { get; }
        int UserManagerTimeout { get; }
        int MerchantManagerTimeout { get; }
        int SwitchServicesTimeout { get; }
        bool DocDescVisibility { get; }
        bool SaveWithOutClick { get; }
        bool SwitchToUseLatesCard { get; }
        bool CreateServerThemeFiles { get; }
        string ThemeFiles { get; }
        bool SkipCheckCardNumberOnUi { get; }
        string CdnIpList { get; }
        string SignalRServerPath { get; }
        bool QrCodeEnabled { get; }
        int ExpirePaymentCashMinutes { get; }

        bool HasShetabCardOnLogin { get; }
        bool HasDoHotCardOnBlockCard { get; }
        bool HasCheckBillCompany { get; }
        bool HasMerchantSetCardNumber { get; }

        bool HasTopupProductList { get; }
        string IpgInterfaceContainerName { get; }
        int MBSCoreServicesTimeout { get; }
        string MBSCoreServicesUrl { get; }
        bool HasJsonOnTransactionList { get; }
        string OtpMinutesExp { get; }

        int InsuredServiceTimeOut { get; }
        string InsuredServiceUrl { get; }

        string OtpIIN { get; }
        string OtpBusinessCategoryCode { get; }
        string OtpBusinessSubCategoryCode { get; }

        bool HarimHasSign { get; }

        string CardAcceptorEmail { get; }   
        string EsbUrl { get; }

        string ApiKeyESB { get; }
        string ESBContainerName { get; }
        string EsbMainUrl { get; }
        string EsbInquiryPath { get; }

        string ValidHostUrls { get; }
        string ForbiddenCharsUrl { get; }
        bool CheckXss { get; }
        int HarimVersion { get; }
        string OtpRequesterId { get; }
        string AcceptorTerminalId { get; }
        bool ShowChargeCardMenu { get; }
        bool ShowTopUpChargeMenu { get; }
        string HasShetabOtpPages { get; }
    }
    public interface IGatewaySetting : IFanapIpgCommonSetting, ICommonLibrarySetting
    {
        bool DoMultiPayment { get; }
        bool DoRedisHeartbeat { get; }
        int MinPin2Length { get; }
        string DontCheckNameList { get; }
        int UdBillKind { get; }
        int MyTerminalID { get; }
        int EpaymentTopupTerminalID { get; }
        long MyMerchantID { get; }
        long EpaymentTopupMerchantID { get; }
        bool SetSeqNumberTranDateByCaller { get; }
        bool SecurePassword { get; }
        string SecurePasswordSteps { get; }
        string ExtraWords { get; }
        string FirstBin { get; }
        string SecondBin { get; }
        string EdqamBins { get; }
        bool ShetabCardAllowedForTransferToAccount { get; }
        string AvailableInsuranceComCode { get; }
        string ArchiveTransactionServiceUrl { get; }
        string ArchivePOSTerminalTransaction { get; }
        string ArchiveSwitchInternalServicesUrl { get; }
        bool DoReversePayment { get; }
        bool DoCCSettlment { get; }
        bool DoGiftCardSettlment { get; }
        bool DoReverseTransaction { get; }
        bool DoConfirmation { get; }
        bool DoUpdatePayaStatus { get; }
        bool LaunchAutomaticTestSwitch { get; }
        string TestSwitchPath { get; }
        string USSDCodeCharacters { get; }
        int USSDCodeLenght { get; }
        string LoginSMSMessage { get; }
        int ForgottenCodeLenght { get; }
        string FarsiBankName { get; }
        string ForgottenCodeCharacters { get; }
        string VerificationCodeMessage { get; }
        bool ckeckUsernameForMPayUser { get; }
        string CodeCharacter { get; }
        int MPaymentCodeLenght { get; }
        int WebBlockCount { get; }
        int DeviceBlockCount { get; }

        string SwitchContainerName { get; }
        int ExternalChargeCardGetAndLockRetryCount { get; }
        int ExternalChargeCardConfirmRetryCount { get; }
        int ExternalChargeCardReleaseRetryCount { get; }
        string SMSSenderAddress { get; }
        int SMSSenderPort { get; }
        DateTime TransArchiveDate { get; }
        int NumOfLatestTrans { get; }
        int NumOfLatestBatchTrans { get; }
        bool CheckShaparakPursuit { get; }
        DateTime ShaparakPursuitStartDate { get; }
        int BankAndShaparakOverlappedMonths { get; }
        int NumberOfTerminalTransactionsByDate { get; }
        int TerminalTransactionsByDateMaxDuration { get; }
        string PayvandPortalAddress { get; }

        string PayvandPortalPassword { get; }
        string PayvandInitializationVector { get; }
        string PayvandPortalKey { get; }
        bool UsePayPalTermID { get; }
        string PaymentServiceValidTerminals { get; }
        bool CheckMerchantWebSiteUrl { get; }
        int GiftCardMaxCount { get; }
        decimal GiftCardMaxAmount { get; }
        decimal GiftCardComission { get; }
        string GiftCardBillCompanyDepositNumber { get; }
        string ValidMobileNumberFormat { get; }
        int SamsungMerchID { get; }
        int SamsungTermID { get; }
        string SamsungContainerName { get; }
        int EpaymentMerchID { get; }
        int EpaymentTermID { get; }
        string EpaymentContainerName { get; }
        string EpaymentTopupContainerName { get; }
        bool ChangeMobileGPRSInGetBalance { get; }
        bool AcceptMultiTransferTypeInMultiPayment { get; }
        int MaxTopupChargeAmount { get; }
        int MinTopupChargeAmount { get; }
        string CutOffTime { get; }
        int AfterCutOffRestrictMins { get; }
        //int MaxCountRetryCofirmCardCharge { get; }
        int ExternalChargeCardMerchID { get; }
        int ExternalChargeCardTermID { get; }
        string ExternalChargeCardContainerName { get; }
        int FinixCyberCardComission { get; }
        long BankCardGroupID { get; }
        long FinixCardGroupID { get; }
        bool HasBatchBill { get; }
        int BillIdMaxLength { get; }
        int PayIdMaxLength { get; }
        string DotinCommissionDepositNameShetabCard { get; }
        string CyberDechargeDepositNumber { get; }
        bool ChangeMobileGPRSInPayOrder { get; }
        string GiftCardUdBillCompany { get; }
        string CyberCardUDBillCompany { get; }
        string CyberCardUDBillKind { get; }
        int MerchandCode { get; }
        int TerminalCode { get; }
        int CyberCardThirdPartyCompany { get; }
        bool AllowThirdPartyTransfer { get; }
        bool EnableGetCardFormPayvand { get; }
        bool SendDestCommandIDToSW { get; }
        bool CheckShetabGiftCard { get; }
        string GiftCardIssueValidCards { get; }
        string CCRealAmountAccount { get; }
        string CCComissionAccount { get; }
        decimal CardAuthenticatePayAmount { get; }
        bool CheckShetabCards { get; }
        string GetBalanceAccessList { get; }
        string CyberKeyContainerName { get; }
        int TransferMerchantCode { get; }
        int TransferTerminalCode { get; }
        string TransferKeyContainerName { get; }
        int CardAuthenticateMerchantID { get; }
        int CardAuthenticateTerminalID { get; }
        string CardAuthenticateContainerName { get; }
        string DotinCommissionShebaShetabCard { get; }
        string TransferToAccountAccessList { get; }
        string BillPaymentAccessList { get; }
        string GBCardNumber { get; }
        string GBPin2 { get; }
        string GBCvv2 { get; }
        string GBExpireMonth { get; }
        string GBExpireYear { get; }
        int TelInvoiceExpireTime { get; }
        int TimeOutCountToSMS { get; }
        string TimeOutMobiles { get; }
        string TimeOutSMSText { get; }
        int ReverseTimerInterval { get; }
        string GetVoucherAccessList { get; }
        int MaxChargeCount { get; }
        bool ChangeCompanyToFanapIC { get; }
        bool ChangeMCI1000Company { get; }
        decimal CCMaxComission { get; }
        decimal CCMinComission { get; }
        decimal CCComissionPercent { get; }
        decimal ChCCMaxComission { get; }
        decimal ChCCMinComission { get; }
        decimal ChCCComissionPercent { get; }
        decimal CyberCardMaxAmount { get; }
        decimal CyberCardMinAmount { get; }
        decimal FinixCyberCardMinAmount { get; }
        string cardNumber { get; }
        int CyberCardLifeTime { get; }
        string DotinCommissionDepositNumber { get; }
        string AccountPattern { get; }
        bool AllowInBankTransfer { get; }
        string PayOrderAccessList { get; }
        int MobileCardExpMonth { get; }
        int MobileCardExpYear { get; }
        double UserSessionTimeout { get; }
        int NumberOfSubPays { get; }
        int PayaNumberOfDaysToBeConsideredInUpdateJob { get; }
        int MaxTransFromSwitch { get; }
        double GetTransInterval { get; }
        string DontCheckLimitMerchantParents { get; }
        int MaxPaymentTrans { get; }
        string AppendingByteArrayToCard { get; }
        int MaxBillPrsByDateCount { get; }
        string ServiceUserName { get; }
        string ServicePassword { get; }
        string EPaymentUserName { get; }
        string MBSKeyContainerName { get; }
        int GetDepositListInfoMaxCount { get; }
        int ReverseTransferMoneyTryCount { get; }
        string DotinCommissionDepositName { get; }
        string AesKey { get; }
        string MessageTripleDesKey { get; }
        bool HasBillBankIdToSW { get; }
        bool SendingInvoiceUIDToSwitch { get; }
        bool HasMultiPaymentDataTagToSW { get; }
        bool HasDocDescription { get; }
        bool HasThirdPartyMultiPaymentTagToSwitch { get; }
        int CCSettlmentTimerInterval { get; }
        string CCSettlmentST { get; }
        string PaymaUdBillAccount { get; }
        int TransfersTimerInterval { get; }
        int RedisHeartbeatTimerInterval { get; }
        string DesShebaFirstNameMultiPay { get; }
        string DesShebaLastNameMultiPay { get; }
        int PayaTimerInterval { get; }
        int ReverseTransTimerInterval { get; }
        int ConfirmationTimerInterval { get; }
        int DelayTimeBeforeStartingEachReverseThread { get; }
        int NumberOfReverseThreads { get; }
        string ReverseTranExceptionOccuredSMSText { get; }
        string ConfirmationExceptionOccuredSMSText { get; }
        int NumberOfReversedToUseMultiThreads { get; }
        int MaxTransReverseCountOnJob { get; }
        int MaxConfirmationCountOnJob { get; }
        string PaymaThirdPartyAccount { get; }
        string MultiPaymentST { get; }
        string RedisHeartbeatST { get; }
        int WaitingForAnswer { get; }
        int WaitingForReverse { get; }
        int MaxReverseSendCount { get; }
        string NotReversibleTrx { get; }
        int SocketBackLog { get; }
        int NoResFromSwDurToNotSendNewMsg { get; }
        int DontSentMsgToSwDuration { get; }
        string DontSendMessageToSwitchSMSText { get; }
        bool DontSendTopupReverse { get; }
        string UpdatePayaStatusST { get; }
        string ReversePaymentST { get; }
        string ReverseTransacionST { get; }
        string ConfirmationST { get; }
        int NumberOfTransfers { get; }
        int NumberOfBills { get; }
        int NumberOfCards { get; }
        int NumberOfPayOrders { get; }
        int NumberOfCyberCards { get; }
        int NumberOfPayment { get; }
        int FinixMerchant { get; }
        int FinixTerminal { get; }
        long FinixOrganization { get; }
        string FinixKeyContainerName { get; }
        string BankName { get; }
        int SwitchTimeout { get; }
        bool HasVoucherBankIdToSW { get; }
        int IPGMerchantReportMonthLimitation { get; }
        int DayLimitationOnShaparakIdReport { get; }
        int PursuitMonthLimitationRange { get; }
        int ThirdPartyReportMonthLimitation { get; }
        int ThirdPartyReportCountLimitation { get; }
        string ExtraServicesReverseJobST { get; }
        int ExtraServicesReverseJobInterval { get; }
        string GiftCardSettlementST { get; }
        bool DoExtraServicesReverse { get; }
        int MaxRevCntOnExtraServicesReverseJob { get; }
        bool AllowShetabCardInstallmentPayment { get; }
        bool EnableGiftCardShetabComission { get; }
        bool EnableGiftCardComission { get; }
        int GiftCardSettlmentTimerInterval { get; }
        string GiftCardComissionAccount { get; }

        string ShaparakRepServicesUrl { get; }
        string POSTermResetCodeUrl { get; }
        string ModernBankingServiceUrl { get; }
        string SWInternalSrvUrl { get; }
        string ThirdPartyTransferServicesUrl { get; }
        string BillServicesUrl { get; }
        string XRMServicesUrl { get; }
        string PosTransactionReportUrl { get; }
        string ShaparakServiceUrl { get; }
        string TransactionServiceUrl { get; }
        string SwitchExternalServicesUrl { get; }
        string ShaparakPayvandServiceUrl { get; }
        string InsuranceSevicesUrl { get; }
        string SwitchInternalServicesUrl { get; }

        int BillPaymentServiceTimeout { get; }
        int InsuranceServiceTimeout { get; }
        int ShaparakPayvandServiceTimeout { get; }
        int ShaparakRepServicesTimeout { get; }
        int ShaparakServicesTimeout { get; }
        int ThirdPartyTransferServicesTimeout { get; }
        int ModernBankingServiceTimeout { get; }
        int POSTermResetCodeTimeout { get; }
        int SwitchInternalServicesTimeout { get; }
        int SwitchExternalServicesTimeout { get; }
        int PosTransactionReportTimeout { get; }
        int XRMServicesTimeout { get; }
        int SWInternalSrvTimeout { get; }
        int TransactionServiceTimeOut { get; }
        int GetMpayTrxDays { get; }
        bool UseRedis { get; }
        int RedisLockWhileMaxTries { get; }
        int RedisLockWhileWaitMillisecs { get; }
        int RedisLockTimeoutSeconds { get; }
        string RedisClientName { get; }
        string RedisClientPort { get; }
        string RedisEndPoints { get; }
        string RedisPassword { get;  }

        string RedisUsedKeys { get; }
        int TransReportByOrgDayLimitation { get; }
        bool QrCodeEnabled { get; }
        string SignalRServerPath { get; }
        bool HasPIDN { get; }
        bool AppNameEnabled { get; }
        bool PhoneNumberForMessagesEnabled { get; }
        int MerchantCustomCompany { get; }
        bool SkipAuthorizationInLocal { get; }

        int RedisReferenceNumberBatchModeSize { get; }
        int RedisSeqCounterBatchModeSize { get; }

        int RedisInvoiceUidTicksPrefix { get; }

        bool RedisInvoiceUidTicksPrefixCheckDuplicates { get; }

        bool EnableAppSettingsEncryption { get; }
        /// <summary>
        /// Crypto Folder Path Address - must no be so obvious for the hacker and should not give him any clue
        /// </summary>
        string cfp { get; }

        bool HasTopupExtraFields { get; }
        bool HasAuthorizeCardOnShetab7 { get; }
        bool PayvandHardCoded { get; }

        bool AllowTextOnGiftCard { get; }
        bool HasTwoStepTopup { get; }
        int ClearRedisTransactionTimeout { get; }
        int InsertTransactionTryCount { get; }
        int InsertTransactionInterval { get; }
        bool UseRedisForTransaction { get; }
        string CachedTransactionST { get; }
        int CachedTransactionTimerInterval { get; }
        bool DoCachedTransactionJob { get; }
        double DelayTimeBeforeHandleRedisTransactions { get; }
        int CoreBankingServiceTimeout { get; }
        string CoreBankingServiceUrl { get; }
        string MBSClientUsername { get; }
        string MBSBSChannelKeyContainerName { get; }
        string CorePassword { get; }
        string CoreUserName { get; }
        string CoreBranchCode { get; }
        bool ShowCoreException { get; }
        string CoreServiceAddress { get; }
        int MobileMerchantId { get; }
        int MobileTerminalId { get; }
        double RrnCacheTimeOut { get; }
      
        
        string EsbContainerName { get; }
        int EsbTimeout { get; }
        string EsbTransferReportUrl { get; }
        string EsbChargeReportUrl { get; }
        string EsbApiKey { get; }
        string EsbBillReportUrl { get; }
        string DontSendCardDetailSwTerminals { get; }
    }
    public interface IIPGDashboardSetting : IFanapIpgCommonSetting, ICommonLibrarySetting, ICaptchaControlSetting
    {
        string BankName { get; }
        string WebSite { get; }
        string CssType { get; }
        int ErrorLogReportDateRange { get; }
        bool ReportsCaptchaVisible { get; }
        bool ReportsHaveEmail { get; }
        bool ShowCaptchaImage { get; }
        string IPV4ValidFormat { get; }
        string ValidMobileNumberFormat { get; }
        string MailServerAddress { get; }
        string MailFromAddress { get; }
        int MailPortNumber { get; }
        string OcpIpgDashboardUrl { get; }
        bool UseHardCodedCoreSso { get; }
        string CoreSsoUrl { get; }
        string AdjustTimeToCompareToCoreServer { get; }

        string MBPassword { get; }
        string HardCodedCoreSsoData { get; }
        string TempCreditorsBankAccount { get; }
        decimal AssuranceCreditRatio { get; }
    }
    public interface ICaptchaControlSetting : IBaseSetting
    {
        bool IsResponsiveGateway { get; }
        int CaptchaWidth { get; }
        int CaptchaHeight { get; }
        bool SkipCaptcha { get; }
        bool HasColorFullCaptcha { get; }
    }
    public interface IThirdPartySetting : IFanapIpgCommonSetting, ICommonLibrarySetting
    {
        string AyandehUserName { get; }
        string AyandehPassword { get; }
        string AyandehCardInfoUrl { get; }
        string AyandehTransferCardToCardUrl { get; }
        string AyandehClientId { get; }
        string KeshavarziHostId { get; }
        string KeshavarziHostApiKey { get; }
        string KeshavarziCardInfoUrl { get; }
        string KeshavarziTransferToCardUrl { get; }
        string ThirdPartyKeyContainerName { get; }
        string KeshavarziCertificateLocation { get; }
        string MellatTransferCardToCardUrl { get; }
        string MellatCardInfoUrl { get; }
        string MellatApiKey { get; }
        string MellatKeyContainerName { get; }
        string MelliTransferCardToCardUrl { get; }
        string MelliGetTokenUrl { get; }
        string MelliClientKey { get; }
        string MelliClientSecret { get; }
        string MelliGrantType { get; }
        string MelliCardInfoUrl { get; }
        string MelliBranchCode { get; }
        string MelliUserName { get; }
        string MelliScope { get; }
        int ThirdPartyServiceTimeout { get; }
        string ParsianUserName { get; }
        string ParsianPassword { get; }
        string SamanChannelCode { get; }
        string ThirdPartyTransferTerminals { get; }
        string IranzaminBankId { get; }
        string PostBankBankId { get; }
        string SinaUserName { get; }
        string SinaPassword { get; }
        string KeyContainerName1024 { get; }
        string TejaratPassword { get; }
        string EghtesadNovinBankId { get; }
        string ToseeBankId { get; }
        string TosanCardInfoUrl { get; }
        string TosanTransferUrl { get; }
        string TosanAppKey { get; }
        string TosanTokenId { get; }
        string TosanDeviceId { get; }
        string PasargadUserName { get; }
        string PasargadServiceUrl { get; }
        string ToseeTaavonServiceUrl { get; }
        string ToseeTaavonUserName { get; }
        string DeyBankId { get; }
        string NoorApplicationCode { get; }
        string NoorUserName { get; }
        string NoorPassword { get; }
        string NoorGetTokenUrl { get; }
        string NoorCardInfoUrl { get; }
        string Noor3DesKey { get; }
        string NoorTransferUrl { get; }
        string AnsarBankId { get; }
        int MaxTransferAmount { get; }
        string SepahUserName { get; }
        string SepahPassword { get; }
        string KhavarmianehKey { get; }
        string KhavarmianehCustomer { get; }
        string KhavarmianehServerAddress { get; }
        int SepahGateIndex { get; }
        int SepahshetabVersion { get; }
        string SepahCardAcceptorName { get; }
        string SepahPostalCode { get; }
        string SepahContactInformation { get; }
        int MelliActiveService { get; }
        string MelliPardakhtUserName { get; }
        string MelliPardakhtPassword { get; }
        string MelliPardakhtEncriptionKey { get; }
        string MelliPardakhtCardInfoUrl { get; }
        string MelliPardakhtTransfer { get; }
        string GardeshgariServiceUrl { get; }
        string GardeshgariUserName { get; }
    }
    public interface IInterfaceOCPSetting : IFanapIpgCommonSetting
    {
        string OcpInterfaceUrl { get; }
        string MerchantSimulatorUrl { get; }
        string OcpPageName { get; }
        string SSoRedirectAfrerMbsSuccess { get; }
        string PodRedirectAfterSSoCallbackMvc { get; }
        string PodRedirectAfterSSoCallback { get; }
        string PodDotinApiToken { get; }
        string PodGateway_client_id { get; }
        string PodGateway_client_secret { get; }
        string PodApiTokenUrl { get; }
        string PodOAuthUrl { get; }
        string PodBaseFanapiumApiUrl { get; }
        string PodBaseFanapiumApiUrlSandbox { get; }
        string PodUseSandbox { get; }
        string UseHardCodedCustInfoInsteadOfMbsSso { get; }
        string UseHardCodedCustInfoInsteadOfMbsSsoData { get; }
        string MbsSsoUrl { get; }
        string MbsPublicKey { get; }
        string MbsExponent { get; }

    }
    public interface IGatewayOCPSetting : IFanapIpgCommonSetting, ICommonLibrarySetting
    {
        string OcpTestAccountToTransferInstallment { get; }
        string DoOcpInstallmentPayment { get; }
        string DoReversePayment { get; }
        string OcpManagementST { get; }
        string BypassMbsTransferResultIfWeAreInLocalMachines { get; }
        string DontCheckLimitMerchantParents { get; }
        int IPGMerchantReportMonthLimitation { get; }
        DateTime TransArchiveDate { get; }
        int GetTransInterval { get; }

    }
    public interface IMerchantWebAppSimulatorSetting : IFanapIpgCommonSetting
    {
        string OcpInterfaceUrl { get; }
        string MerchantSimulatorUrl { get; }
        string OcpPageName { get; }
        string SSoRedirectAfrerMbsSuccess { get; }
        string PodRedirectAfterSSoCallbackMvc { get; }
        string PodRedirectAfterSSoCallback { get; }
        string PodDotinApiToken { get; }
        string PodGateway_client_id { get; }
        string PodGateway_client_secret { get; }
        string PodApiTokenUrl { get; }
        string PodOAuthUrl { get; }
        string PodBaseFanapiumApiUrl { get; }
        string PodBaseFanapiumApiUrlSandbox { get; }
        string PodUseSandbox { get; }
        string MbsSsoUrl { get; }
    }
    public interface IInsuredServiceSetting : IFanapIpgCommonSetting, ICommonLibrarySetting
    {
        string InsuranceUserName { get; }
        string InsurancePassWord { get; }
        int InsuredNameTimeOutException { get; }
        int PayvandPortalTimeOut { get; }
        string PayvandPortalAddress { get; }
        string PayvandPortalPassword { get; }
        string PayvandInitializationVector { get; }
        string PayvandPortalKey { get; }
        string TaavonTopUpUrl { get; }
        string HarimAuthPassword { get; }
        string HarimAuthUsername { get; }
        string HarimUrl { get; }


    }
    public interface IAdministrationServiceSetting : IFanapIpgCommonSetting, ICommonLibrarySetting
    {
        string AppendingByteArrayToCard { get; }
        bool CheckUserClientIP { get; }
        DateTime TransArchiveDate { get; }
        int MaxLoginTry { get; set; }
        string MainAccessList { get; set; }
        string MaxReportRowCount { get; set; }
    }

    public interface IMerchantPanelSetting : IFanapIpgCommonSetting, ICommonLibrarySetting, ICaptchaControlSetting
    {
        string BankName { get; }
        string WebSite { get; }
        string CssType { get; }
        int ErrorLogReportDateRange { get; }
        bool ReportsCaptchaVisible { get; }
        bool ReportsHaveEmail { get; }
        bool ShowCaptchaImage { get; }
        string IPV4ValidFormat { get; }
        string ValidMobileNumberFormat { get; }
        string MailServerAddress { get; }
        string MailFromAddress { get; }
        int MailPortNumber { get; }
        string OcpIpgDashboardUrl { get; }
        bool UseHardCodedCoreSso { get; }
        string CoreSsoUrl { get; }
        string AdjustTimeToCompareToCoreServer { get; }

        string MBPassword { get; }
        int GetTransInterval { get; }
        string DontCheckLimitMerchantParents { get; }

        int IPGMerchantReportMonthLimitation { get; }
        DateTime TransArchiveDate { get; }
        string AppendingByteArrayToCard { get; }
        int MaxBillPrsByDateCount { get; }
        string ServiceUserName { get; }
        string ServicePassword { get; }
        bool ShowMerchantCaptchaImage { get; }
        int EmailExpireTime { get; }
        string AbsolutePath { get; }
        string MainPageAddress { get; }
        int GetInvoiceDayLimitation { get; }
        string IRPeriodTime { get; }
        bool IsBilingual { get; }
        string HasBilingualTag { get; }
        string WithoutRefreshPages { get; }
        bool CheckIranIPCount { get; }
        bool BlockForeign { get; }
        bool BlkForeignByCnt { get; }
        bool BlockVPN { get; }
        int MaxIPRequestCount { get; }
        bool SendSmsForAttack { get; }
        int ClientCacheExpireTime { get; }
        string SecurityMobiles { get; }
        string SecuritySMSText { get; }
        string DefaultLanguage { get; }
        int MonthLimitation { get; }
        int SmallLogoMaxSize { get; }
        int LargeLogoMaxSize { get; }
        string PosReportDisplay { get; }
        string MerchantPanelLoginPage { get; }
        string ForgetPasswordAddress { get; }
        bool StopConcurrentLogin { get; }
        string EnBankName { get; }
        bool FullCompanyName { get; }
        string MailFromAddressEn { get; }
        bool MailServerUseRegisteredAccount { get; }
        string MailServerUsername { get; }
        string MailServerPassword { get; }
        string AesKey { get; }
        string FirstBin { get; }
        string SecondBin { get; }
        string PaymentGatewayUrl { get; }
        string CheckPaymentResultUrl { get; }
        int CheckResultRetryCount { get; }
        string VerifyPaymentUrl { get; }
        string PaymentGatewayCertificationPath { get; }
        bool CheckInvalidCharacterForInputs { get; }
        int NumberOfSubPays { get; }
        int PayaNumberOfDaysToBeConsideredInUpdateJob { get; }
        int MaxTransFromSwitch { get; }
        string ArchiveSwitchDataBaseTerminalTransaction { get; }
        string ArchiveSwitchDataBasePOSTerminalTransaction { get; }
        string ArchiveSwitchDataBaseIPGInternalServices { get; }
        string JsFolder { get; }
        string DisplaySettleDateFilter { get; }
        int DayLimitationOnShaparakIdReport { get; }
        string MerchantManagerCetificate { get; }
        int DayLimitationOnGroupReport { get; }

    }

    public interface IMerchantPanelServiceSetting : IFanapIpgCommonSetting, ICommonLibrarySetting
    {
        string ServiceUserName { get; }
        string ServicePassword { get; }
        int DayLimitationOnShaparakIdReport { get; }
        int GetTransactionCardNumberDayLimitation { get; }

    }

    public interface ISWService : IFanapIpgCommonSetting, ICommonLibrarySetting
    {
        int TransReportByOrgDayLimitation { get; }
        int MaxDecryptAppPanList { get; }
        string InsertUpdateInternetAndMobileTerminalsUrl { get; }
        string SwitchServiceUserName { get; }
        string SwitchServicePassword { get; }
        string AesKey { get; }
        bool EnableAppSettingsEncryption { get; }
        string cfp { get; }
        int MaxNumberOfTrx { get; }
        int GetTransactionsDayLimitation { get; }
    }

    public interface IClientNotifierSetting : IFanapIpgCommonSetting
    {
        string QRLevel { get; }
        int QRIconSize { get; }
        int QRPixelsPerModule { get; }
        string AesKey { get; }
    }




}
