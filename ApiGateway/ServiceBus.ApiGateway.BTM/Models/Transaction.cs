using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class Transaction:BaseModel
    {
        [Key]
        public string TransactionId { get; set; }
        public int ClientId { get; set; }                
        public virtual List<ArdTransaction> ArdTransactions { get; set; }
        public virtual List<IssueTransaction> IssueTransactions { get; set; }
        public virtual List<AssuranceTransaction> AssuranceTransactions { get; set; }
        public virtual List<BillChargeTransaction> BillChargeTransactions { get; set; }
        public virtual List<ChargingTransaction> ChargingTransactions { get; set; }
        public virtual List<PayaTransaction> PayaTransactions { get; set; }
        public virtual List<SatnaTransaction> SatnaTransactions { get; set; }
        public virtual List<ChequeWithrawTransaction> ChequeWithrawTransactions { get; set; }
        public virtual List<AssuranceEditTransaction> AssuranceEditTransactions { get; set; }               
        public virtual List<InstallmentPaymentTransaction> InstallmentPaymentTransactions { get; set; }
        public virtual List<ReverseJobInfo> ReverseJobInfos { get; set; }
        public virtual List<TransferCardTransaction> TransferCardTransactions { get; set; }
        public virtual List<IssueSecondaryCard> IssueSecondaryCardTransactions { get; set; }
        public virtual List<DepositStateChangesTransaction> DepositStateChangesTransactions { get; set; }
        public virtual List<DirectChargingTransaction> DirectChargingTransactions { get; set; }
        public virtual List<CyberCardTransaction> CyberCardTransactions { get; set; }
        public virtual List<PolPaymentOrderTransaction> PolPaymentOrderTransactions { get; set; }

        public bool SkipFailedReverse { get; set; }
        public bool Irreversible { get; set; }
        public Nullable<DateTime> PaymentTimeout { get; set; }
        public Nullable<DateTime> RequestDateTime { get; set; }//Req Time in Diagnostic Middlware
        public Nullable<int> ModuleId { get; set; }
        public Nullable<int> ModuleApiId { get; set; }
        public string EsbRequestZone { get; set; }
        public string EsbResponseTimes { get; set; }
        public string ProxyResponseTimes { get; set; }
        public string RequestUrl { get; set; }
        public string RequestId { get; set; }
        public string RequestBody { get; set; }
        public string ResponseBody { get; set; }
        public Nullable<int> EsbResponseRsCode { get; set; }// Esb Final Client RsCode
        public Nullable<TransactionState> State { get; set; }
        public Nullable<DateTime> UpdatedDateTime { get; set; }//Req Time After Listen by Queue
        public string TransactionKindStep { get; set; }
        public string TransactionKindReversed { get; set; }
        public string ReversedObject { get; set; }
        public int ReusedCount { get; set; }
    }
}
