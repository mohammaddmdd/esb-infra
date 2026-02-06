using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Configs
{
    public class Options
    {
        public CoreConfiguration Core { get; set; }
        public CmsConfiguration Cms { get; set; }
        public QueueConfiguration QueueConfiguration { get; set; }
        public JobConfiguration Job { get; set; }
        public EsbConfiguration Esb { get; set; }
        public BtmConfiguration Btm { get; set; }
    }

    public class CmsConfiguration
    {
        public string Url { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class CoreConfiguration
    {
        public string Url { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string IP { get; set; }
        public string CurrentBranch { get; set; }
    }
    public class JobConfiguration
    {
        public ArdReverse Ard { get; set; }
        public ReverseJobInfoConfig ReverseJobInfo { get; set; }
        public NotifConfiguration Notification { get; set; }
        public TransactionConfiguration TransactionInfo { get; set; }
        public TransactionExceptionConfiguration TransactionExceptionInfo { get; set; }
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
        public List<string> NotValidTrxCode { get; set; }
        public TrxReverseJobInfoConfig FillTrxCode { get; set; }
        public TrxReverseJobInfoConfig TrxCode { get; set; }
        public TrxReverseJobInfoConfig Ard { get; set; }
        public TrxReverseJobInfoConfig AssuranceEdit { get; set; }
        public TrxReverseJobInfoConfig Assurance { get; set; }
        public TrxReverseJobInfoConfig Bill { get; set; }
        public TrxReverseJobInfoConfig BlockDeposit { get; set; }
        public TrxReverseJobInfoConfig Charge { get; set; }
        public TrxReverseJobInfoConfig ChequeWithdraw { get; set; }
        public TrxReverseJobInfoConfig Installment { get; set; }
        public TrxReverseJobInfoConfig Issue { get; set; }
        public TrxReverseJobInfoConfig LoanSettlement { get; set; }
        public TrxReverseJobInfoConfig Paya { get; set; }
        public TrxReverseJobInfoConfig Satna { get; set; }
        public TrxReverseJobInfoConfig TransferCard { get; set; }
        public TrxReverseJobInfoConfig UnBlockDeposit { get; set; }
        public TrxReverseJobInfoConfig CyberCard { get; set; }
        public TrxReverseJobInfoConfig DirectTopupCharge { get; set; }
        public TrxReverseJobInfoConfig ReceivePodInstallment { get; set; }
        public TrxReverseJobInfoConfig CharityPayment { get; set; }
        public TrxReverseJobInfoConfig BcpTopup { get; set; }
        public TrxReverseJobInfoConfig IntegrationInstallmentPayment { get; set; }


        public bool Enabled { get; set; }
        private int _interval;

        public DateTime StartTime { get; set; }
        public int Interval {
            get => _interval * 1000;
            set => _interval = value;
        }
    }

    public class ArdReverse
    {
        public bool Enabled { get; set; }

        private int _interval;

        public DateTime StartTime { get; set; }
        public int Interval {
            get => _interval * 1000;
            set => _interval = value;
        }
        public TimeSpan TransactionTimeout { get; set; }
        public int MaximumCareTime { get; set; } //hour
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
        public string HubTransferVerifyAcquirerUrl { get; set; }
        public string IntegrationInstallmentPaymentReverseUrl { get; set; }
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
        public int MaxTryCount { get; set; }
        public int MaxNotifPerRunningJob { get; set; }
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
        public DateTime? TrxArchiveDateTime { get;set; }
        public DateTime? ReverseByOldVersionDateTime { get;set; }
    }

    public class TransactionConfiguration
    {
        public bool Enabled { get; set; }
        public int ConcurrentConsumers { get; set; }
        public int AcknowledgementMode { get; set; }
        public string ListenQueueName { get; set; }
        public int ExceptionMaxTryCount { get; set; }
        public long ExceptionTryDelay { get; set; }
    }

    public class TransactionExceptionConfiguration
    {
        public bool Enabled { get; set; }
        public int ConcurrentConsumers { get; set; }
        public int AcknowledgementMode { get; set; }
        public string ListenQueueName { get; set; }
    }

    public class TrxReverseJobInfoConfig
    {
        public TrxReverseJobInfoConfig()
        {
            SuccessRsCodes=new List<string>();
            WaitingSkipRsCodes = new List<string>();
        }
        public List<string> SuccessRsCodes { get; set; }
        public List<string> WaitingSkipRsCodes { get; set; }
        public int SkipTime { get; set; }
    }

}
