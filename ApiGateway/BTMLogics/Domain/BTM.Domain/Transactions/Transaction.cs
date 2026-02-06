using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using BTM.Domain.ArdPayments.Entities;
using BTM.Domain.AssuranceTransactions;
using BTM.Domain.BillChargeTransactions;
using BTM.Domain.ChargingTransactions;
using BTM.Domain.CyberCardTransactions;
using BTM.Domain.DepositStateChangesTransactions;
using BTM.Domain.DirectChargingTransactions;
using BTM.Domain.IssueSecondaryCards;
using BTM.Domain.PayaTransactions;
using BTM.Domain.PayaSatnaAsyncTransactions;
using BTM.Domain.PolPaymentOrderTransactions;
using BTM.Domain.CommissionTransactions;
using BTM.Domain.SatnaB2BTransactions;
using BTM.Domain.FileTransactions;
using BTM.Domain.PaymentAndIssueThirdPartyInsuranceTransactions;
using BTM.Domain.SatnaB2CTransactions;
using BTM.Domain.SatnaTransactions;
using BTM.Domain.Transactions.Exceptions;
using BTM.Domain.TransferCards;
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using InstallmentPaymentTransaction = BTM.Domain.InstallmentPaymentTransactions.InstallmentPaymentTransaction;
using BTM.Domain.ThirdPartyPaymentTransactions;
using BTM.Domain.CreateToGrantLoanTransactions;
using BTM.Domain.GroupPaymentTransactions;
using System.ComponentModel.DataAnnotations.Schema;
using BTM.Domain.IPGTransactions;
using BTM.Domain.ChakadTransactions;
using BTM.Domain.PodIssueDocumentTransaction;
using BTM.Domain.PodTransferMoneyTransactions;
using BTM.Domain.ReceivePodInstallmentTransactions;
using System.Diagnostics.CodeAnalysis;
using BTM.Domain.CashingChequeTransactions;
using BTM.Domain.OpeningLongTermDepositTransactions;

namespace BTM.Domain.Transactions
{
	public class Transaction : BaseModel
	{
		[Key]
		public string TransactionId { get; set; }
		public int ClientId { get; set; }
		public virtual List<ArdTransaction> ArdTransactions { get; set; }
		public virtual List<IssueTransactions.IssueTransaction> IssueTransactions { get; set; }
		public virtual List<AssuranceTransaction> AssuranceTransactions { get; set; }
		public virtual List<BillChargeTransaction> BillChargeTransactions { get; set; }
		public virtual List<ChargingTransaction> ChargingTransactions { get; set; }
		public virtual List<PayaTransaction> PayaTransactions { get; set; }
		public virtual List<SatnaTransaction> SatnaTransactions { get; set; }
		public virtual List<ChequeWithrawTransactions.ChequeWithrawTransaction> ChequeWithrawTransactions { get; set; }
		public virtual List<AssuranceEditTransaction> AssuranceEditTransactions { get; set; }
		public virtual List<InstallmentPaymentTransaction> InstallmentPaymentTransactions { get; set; }
		public virtual List<ReverseJobInfos.ReverseJobInfo> ReverseJobInfos { get; set; }
		public virtual List<TransferCardTransaction> TransferCardTransactions { get; set; }
		public virtual List<IssueSecondaryCard> IssueSecondaryCardTransactions { get; set; }
		public virtual List<DepositStateChangesTransaction> DepositStateChangesTransactions { get; set; }
		public virtual List<DirectChargingTransaction> DirectChargingTransactions { get; set; }
		public virtual List<CyberCardTransaction> CyberCardTransactions { get; set; }
		public virtual List<PolPaymentOrderTransaction> PolPaymentOrderTransactions { get; set; }
		public virtual List<SatnaB2CTransaction> SatnaB2CTransactions { get; set; }
		public virtual List<SatnaB2BTransaction> SatnaB2BTransactions { get; set; }
		public virtual List<FileTransaction> FileTransactions { get; set; }
		public virtual List<CommissionTransaction> CommissionTransactions { get; set; }
		public virtual List<BillPaymentTransaction.BillPaymentTransaction> BillPaymentTransactions { get; set; }
		public virtual List<ThirdPartyPaymentTransaction> ThirdPartyPaymentTransactions { get; set; }
		public virtual List<CreateToGrantLoanTransaction> CreateToGrantLoanTransactions { get; set; }
		public virtual List<PaymentAndIssueThirdPartyInsuranceTransaction> PaymentAndIssueThirdPartyInsuranceTransactions { get; set; }
		public virtual List<GroupPaymentTransaction> GroupPaymentTransactions { get; set; }
		public virtual List<CurrencyExchangeRequestAndGetResponseTransactions.CurrencyExchangeTransaction> CurrencyExchangeRequestAndGetResponseTransactions { get; set; }
		//public virtual List<IPGTransaction> IPGTransactions { get; set; }
		public virtual List<ChakadActivationTransaction> ChakadActivationTransactions { get; set; }
		public virtual List<ChakadChequeIssueTransaction> ChakadChequeIssueTransactions { get; set; }
		public virtual List<PodIssueDocumentTransaction.PodIssueDocumentTransaction> PodIssueDocumentTransactions { get; set; }
		public virtual List<PayaSatnaAsyncTransaction> PayaSatnaAsyncTransactions { get; set; }
		public virtual List<PodTransferMoneyTransaction> PodTransferMoneyTransactions { get; set; }
		public virtual List<ReceivePodInstallmentTransaction> ReceivePodInstallmentTransactions { get; set; }
		public virtual List<CashingChequeTransaction> CashingChequeTransactions { get; set; }
		public virtual List<OpeningLongTermDepositTransaction> OpeningLongTermDepositTransactions { get; set; }

		public bool SkipFailedReverse { get; set; }
		public bool Irreversible { get; set; }
		public bool? IrReversibleByClient { get; set; }
		public DateTime? PaymentTimeout { get; set; }
		public DateTime? RequestDateTime { get; set; }//Req Time in Diagnostic Middlware
		public int? ModuleId { get; set; }
		public int? ModuleApiId { get; set; }
		public string EsbRequestZone { get; set; }
		public string EsbResponseTimes { get; set; }
		public string ProxyResponseTimes { get; set; }
		public string RequestUrl { get; set; }
		public string RequestId { get; set; }
		public string RequestBody { get; set; }
		public string ResponseBody { get; set; }
		public int? EsbResponseRsCode { get; set; }// Esb Final Client RsCode
		public TransactionState? State { get; set; }
		public DateTime? UpdatedDateTime { get; set; }//Req Time After Listen by Queue
		public string TransactionKindStep { get; set; }
		public string TransactionKindReversed { get; set; }
		public string ReversedObject { get; set; }
		public int ReusedCount { get; set; }
		[ConcurrencyCheck]
		public byte[] RowVersion { get; set; }
		public string UserClaim { get; set; }

		public string TrackerId { get; set; }

		public void CheckReversibility(bool forceReverse = false)
		{
			if (Irreversible && !forceReverse)
				throw new IrreversibleTransactionException();

			if (State == TransactionState.Verified && !forceReverse)
				throw new VerifiedReversibleTransactionException();

		}
		public void CheckIfReversedBeforeOrInNotSucceedNotReversedSate()
		{
			if (State == TransactionState.Reversed && IsReverseByKindStep() && !string.IsNullOrEmpty(ReversedObject))
				throw new AlreadyReversedTransactionException(ReversedObject);

			if (State != TransactionState.Success && State != TransactionState.Reversed)
				throw new NotSucceedNotReversedTransactionException(State);
		}
		public bool IsReverseByKindStep()
		{
			return !string.IsNullOrEmpty(this.TransactionKindStep);
		}
	}
}
