using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs
{
    public class ContradictionOption
    {
        public int MaxPeriodDay { get; set; }
        public int TakeCount { get; set; } = 100;
        public int StartTime { get; set; }
        public string InquiryCoreUrl { get; set; }
        public string InquiryCardTransferFromIpgUrl { get; set; }
        public string InquiryCardTransferFromEsbUrl { get; set; }
        public int InsertCareDate { get; set; } = 1;

        public string ApiKey { get; set; }
        public PayaConfig PayaConfig { get; set; } = new PayaConfig();
        public SatnaConfig SatnaConfig { get; set; } = new SatnaConfig();
        public IssueDocumentConfig IssueDocumentConfig { get; set; } = new IssueDocumentConfig();
        public SiaghConfig SiaghConfig { get; set; } = new SiaghConfig();
        public CardTransferConfig CardTransferConfig { get; set; } = new CardTransferConfig();
        public PodPayaTransferConfig PodPayaTransferConfig { get; set; } = new PodPayaTransferConfig();
        public ReceiveInstallmentPodConfig ReceiveInstallmentPodConfig { get; set; } = new ReceiveInstallmentPodConfig();
        public LoanSettlementConfig LoanSettlementConfig { get; set; } = new LoanSettlementConfig();
        public Elastic Elastic { get; set; } = new Elastic();
        public IssueDocForPasargadToPodConfig IssueDocForPasargadToPodConfig { get; set; } = new IssueDocForPasargadToPodConfig();


        public void Set(ContradictionOption contradictionOption)
        {
            MaxPeriodDay = contradictionOption.MaxPeriodDay;
            StartTime = contradictionOption.StartTime;
            InquiryCoreUrl = contradictionOption?.InquiryCoreUrl;
            InquiryCardTransferFromIpgUrl = contradictionOption.InquiryCardTransferFromIpgUrl;
            InquiryCardTransferFromEsbUrl = contradictionOption.InquiryCardTransferFromEsbUrl;
            ApiKey = contradictionOption?.ApiKey;
            PayaConfig = contradictionOption?.PayaConfig;
            SatnaConfig = contradictionOption.SatnaConfig;
            IssueDocumentConfig = contradictionOption?.IssueDocumentConfig;
            SiaghConfig = contradictionOption.SiaghConfig;
            CardTransferConfig = contradictionOption.CardTransferConfig;
            PodPayaTransferConfig = contradictionOption.PodPayaTransferConfig;
            ReceiveInstallmentPodConfig = contradictionOption.ReceiveInstallmentPodConfig;
            LoanSettlementConfig = contradictionOption.LoanSettlementConfig;
            Elastic = contradictionOption.Elastic;
            IssueDocForPasargadToPodConfig = contradictionOption.IssueDocForPasargadToPodConfig;
            InsertCareDate = contradictionOption.InsertCareDate;
        }
    }

    public class CardTransferConfig
    {
        public Dmz Dmz { get; set; } = new Dmz();
        public Mz Mz { get; set; } = new Mz();
        public List<string> SuccessInquiryStates { get; set; } = new List<string>();
        public List<string> IssuerBins { get; set; }

        public string CLientId { get; set; }
        public string PrivateKey { get; set; }

    }

    public class PayaConfig
    {
        public Dmz Dmz { get; set; } = new Dmz();
        public Mz Mz { get; set; } = new Mz();
        public List<string> SuccessInquiryStates { get; set; } = new List<string>();
        public int SkipNotFoundTrx { get; set; } = 30;
    }

    public class SatnaConfig
    {
        public Dmz Dmz { get; set; } = new Dmz();
        public Mz Mz { get; set; } = new Mz();
        public List<string> SuccessInquiryStates { get; set; } = new List<string>();
    }

    public class IssueDocumentConfig
    {
        public Dmz Dmz { get; set; } = new Dmz();
        public Mz Mz { get; set; } = new Mz();
    }
    public class IssueDocForPasargadToPodConfig
    {
        public Dmz Dmz { get; set; } = new Dmz();
        public Mz Mz { get; set; } = new Mz();

        public string AcceptVersion { get; set; }

        public string EsbPodTransferListUrl { get; set; }

        public string TransferListDoneStatus { get; set; }

        public string TransferListReverseStatus { get; set; }

        public int LatestTransactionDuration { get; set; }

        public int SkipUpdateTimeTransaction { get; set; }

        public string EsbInquiryLightDocumentUrl { get; set; }

        public List<long> IssueDocumnetUnSuccessCode { get; set; }

        public List<long> IssueDocumentSuccessCode { get; set; }

        public List<long> PodTransferMoneyUnSuccessCode { get; set; }

        public List<long> PodTransferMoneySuccessCode { get; set; }
  
    }
    public class LoanSettlementConfig
    {
        public Dmz Dmz { get; set; } = new Dmz();
        public Mz Mz { get; set; } = new Mz();
    }

    public class SiaghConfig
    {
        public Dmz Dmz { get; set; } = new Dmz();
        public Mz Mz { get; set; } = new Mz();
    }

    public class PodPayaTransferConfig
    {
        public string AcceptVersion { get; set; }

        public string EsbPodTransferListUrl { get; set; }

        public string TransferListDoneStatus { get; set; }

        public string TransferListReverseStatus { get; set; }

        public string TransferListRejectedStatus { get; set; }

        public int LatestTransactionDuration { get; set; }

        public long TransferListSuccessErrorCode { get; set; }

        public long TransferListNotFoundErrorCode { get; set; }

        public long TransferListReverseErrorCode { get; set; }

        public long TransferListRejectedErrorCode { get; set; }

        public int SkipUpdateTimeTransaction { get; set; }

        public Dmz Dmz { get; set; } = new Dmz();

        public Mz Mz { get; set; } = new Mz();
    }

    public class ZoneConfig
    {
        public List<int> ModuleApiIds { get; set; } = new List<int>();
    }

    public class Dmz : ZoneConfig
    {
        public List<int> ModuleApiGetCardInfo { get; set; } = new List<int>();
        public List<int> ModuleApiPayOrder { get; set; } = new List<int>();

    }
    public class Mz : ZoneConfig
    {
        public List<int> ModuleApiGetCardInfo { get; set; } = new List<int>();
        public List<int> ModuleApiPayOrder { get; set; } = new List<int>();

    }

    public class ReceiveInstallmentPodConfig
    {
        public string AcceptVersion { get; set; }

        public string EsbGetTransactionCodeFromTransactionIdUrl { get; set; }

        public int LatestTransactionDuration { get; set; }

        public int SkipUpdateTimeTransaction { get; set; }

        public List<int> FailedRsCodes { get; set; } = new List<int>();

        public Dmz Dmz { get; set; } = new Dmz();

        public Mz Mz { get; set; } = new Mz();
    }

    public class Elastic
    {
        public bool Enable { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string IndexName { get; set; }
        public string Uri { get; set; }
    }
}