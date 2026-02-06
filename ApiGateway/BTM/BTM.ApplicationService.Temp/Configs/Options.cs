using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Sso;

namespace ServiceBus.ApiGateway.BTM.Configs
{
    public class Options
    {
        public CoreConfiguration Core { get; set; } = new CoreConfiguration();
        public CmsConfiguration Cms { get; set; } = new CmsConfiguration();
        public QueueConfiguration QueueConfiguration { get; set; } = new QueueConfiguration();
        public JobConfiguration Job { get; set; } = new JobConfiguration();
        public Queues Queues { get; set; } = new Queues();
        public EsbConfiguration Esb { get; set; } = new EsbConfiguration();
        public BtmConfiguration Btm { get; set; } = new BtmConfiguration();
        public DispatcherOptions DispatcherOptions { get; set; } = new DispatcherOptions();
        public bool UseDbHost { get; set; }
        public string DbType { get; set; }
        public int CommandTimeout { get; set; }
        public SimulatorConfiguration Simulator { get; set; } = new SimulatorConfiguration();
        public ContradictionOption ContradictionOption { get; set; } = new ContradictionOption();
        public ExternalQueueConfig ExternalQueueConfig { get; set; } = new ExternalQueueConfig();
        public SsoConfigurationDto OAuthConfig { get; set; } = new SsoConfigurationDto();
        public DynamicTransactionQueuesSync DynamicTransactionQueuesSync { get; set; } = new DynamicTransactionQueuesSync();
        public DynamicTransactionQueuesAsync DynamicTransactionQueuesAsync { get; set; } = new DynamicTransactionQueuesAsync();
    }

    public class DynamicTransactionQueuesSync
    {
        public List<string> Queues { get; set; } = [];

        public void Set(DynamicTransactionQueuesSync syncQueues)
        {
            Queues = syncQueues.Queues;
        }
    }

    public class DynamicTransactionQueuesAsync
    {
        public List<string> Queues { get; set; } = [];

        public void Set(DynamicTransactionQueuesAsync syncQueues)
        {
            Queues = syncQueues.Queues;
        }
    }


    public class CmsConfiguration
    {
        public string Url { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public void Set(CmsConfiguration cmsConfiguration)
        {
            Url = cmsConfiguration.Url;
            Username = cmsConfiguration.Username;
            Password = cmsConfiguration.Password;
        }
    }

    public class CoreConfiguration
    {
        public string Url { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string IP { get; set; }
        public string CurrentBranch { get; set; }

        public void Set(CoreConfiguration coreConfiguration)
        {
            Url = coreConfiguration.Url;
            Username = coreConfiguration.Username;
            Password = coreConfiguration.Password;
            CurrentBranch = coreConfiguration.CurrentBranch;
            IP = coreConfiguration.IP;
        }
    }

    public class Queues
    {
        public TransactionConfiguration TransactionInfo { get; set; }
        public TransactionExceptionConfiguration TransactionExceptionInfo { get; set; }

        public ReverseTransactionConfiguration ReverseTransaction { get; set; }

        public NotificationQueueConfiguration Notifications { get; set; }

        public ArdQueueConfiguration Ard { get; set; }

        public ReverseJobQueueConfiguration ReverseJobs { get; set; }

        public EndpointLogsQueueConfiguration EndpointLogs { get; set; }
        public ReverseInProgressConfiguration ReverseInProgress { get; set; }

        public void Set(Queues queues)
        {
            TransactionInfo = queues.TransactionInfo;
            TransactionExceptionInfo = queues.TransactionExceptionInfo;
            ReverseTransaction = queues.ReverseTransaction;
            Notifications = queues.Notifications;
            EndpointLogs = queues.EndpointLogs;
            ReverseInProgress = queues.ReverseInProgress;
            Ard = queues.Ard;
            ReverseJobs = queues.ReverseJobs;
        }
    }
}

public class JobConfiguration
{
    public MultiNode MultiNode { get; set; }
    public ArdReverse Ard { get; set; }
    public ReverseJobInfoConfig ReverseJobInfo { get; set; }
    public NotifConfiguration Notification { get; set; }
    public AsyncReqConfig AsyncReq { get; set; }
    public AsyncInquiryConfig AsyncInquiry { get; set; }
    public GroupPayment GroupPayment { get; set; }
    public Contradiction PayaContradiction { get; set; }
    public Contradiction SatnaContradiction { get; set; }
    public Contradiction IssueDocumentContradiction { get; set; }
    public Contradiction PodPayaTransferContradiction { get; set; }
    public Contradiction ReceiveInstallmentPodContradiction { get; set; }
    public Contradiction LoanSettlementContradiction { get; set; }
    public Contradiction IssueDocForPasargadToPodContradiction { get; set; }

    public void Set(JobConfiguration jobConfiguration)
    {
        MultiNode = jobConfiguration.MultiNode;
        Ard = jobConfiguration.Ard;
        ReverseJobInfo = jobConfiguration.ReverseJobInfo;
        Notification = jobConfiguration.Notification;
        AsyncReq = jobConfiguration.AsyncReq;
        AsyncInquiry = jobConfiguration.AsyncInquiry;
        GroupPayment = jobConfiguration.GroupPayment;
        PayaContradiction = jobConfiguration.PayaContradiction;
        SatnaContradiction = jobConfiguration.SatnaContradiction;
        IssueDocumentContradiction = jobConfiguration.IssueDocumentContradiction;
        PodPayaTransferContradiction = jobConfiguration.PodPayaTransferContradiction;
        ReceiveInstallmentPodContradiction = jobConfiguration.ReceiveInstallmentPodContradiction;
        LoanSettlementContradiction = jobConfiguration.LoanSettlementContradiction;
        IssueDocForPasargadToPodContradiction = jobConfiguration.IssueDocForPasargadToPodContradiction;
    }
}

public class Contradiction
{
    public bool Enabled { get; set; }
    private int _interval;
    public DateTime StartTime { get; set; }
    public int Interval
    {
        get => _interval * 1000;
        set => _interval = value;
    }

    public void Set(Contradiction contradiction)
    {
        Enabled = contradiction.Enabled;
        Interval = contradiction.Interval;
        StartTime = contradiction.StartTime;
    }
}

public class MultiNode
{
    private int _nodeActivationInterval;
    public int NodeActivationInterval
    {
        get => _nodeActivationInterval * 1000;
        set => _nodeActivationInterval = value;
    }

    private int _nodeHeartBeatInterval;
    public int NodeHeartBeatInterval
    {
        get => _nodeHeartBeatInterval * 1000;
        set => _nodeHeartBeatInterval = value;
    }

    public DateTime StartTime { get; set; }

    public void Set(MultiNode multiNode)
    {
        StartTime = multiNode.StartTime;
        NodeActivationInterval = multiNode.NodeActivationInterval;
        NodeHeartBeatInterval = multiNode.NodeHeartBeatInterval;
    }
}

public class ReverseJobInfoConfig
{
    public ReverseJobInfoConfig()
    {
        UnSuccessTrxRsCodesNeedReverse = new List<int>();
        NotValidTrxCode = new List<string>();
    }
    public int MaxTryCount { get; set; }
    public int MaxReversePerRunningJob { get; set; }
    public int NotSettedTrxCareTime { get; set; }
    public List<int> UnSuccessTrxRsCodesNeedReverse { get; set; }
    public int LastSuccessTrxKindStepPeriodDays { get; set; }
    public List<string> NotValidTrxCode { get; set; }
    public TrxReverseJobInfoConfig FillTrxCode { get; set; }
    public TrxReverseJobInfoConfig TrxCode { get; set; }
    public TrxReverseJobInfoConfig Ard { get; set; }
    public TrxReverseJobInfoConfig AssuranceEdit { get; set; }
    public TrxReverseJobInfoConfig Assurance { get; set; }
    public TrxReverseJobInfoConfig Bill { get; set; }
    public TrxReverseJobInfoConfig BlockDeposit { get; set; }
    public TrxReverseJobInfoConfig FullBlockDeposit { get; set; }
    public TrxReverseJobInfoConfig BlockAmountForSiagh { get; set; }
    public TrxReverseJobInfoConfig Charge { get; set; }
    public TrxReverseJobInfoConfig ChequeWithdraw { get; set; }
    public TrxReverseJobInfoConfig Installment { get; set; }
    public TrxReverseJobInfoConfig Issue { get; set; }
    public TrxReverseJobInfoConfig LoanSettlement { get; set; }
    public TrxReverseJobInfoConfig Paya { get; set; }
    public TrxReverseJobInfoConfig PayaFromBranch { get; set; }
    public TrxReverseJobInfoConfig PayaSatnaAsync { get; set; }
    public TrxReverseJobInfoConfig Satna { get; set; }
    public TrxReverseJobInfoConfig SatnaB2C { get; set; }
    public TrxReverseJobInfoConfig SatnaB2B { get; set; }
    public TrxReverseJobInfoConfig TransferCard { get; set; }
    public TrxReverseJobInfoConfig UnBlockDeposit { get; set; }
    public TrxReverseJobInfoConfig UnBlockAmountForSiagh { get; set; }
    public TrxReverseJobInfoConfig CyberCard { get; set; }
    public TrxReverseJobInfoConfig DirectTopupCharge { get; set; }
    public TrxReverseJobInfoConfig ReceivePodInstallment { get; set; }
    public TrxReverseJobInfoConfig CharityPayment { get; set; }
    public TrxReverseJobInfoConfig BcpTopup { get; set; }
    public TrxReverseJobInfoConfig IntegrationInstallmentPayment { get; set; }
    public TrxReverseJobInfoConfig Commission { get; set; }
    public TrxReverseJobInfoConfig InstallmentOffline { get; set; }
    public TrxReverseJobInfoConfig PodBlockAccount { get; set; }
    public TrxReverseJobInfoConfig PodUnblockCustomerAccount { get; set; }
    public TrxReverseJobInfoConfig BillPayment { get; set; }
    public TrxReverseJobInfoConfig ChargeCard { get; set; }
    public TrxReverseJobInfoConfig CashingCheque { get; set; }
    public TrxReverseJobInfoConfig OpeningLongTermDeposit { get; set; }
    public TrxReverseJobInfoConfig ScoreUsage { get; set; }
    public TrxReverseJobInfoConfig CurrencyExchangeRequestAndGetResponse { get; set; }
    public TrxReverseJobInfoConfig PodIssueDocument { get; set; }
    public TrxReverseJobInfoConfig Ipg { get; set; }
    public TrxReverseJobInfoConfig BlockDepositWithoutAmountPhoenix { get; set; }
    public TrxReverseJobInfoConfig BlockDepositAmountPhoenix { get; set; }
    public TrxReverseJobInfoConfig UnBlockDepositWithoutAmountPhoenix { get; set; }
    public TrxReverseJobInfoConfig UnBlockDepositAmountPhoenix { get; set; }
    public TrxReverseJobInfoConfig BlockDepositMortgageAmountPhoenix { get; set; }
    public TrxInquiryJobInfoConfig ShopTopUPChargeReverse { get; set; }
    public TrxReverseJobInfoConfig DepositUsage { get; set; }
    public TrxReverseJobInfoConfig UnBlockDepositMortgageAmountPhoenix { get; set; }
    public TrxReverseJobInfoConfig PodShaparakIssueDocument { get; set; }
    public TrxReverseJobInfoConfig CancelFullBlockDeposit { get; set; }
    public TrxReverseJobInfoConfig CompleteSettlement { get; set; }
    public TrxReverseJobInfoConfig PodTransferMoney { get; set; }

    public TrxReverseJobInfoConfig PodTransferMoneyV2 { get; set; }
    public TrxReverseJobInfoConfig CashOutCheque { get; set; }
    public TrxReverseJobInfoConfig CashInCheque { get; set; }
    public TrxReverseJobInfoConfig PayFacility { get; set; }
    public TrxReverseJobInfoConfig IssueInterestDocument { get; set; }

    public TrxReverseJobInfoConfig C2CReverse { get; set; }
    public TrxReverseJobInfoConfig B2CReverse { get; set; }
    public TrxReverseJobInfoConfig B2BReverse { get; set; }
    public TrxReverseJobInfoConfig UnBlockCredit { get; set; }
    public TrxReverseJobInfoConfig BlockCredit { get; set; }

    public bool Enabled { get; set; }
    private int _interval;
    public DateTime StartTime { get; set; }
    public int Interval
    {
        get => _interval * 1000;
        set => _interval = value;
    }
    public int IntervalCoefficient { get; set; }
    public int DatabaseAdditionalDelayTime { get; set; }
    public TrxReverseJobInfoConfig AchCancelPaya { get; set; }
    public int Timeout { get; set; } = 60_000;

    public void Set(ReverseJobInfoConfig reverseJobInfoConfig)
    {
        StartTime = reverseJobInfoConfig.StartTime;
        IntervalCoefficient = reverseJobInfoConfig.IntervalCoefficient;
        DatabaseAdditionalDelayTime = reverseJobInfoConfig.DatabaseAdditionalDelayTime;
        Enabled = reverseJobInfoConfig.Enabled;
        Interval = reverseJobInfoConfig.Interval;
        MaxTryCount = reverseJobInfoConfig.MaxTryCount;
        NotSettedTrxCareTime = reverseJobInfoConfig.NotSettedTrxCareTime;
        MaxReversePerRunningJob = reverseJobInfoConfig.MaxReversePerRunningJob;
        UnSuccessTrxRsCodesNeedReverse = reverseJobInfoConfig.UnSuccessTrxRsCodesNeedReverse;
        LastSuccessTrxKindStepPeriodDays = reverseJobInfoConfig.LastSuccessTrxKindStepPeriodDays;
        NotValidTrxCode = reverseJobInfoConfig.NotValidTrxCode;
        FillTrxCode = reverseJobInfoConfig.FillTrxCode;
        TrxCode = reverseJobInfoConfig.TrxCode;
        Ard = reverseJobInfoConfig.Ard;
        AssuranceEdit = reverseJobInfoConfig.AssuranceEdit;
        Assurance = reverseJobInfoConfig.Assurance;
        Bill = reverseJobInfoConfig.Bill;
        BlockDeposit = reverseJobInfoConfig.BlockDeposit;
        FullBlockDeposit = reverseJobInfoConfig.FullBlockDeposit;
        Charge = reverseJobInfoConfig.Charge;
        ChequeWithdraw = reverseJobInfoConfig.ChequeWithdraw;
        Installment = reverseJobInfoConfig.Installment;
        Issue = reverseJobInfoConfig.Issue;
        LoanSettlement = reverseJobInfoConfig.LoanSettlement;
        Paya = reverseJobInfoConfig.Paya;
        PayaFromBranch = reverseJobInfoConfig.PayaFromBranch;
        PayaSatnaAsync = reverseJobInfoConfig.PayaSatnaAsync;
        Satna = reverseJobInfoConfig.Satna;
        SatnaB2C = reverseJobInfoConfig.SatnaB2C;
        SatnaB2B = reverseJobInfoConfig.SatnaB2B;
        TransferCard = reverseJobInfoConfig.TransferCard;
        UnBlockDeposit = reverseJobInfoConfig.UnBlockDeposit;
        CyberCard = reverseJobInfoConfig.CyberCard;
        DirectTopupCharge = reverseJobInfoConfig.DirectTopupCharge;
        ReceivePodInstallment = reverseJobInfoConfig.ReceivePodInstallment;
        CharityPayment = reverseJobInfoConfig.CharityPayment;
        BcpTopup = reverseJobInfoConfig.BcpTopup;
        IntegrationInstallmentPayment = reverseJobInfoConfig.IntegrationInstallmentPayment;
        Commission = reverseJobInfoConfig.Commission;
        InstallmentOffline = reverseJobInfoConfig.InstallmentOffline;
        PodBlockAccount = reverseJobInfoConfig.PodBlockAccount;
        PodUnblockCustomerAccount = reverseJobInfoConfig.PodUnblockCustomerAccount;
        BillPayment = reverseJobInfoConfig.BillPayment;
        ChargeCard = reverseJobInfoConfig.ChargeCard;
        ScoreUsage = reverseJobInfoConfig.ScoreUsage;
        CurrencyExchangeRequestAndGetResponse = reverseJobInfoConfig.CurrencyExchangeRequestAndGetResponse;
        PodIssueDocument = reverseJobInfoConfig.PodIssueDocument;
        Ipg = reverseJobInfoConfig.Ipg;
        BlockDepositWithoutAmountPhoenix = reverseJobInfoConfig.BlockDepositWithoutAmountPhoenix;
        BlockDepositAmountPhoenix = reverseJobInfoConfig.BlockDepositAmountPhoenix;
        UnBlockDepositWithoutAmountPhoenix = reverseJobInfoConfig.UnBlockDepositWithoutAmountPhoenix;
        UnBlockDepositAmountPhoenix = reverseJobInfoConfig.UnBlockDepositAmountPhoenix;
        BlockDepositMortgageAmountPhoenix = reverseJobInfoConfig.BlockDepositMortgageAmountPhoenix;
        ShopTopUPChargeReverse = reverseJobInfoConfig.ShopTopUPChargeReverse;
        DepositUsage = reverseJobInfoConfig.DepositUsage;
        UnBlockDepositMortgageAmountPhoenix = reverseJobInfoConfig.UnBlockDepositMortgageAmountPhoenix;
        PodShaparakIssueDocument = reverseJobInfoConfig.PodShaparakIssueDocument;
        AchCancelPaya = reverseJobInfoConfig.AchCancelPaya;
        CashInCheque = reverseJobInfoConfig.CashInCheque;
        CancelFullBlockDeposit = reverseJobInfoConfig.CancelFullBlockDeposit;
        CompleteSettlement = reverseJobInfoConfig.CompleteSettlement;
        PodTransferMoney = reverseJobInfoConfig.PodTransferMoney;
        PodTransferMoneyV2 = reverseJobInfoConfig.PodTransferMoneyV2;
        CashOutCheque = reverseJobInfoConfig.CashOutCheque;
        PayFacility = reverseJobInfoConfig.PayFacility;
        IssueInterestDocument = reverseJobInfoConfig.IssueInterestDocument;
        Timeout = reverseJobInfoConfig.Timeout;
        BlockCredit = reverseJobInfoConfig.BlockCredit;
        UnBlockCredit = reverseJobInfoConfig.UnBlockCredit;
        C2CReverse = reverseJobInfoConfig.C2CReverse;
        B2BReverse = reverseJobInfoConfig.B2BReverse;
        B2CReverse = reverseJobInfoConfig.B2CReverse;
    }
}

public class ArdReverse
{
    public bool Enabled { get; set; }

    private int _interval;

    public DateTime StartTime { get; set; }
    public int Interval
    {
        get => _interval * 1000;
        set => _interval = value;
    }
    public int IntervalCoefficient { get; set; }
    public int DatabaseAdditionalDelayTime { get; set; }

    public TimeSpan TransactionTimeout { get; set; }
    public int MaximumCareTime { get; set; } //hour

    public int ConditionalReverseDelayTime { get; set; }
}
public class GroupPayment
{
    public bool Enabled { get; set; }

    private int _interval;

    public DateTime StartTime { get; set; }
    public int Interval
    {
        get => _interval * 1000;
        set => _interval = value;
    }
    public int MaxTryCount { get; set; }
    public TimeSpan MaxJobDurationTime { get; set; }

    //localPath 
    public string DestinationPath { get; set; }
    public string DatabaseAddress { get; set; }
    public int ConnectionTimeOut { get; set; }
    public int ExecuteQueryMaxRetryCount { get; set; }
    public bool UseSingletonConnection { get; set; }
    public string PersonnelCode { get; set; }
    public string IpAddress { get; set; }
    public BulkInsertConfigurations BulkInsertConfigurations { get; set; }
    public List<int> StandardProccessFailedCodes { get; set; }
    //public string SqlLoaderUser { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public string SftpUrl { get; set; }
    public string BankList { get; set; }
    public string BankName { get; set; }
    public int SftpPort { get; set; } = 22;
}
public class BulkInsertConfigurations
{
    public int WaitTime { get; set; }
    public bool CreateNoWindow { get; set; }
    public bool UseShellExecute { get; set; }
    public bool RedirectStandardError { get; set; }
    public bool RedirectStandardOutput { get; set; }
}
public class EsbConfiguration
{
    public string SymmetricKey { get; set; }
    public int TimeOut { get; set; }
    public string BillChargeReverseUrl { get; set; }
    public string ChargingReverseUrl { get; set; }
    public string CyberCardReverseUrl { get; set; }
    public string TashilatInstallmentPaymentCardUrl { get; set; }
    public string ApiKey { get; set; }
    public string TransferCardReverseUrl { get; set; }
    public string BillPaymentReverseUrl { get; set; }
    public string HubTransferVerifyAcquirerUrl { get; set; }
    public string IntegrationInstallmentPaymentReverseUrl { get; set; }
    public string KowsarInstallmentPaymentUrl { get; set; }
    public string GhavaminInstallmentPaymentUrl { get; set; }
    public string PodBlockAccountReverseUrl { get; set; }
    public string PodUnblockCustomerAccountReverseUrl { get; set; }
    public string ChargeCardPaymentReverseUrl { get; set; }
    public string FinalizePromissoryUrl { get; set; }
    public string PaymentAndIssueThirdPartyInsuranceUrl { get; set; }
    public string ChakadActivationUrl { get; set; }
    public string ChakadChequeIssueUrl { get; set; }
    public string DechargeWalletActivationUrl { get; set; }
    public string PurchaseWalletActivationUrl { get; set; }
    public string TransferWalletUrl { get; set; }
    public string PodIssueDocumentReverseUrl { get; set; }
    public string IpgReverseUrl { get; set; }
    public string ShopTopUPChargeReverseUrl { get; set; }
    public string PromissoryFinalizeV3Url { get; set; }
    public string PodShaparakIssueDocumentReverseUrl { get; set; }
    public string HovitaPromissoryFinalizeV3Url { get; set; }
    public string ChakadChequeIssuePodUrl { get; set; }
    public string ChakadChequeIssueCgwUrl { get; set; }
    public bool CheckIsNewPaya { get; set; } = true;
    public string CompleteSettlementReverseUrl { get; set; }
    public string PodTransferMoneyReverseUrl { get; set; }
    public string PodTransferMoneyV2ReverseUrl { get; set; }
    public string CashOutChequeReverseUrl { get; set; }
    public string CashInChequeReverseUrl { get; set; }
    public string PayFacilityReverseUrl { get; set; }
    public string IssueInterestDocumentReverseUrl { get; set; }
    public string PrivateKey { get; set; }
    public string PayaUrl { get; set; }
    public string SamsoniteReverseUrl { get; set; }
    public string UnBlockCreditReverseUrl { get; set; }
    public string BlockCreditReverseUrl { get; set; }

    public void Set(EsbConfiguration esbConfiguration)
    {
        SymmetricKey = esbConfiguration.SymmetricKey;
        TimeOut = esbConfiguration.TimeOut;
        BillChargeReverseUrl = esbConfiguration.BillChargeReverseUrl;
        ChargingReverseUrl = esbConfiguration.ChargingReverseUrl;
        CyberCardReverseUrl = esbConfiguration.CyberCardReverseUrl;
        TashilatInstallmentPaymentCardUrl = esbConfiguration.TashilatInstallmentPaymentCardUrl;
        ApiKey = esbConfiguration.ApiKey;
        TransferCardReverseUrl = esbConfiguration.TransferCardReverseUrl;
        BillPaymentReverseUrl = esbConfiguration.BillPaymentReverseUrl;
        HubTransferVerifyAcquirerUrl = esbConfiguration.HubTransferVerifyAcquirerUrl;
        IntegrationInstallmentPaymentReverseUrl = esbConfiguration.IntegrationInstallmentPaymentReverseUrl;
        KowsarInstallmentPaymentUrl = esbConfiguration.KowsarInstallmentPaymentUrl;
        GhavaminInstallmentPaymentUrl = esbConfiguration.GhavaminInstallmentPaymentUrl;
        PodBlockAccountReverseUrl = esbConfiguration.PodBlockAccountReverseUrl;
        PodUnblockCustomerAccountReverseUrl = esbConfiguration.PodUnblockCustomerAccountReverseUrl;
        ChargeCardPaymentReverseUrl = esbConfiguration.ChargeCardPaymentReverseUrl;
        FinalizePromissoryUrl = esbConfiguration.FinalizePromissoryUrl;
        PaymentAndIssueThirdPartyInsuranceUrl = esbConfiguration.PaymentAndIssueThirdPartyInsuranceUrl;
        ChakadActivationUrl = esbConfiguration.ChakadActivationUrl;
        ChakadChequeIssueUrl = esbConfiguration.ChakadChequeIssueUrl;
        DechargeWalletActivationUrl = esbConfiguration.DechargeWalletActivationUrl;
        PurchaseWalletActivationUrl = esbConfiguration.PurchaseWalletActivationUrl;
        TransferWalletUrl = esbConfiguration.TransferWalletUrl;
        PodIssueDocumentReverseUrl = esbConfiguration.PodIssueDocumentReverseUrl;
        IpgReverseUrl = esbConfiguration.IpgReverseUrl;
        ShopTopUPChargeReverseUrl = esbConfiguration.ShopTopUPChargeReverseUrl;
        PromissoryFinalizeV3Url = esbConfiguration.PromissoryFinalizeV3Url;
        PodShaparakIssueDocumentReverseUrl = esbConfiguration.PodShaparakIssueDocumentReverseUrl;
        HovitaPromissoryFinalizeV3Url = esbConfiguration.HovitaPromissoryFinalizeV3Url;
        ChakadChequeIssuePodUrl = esbConfiguration.ChakadChequeIssuePodUrl;
        ChakadChequeIssueCgwUrl = esbConfiguration.ChakadChequeIssueCgwUrl;
        CheckIsNewPaya = esbConfiguration.CheckIsNewPaya;
        CompleteSettlementReverseUrl = esbConfiguration.CompleteSettlementReverseUrl;
        PodTransferMoneyReverseUrl = esbConfiguration.PodTransferMoneyReverseUrl;
        PodTransferMoneyV2ReverseUrl = esbConfiguration.PodTransferMoneyV2ReverseUrl;
        CashOutChequeReverseUrl = esbConfiguration.CashOutChequeReverseUrl;
        PayFacilityReverseUrl = esbConfiguration.PayFacilityReverseUrl;
        CashInChequeReverseUrl = esbConfiguration.CashInChequeReverseUrl;
        IssueInterestDocumentReverseUrl = esbConfiguration.IssueInterestDocumentReverseUrl;
        PrivateKey = esbConfiguration.PrivateKey;
        PayaUrl = esbConfiguration.PayaUrl;
        SamsoniteReverseUrl = esbConfiguration.SamsoniteReverseUrl;
        UnBlockCreditReverseUrl = esbConfiguration.UnBlockCreditReverseUrl;
        BlockCreditReverseUrl = esbConfiguration.BlockCreditReverseUrl;
    }
}

public class NotifConfiguration
{
    public bool Enabled { get; set; }
    private int _interval;

    public DateTime StartTime { get; set; }
    public int Interval
    {
        get => _interval * 1000;
        set => _interval = value;
    }
    public int IntervalCoefficient { get; set; }
    public int DatabaseAdditionalDelayTime { get; set; }

    public int MaxTryCount { get; set; }
    public int MaxNotifPerRunningJob { get; set; }
    public NotificationFinalizePromissoryConfiguration FinalizePromissory { get; set; }
    public NotificationJobConfig VerifyPayaNotification { get; set; }
    public NotificationJobConfig VerifyAchPayaNotification { get; set; }
    public NotificationJobConfig VerifySatnaNotification { get; set; }
    public NotificationJobConfig PaymentAndIssueInsuranceNotification { get; set; }
    public NotificationJobConfig IranNaraChequebookInfoNotification { get; set; }
    public ChakadConfiguration ChakadNotification { get; set; }
    public WalletConfiguration WalletNotification { get; set; }
    public ChequeIssueWithCoreRegisterConfiguration ChequeIssueWithCoreRegisterNotification { get; set; }
    public NotificationPromissoryFinalizeConfiguration PromissoryFinalizeV3 { get; set; }
    public NotificationHovitaPromissoryFinalizeV3Configuration HovitaPromissoryFinalizeV3 { get; set; }
    public NotificationJobConfig ReceiveInstallmentOfflineNotification { get; set; }
    public NotificationJobConfig OpenIncapableDepositNotification { get; set; }

    public int MaxNotifDurationTime { get; set; }

}

public class NotificationJobConfig
{
    public List<string> SuccessRsCodes { get; set; }
    public List<string> WatingRsCodes { get; set; }
    public List<string> FailedRsCodes { get; set; }
    public int RetryCount { get; set; }
    public int RetryTime { get; set; }
    public int DelayTime { get; set; }
}

public class AsyncReqConfig
{
    public bool Enabled { get; set; }
    private int _interval;

    public DateTime StartTime { get; set; }
    public int Interval
    {
        get => _interval * 1000;
        set => _interval = value;
    }
    public int IntervalCoefficient { get; set; }
    public int MaxTransactionsPerJob { get; set; } = 10;
    public int CareTime { get; set; } = 120;
    public int CareDate { get; set; } = 30;
    public int AsyncCareDate { get; set; } = 30;
    public bool EnableAsyncNotif { get; set; } = false;
}

public class AsyncInquiryConfig
{
    public bool Enabled { get; set; }
    private int _interval;

    public DateTime StartTime { get; set; }
    public int Interval
    {
        get => _interval * 1000;
        set => _interval = value;
    }
    public int IntervalCoefficient { get; set; }
    public int FetchDbInquiryRows { get; set; }
    public int FetchDbInquiryDetailRows { get; set; }
    public string SftpIp { get; set; }
    public int SftpPort { get; set; }
    public string SftpUsername { get; set; }
    public string SftpPassword { get; set; }
    public string SftpFilesPath { get; set; }
    public int BatchCountSaving { get; set; }

}


public class BtmConfiguration
{
    public bool UseHttpRequestQueue { get; set; }
    public int RequestTimeout { get; set; }
    public bool AutomaticDecompression { get; set; }
    public string UseTransactionStoryRsCodeFromDate { get; set; }
    public int TransactionLockTime { get; set; }
    public bool IssueReverseByTrxCode { get; set; }
    public bool AssuranceReverseByTrxCode { get; set; }
    public bool InstallmentReverseByTrxCode { get; set; }
    public bool LoanSettlementReverseByTrxCode { get; set; }
    public int NotifCareTime { get; set; }
    public int ExistsTrxIdDelayShowResult { get; set; }
    public DateTime? TrxArchiveDateTime { get; set; }
    public DateTime? ReverseByOldVersionDateTime { get; set; }
    public int ReverseInprogressTrxDelay { get; set; } // milisec
    public bool CurrencyExchangeRequestAndGetResponseReverseByTrxCode { get; set; }
    public bool EnableTransactionTracker { get; set; }

    public void Set(BtmConfiguration btmConfiguration)
    {
        UseHttpRequestQueue = btmConfiguration.UseHttpRequestQueue;
        RequestTimeout = btmConfiguration.RequestTimeout;
        AutomaticDecompression = btmConfiguration.AutomaticDecompression;
        UseTransactionStoryRsCodeFromDate = btmConfiguration.UseTransactionStoryRsCodeFromDate;
        TransactionLockTime = btmConfiguration.TransactionLockTime;
        IssueReverseByTrxCode = btmConfiguration.IssueReverseByTrxCode;
        AssuranceReverseByTrxCode = btmConfiguration.AssuranceReverseByTrxCode;
        InstallmentReverseByTrxCode = btmConfiguration.InstallmentReverseByTrxCode;
        LoanSettlementReverseByTrxCode = btmConfiguration.LoanSettlementReverseByTrxCode;
        NotifCareTime = btmConfiguration.NotifCareTime;
        ExistsTrxIdDelayShowResult = btmConfiguration.ExistsTrxIdDelayShowResult;
        TrxArchiveDateTime = btmConfiguration.TrxArchiveDateTime;
        ReverseByOldVersionDateTime = btmConfiguration.ReverseByOldVersionDateTime;
        ReverseInprogressTrxDelay = btmConfiguration.ReverseInprogressTrxDelay;
        CurrencyExchangeRequestAndGetResponseReverseByTrxCode = btmConfiguration.CurrencyExchangeRequestAndGetResponseReverseByTrxCode;
        EnableTransactionTracker = btmConfiguration.EnableTransactionTracker;
    }
}

public class TransactionConfiguration
{
    public bool Enabled { get; set; }
    public int ConcurrentConsumers { get; set; }
    public int AcknowledgementMode { get; set; }
    public string ListenQueueName { get; set; }
    public int ExceptionMaxTryCount { get; set; }
    public int ExceptionTryDelay { get; set; }
    public bool SendAckBeforeProcess { get; set; }
    public int MaxIncomingRequestCount { get; set; }
    public int MaxIncomingRequestCheckingInterval { get; set; }

}

public class ReverseInProgressConfiguration
{
    public bool Enabled { get; set; }
    public int ConcurrentConsumers { get; set; }
    public int AcknowledgementMode { get; set; }
    public string ListenQueueName { get; set; }
    public int ExceptionMaxTryCount { get; set; }
    public int ExceptionTryDelay { get; set; }
    public bool SendAckBeforeProcess { get; set; }
    public int MaxIncomingRequestCount { get; set; }
    public int MaxIncomingRequestCheckingInterval { get; set; }

}

public class TransactionExceptionConfiguration
{
    public bool Enabled { get; set; }
    public int ConcurrentConsumers { get; set; }
    public int AcknowledgementMode { get; set; }
    public string ListenQueueName { get; set; }
    public bool SendAckBeforeProcess { get; set; }
    public int MaxIncomingRequestCount { get; set; }
    public int MaxIncomingRequestCheckingInterval { get; set; }

}

public class ReverseTransactionConfiguration
{
    public bool Enabled { get; set; }
    public int ConcurrentConsumers { get; set; }
    public int AcknowledgementMode { get; set; }
    public string ListenQueueName { get; set; }

}

public class NotificationQueueConfiguration
{
    public bool Enabled { get; set; }
    public int ConcurrentConsumers { get; set; }
    public int AcknowledgementMode { get; set; }
    public string ListenQueueName { get; set; }
    public int ExceptionMaxTryCount { get; set; }
    public int ExceptionTryDelay { get; set; }
    public bool SendAckBeforeProcess { get; set; }
    public int MaxIncomingRequestCount { get; set; }
    public int MaxIncomingRequestCheckingInterval { get; set; }

}

public class NotificationFinalizePromissoryConfiguration
{
    public string[] RetryRsCodes { get; set; }
    public int RetryCount { get; set; }

}

public class ChakadConfiguration
{
    public string[] RetryRsCodes { get; set; }
    public int RetryCount { get; set; }
}

public class WalletConfiguration
{
    public string[] RetryRsCodes { get; set; }
    public int RetryCount { get; set; }
}

public class ChequeIssueWithCoreRegisterConfiguration
{
    public string[] SuccessRsCodes { get; set; }
    public int RetryCount { get; set; }
}

public class NotificationPromissoryFinalizeConfiguration
{
    public string[] RetryRsCodes { get; set; }
    public int RetryCount { get; set; }
}

public class NotificationHovitaPromissoryFinalizeV3Configuration
{
    public string[] RetryRsCodes { get; set; }
    public int RetryCount { get; set; }
}



public class ArdQueueConfiguration
{
    public bool Enabled { get; set; }
    public int ConcurrentConsumers { get; set; }
    public int AcknowledgementMode { get; set; }
    public string ListenQueueName { get; set; }
    public int ExceptionMaxTryCount { get; set; }
    public int ExceptionTryDelay { get; set; }
    public bool SendAckBeforeProcess { get; set; }
    public int MaxIncomingRequestCount { get; set; }
    public int MaxIncomingRequestCheckingInterval { get; set; }

}
public class ReverseJobQueueConfiguration
{
    public bool Enabled { get; set; }
    public int ConcurrentConsumers { get; set; }
    public int AcknowledgementMode { get; set; }
    public string ListenQueueName { get; set; }
    public int ExceptionMaxTryCount { get; set; }
    public int ExceptionTryDelay { get; set; }
    public bool SendAckBeforeProcess { get; set; }
    public int MaxIncomingRequestCount { get; set; }
    public int MaxIncomingRequestCheckingInterval { get; set; }

}

public class EndpointLogsQueueConfiguration
{
    public int ConcurrentConsumers { get; set; }
    public int AcknowledgementMode { get; set; }
    public string ListenQueueName { get; set; }
    public bool Enabled { get; set; }
    public int ReConnectionDelay { get; set; }
    public int PersistCount { get; set; }
    public int WaitForReciveMessage { get; set; }
    public int MaxTime { get; set; }
    public bool UseConnectionPool { get; set; }
}




public class TrxReverseJobInfoConfig
{
    public TrxReverseJobInfoConfig()
    {
        SuccessRsCodes = new List<string>();
        WaitingSkipRsCodes = new List<string>();
    }
    public List<string> SuccessRsCodes { get; set; }
    public List<string> WaitingSkipRsCodes { get; set; }
    public int SkipTime { get; set; }
}


public class TrxInquiryJobInfoConfig
{
    public TrxInquiryJobInfoConfig()
    {
        SuccessRsCodes = new List<string>();
        FailedRsCodes = new List<string>();
        UnSuccessTrxRsCodesNeedReverse = new List<int>();
    }
    public List<string> SuccessRsCodes { get; set; }
    public List<string> FailedRsCodes { get; set; }
    public List<int> UnSuccessTrxRsCodesNeedReverse { get; set; }
}

public class SimulatorConfiguration
{
    public string ESBApiKey { get; set; }
    public bool UseSimulator { get; set; }
    public string SimulatorUrl { get; set; }

    public void Set(SimulatorConfiguration simulatorConfiguration)
    {
        ESBApiKey = simulatorConfiguration.ESBApiKey;
        UseSimulator = simulatorConfiguration.UseSimulator;
        SimulatorUrl = simulatorConfiguration.SimulatorUrl;
    }
}


public class ExternalQueueConfig
{
    public ExternalQueueConfiguration BtmSendToDcReversePaya { get; set; } = new ExternalQueueConfiguration();
    public ExternalQueueConfiguration BtmSendToDcVerifyPaya { get; set; } = new ExternalQueueConfiguration();
    public ExternalQueueConfiguration BtmSendToSatnaVerify { get; set; } = new ExternalQueueConfiguration();
    public ExternalQueueConfiguration BtmSendToSatnaReverse { get; set; } = new ExternalQueueConfiguration();

    public void Set(ExternalQueueConfig externalQueue)
    {
        BtmSendToDcReversePaya = externalQueue.BtmSendToDcReversePaya;
        BtmSendToDcVerifyPaya = externalQueue.BtmSendToDcVerifyPaya;
        BtmSendToSatnaReverse = externalQueue.BtmSendToSatnaReverse;
        BtmSendToSatnaVerify = externalQueue.BtmSendToSatnaVerify; 
    }
}

public class ExternalQueueConfiguration
{
    public string QueueUri { get; set; }
    public string RequestQueue { get; set; }
    public string ResponseQueue { get; set; }
    public int ConsumerCount { get; set; }
    public int TimeOut { get; set; }
    public string QueueUserName { get; set; }
    public string QueuePassWord { get; set; }
}

