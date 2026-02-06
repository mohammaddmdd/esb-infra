using Apache.NMS;
using BTM.ApplicationService.Temp.DomainModels;
using BTM.ApplicationService.Temp.DomainModels.Chakad;
using BTM.ApplicationService.Temp.DomainModels.IssueInterestDocument;
using BTM.ApplicationService.Temp.DomainModels.PayFacilities;
using BTM.ApplicationService.Temp.DomainModels.PodSettlementIssueDoc;
using BTM.Domain.ArdPayments.Entities;
using BTM.Domain.BcpTopupTransactions;
using BTM.Domain.BillPaymentTransaction;
using BTM.Domain.BlockCredit;
using BTM.Domain.CashInChequeTransactions;
using BTM.Domain.ChakadTransactions;
using BTM.Domain.ChargeCardTransaction;
using BTM.Domain.ChargeTopupPaymentTransaction;
using BTM.Domain.CharityPaymentTransactions;
using BTM.Domain.DepositUsageTransactions;
using BTM.Domain.FinalizePromissoryHovitaV3Transactions;
using BTM.Domain.FinalizePromissoryV3Transactions;
using BTM.Domain.FinalizePublishPromissoryTransactions;
using BTM.Domain.GetFollowCdTransactions;
using BTM.Domain.IPGTransactions;
using BTM.Domain.IssueInterestDocumentTransactions;
using BTM.Domain.Notifications;
using BTM.Domain.PayFacilityTransactions;
using BTM.Domain.PinChargePurchaseTransactions;
using BTM.Domain.PodSettlementIssueDocTransactions;
using BTM.Domain.PodTransferMoneyTransactions;
using BTM.Domain.PolPaymentOrderTransactions;
using BTM.Domain.RejectSettlementTransaction;
using BTM.Domain.ThirdPartyPaymentTransactions;
using BTM.Domain.TopUpTransactions;
using BTM.Domain.WalletTransactions;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Models.AsyncInquiry;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.TransactionStorageTemporary;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System.Diagnostics;
using ArdTransaction = BTM.Domain.ArdPayments.Entities.ArdTransaction;
using AssuranceEditTransaction = BTM.Domain.AssuranceTransactions.AssuranceEditTransaction;
using AssuranceTransaction = BTM.Domain.AssuranceTransactions.AssuranceTransaction;
using BillChargeTransaction = BTM.Domain.BillChargeTransactions.BillChargeTransaction;
using CancelTransferPayaTransaction = BTM.Domain.CancelTransferPayaTransactions.CancelTransferPayaTransaction;
using CashingChequeTransaction = BTM.Domain.CashingChequeTransactions.CashingChequeTransaction;
//using SameSessionTransaction = BTM.Domain.SameSessions.SameSessionTransaction;
using ChargingTransaction = BTM.Domain.ChargingTransactions.ChargingTransaction;
using ChequeWithrawTransaction = BTM.Domain.ChequeWithrawTransactions.ChequeWithrawTransaction;
using CommissionTransaction = BTM.Domain.CommissionTransactions.CommissionTransaction;
using CompleteSettlementTransaction = BTM.Domain.CompleteSettlementTransactions.CompleteSettlementTransaction;
using CreateToGrantLoanTransaction = BTM.Domain.CreateToGrantLoanTransactions.CreateToGrantLoanTransaction;
using CurrencyExchangeRequestAndGetResponseTransaction = BTM.Domain.CurrencyExchangeRequestAndGetResponseTransactions.CurrencyExchangeTransaction;
using CyberCardTransaction = BTM.Domain.CyberCardTransactions.CyberCardTransaction;
using DepositStateChangesTransaction = BTM.Domain.DepositStateChangesTransactions.DepositStateChangesTransaction;
using DirectChargingTransaction = BTM.Domain.DirectChargingTransactions.DirectChargingTransaction;
using FileTransaction = BTM.Domain.FileTransactions.FileTransaction;
using GroupPaymentTransaction = BTM.Domain.GroupPaymentTransactions.GroupPaymentTransaction;
using InstallmentPaymentTransaction = BTM.Domain.InstallmentPaymentTransactions.InstallmentPaymentTransaction;
using IssueSecondaryCard = BTM.Domain.IssueSecondaryCards.IssueSecondaryCard;
using IssueTransaction = BTM.Domain.IssueTransactions.IssueTransaction;
using OpeningLongTermDepositTransaction = BTM.Domain.OpeningLongTermDepositTransactions.OpeningLongTermDepositTransaction;
using PayaSatnaAsyncTransaction = BTM.Domain.PayaSatnaAsyncTransactions.PayaSatnaAsyncTransaction;
using PayaTransaction = BTM.Domain.PayaTransactions.PayaTransaction;
using PaymentAndIssueThirdPartyInsuranceTransaction = BTM.Domain.PaymentAndIssueThirdPartyInsuranceTransactions.PaymentAndIssueThirdPartyInsuranceTransaction;
using PodIssueDocumentTransaction = BTM.Domain.PodIssueDocumentTransaction.PodIssueDocumentTransaction;
using ProxyReverseTransaction = BTM.Domain.ProxyReverseTransactions.ProxyReverseTransaction;
using ReceivePodInstallmentTransaction = BTM.Domain.ReceivePodInstallmentTransactions.ReceivePodInstallmentTransaction;
using ReverseJobInfo = BTM.Domain.ReverseJobInfos.ReverseJobInfo;
using SatnaB2BTransaction = BTM.Domain.SatnaB2BTransactions.SatnaB2BTransaction;
using SatnaB2CTransaction = BTM.Domain.SatnaB2CTransactions.SatnaB2CTransaction;
using SatnaTransaction = BTM.Domain.SatnaTransactions.SatnaTransaction;
using ScoreUsageTransaction = BTM.Domain.ScoreUsageTransactions.ScoreUsageTransaction;
using Transaction = BTM.Domain.Transactions.Transaction;
using TransactionTracker = BTM.Domain.Transactions.TransactionTracker;
using TransferCardTransaction = BTM.Domain.TransferCards.TransferCardTransaction;

namespace ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners
{
    public class SingleTransactionProcessor : ISingleTransactionProcessor
    {
        #region properties & constructors

        private readonly ILogger<SingleTransactionProcessor> _logger;
        private readonly Configs.Options _options;
        private TransactionsContext _context;
        private readonly IProcessReverseResponse _processServiceCall;
        private readonly NodeControlManager nodeControlManager;
        private readonly IActiveMqDynamicHandler dynamicHandler;
        private string _requestId;

        public SingleTransactionProcessor(
            ILogger<SingleTransactionProcessor> logger,
            Configs.Options options,
            IProcessReverseResponse processServiceCall,
            NodeControlManager nodeControlManager,
            IActiveMqDynamicHandler dynamicHandler)
        {
            _logger = logger;
            _options = options;
            _processServiceCall = processServiceCall;
            this.nodeControlManager = nodeControlManager;
            this.dynamicHandler = dynamicHandler;
        }

        #endregion

        public async Task Process(SingleTransaction transaction)
        {


            _logger.LogDebug($@"Start of Processing Transaction 
                                       with requestId : {transaction.DomainTransaction.RequestId},
                                       transactionId : {transaction.DomainTransaction.TransactionId}
                                       and TransactionData: {transaction.DomainTransaction.ToSafeJson()}.");
            await InsertTransaction(transaction);
            _logger.LogDebug($"End of processing Transaction with transactionId : {transaction.DomainTransaction.TransactionId} finished!");

        }

        #region PrivateMethods

        private async Task InsertTransaction(SingleTransaction singleTransaction)
        {
            var transaction = singleTransaction.DomainTransaction;
            var data = singleTransaction.DataToProceed;
            _requestId = singleTransaction.DomainTransaction.RequestId;

            switch ((TransactionKind)transaction.DataKind)
            {
                case TransactionKind.RedisContradiction:
                    {
                        await SolvingRedisContradiction(transaction, data);
                        break;
                    }
                case TransactionKind.ArdPayment:
                    {
                        await AddOrUpdateArdTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.IssueDocument:
                case TransactionKind.IssueDocumentSmartBranch:
                    {
                        await AddOrUpdateIssueTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.Reverse:
                    {
                        await AddReverseJobInfo(transaction, data);
                        break;
                    }
                case TransactionKind.ComprehensiveBillPayment:
                    {
                        await AddOrUpdateBillChargeTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ComprehensiveBillPaymentReverse:
                    {
                        await AddBillChargeReveseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ReserveCharge:
                    {
                        await AddOrUpdateChargingTransactionForReserve(transaction, data);
                        break;
                    }
                case TransactionKind.ComprehensiveChargePayment:
                    {
                        await AddOrUpdateChargingTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ComprehensiveChargePaymentReverse:
                    {
                        await AddChargingReverseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.Assurance:
                    {
                        await AddAssuranceTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.AssuranceReverse:
                    {
                        await AddAssuranceReverseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.Paya:
                    {
                        await AddPayaTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PayaSmartBranch:
                    {
                        await AddPayaSmartBranchTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PayaSatnaAsync:
                    {
                        await AddPayaSatnaAsyncTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.Satna:
                case TransactionKind.DetermineSatnaState:
                    {
                        await AddSatnaTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.SatnaSmartBranch:
                    {
                        await AddSatnaSmartBranchTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.Notification:
                    {
                        await AddNotificationTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ChequeWithraw:
                    {
                        await AddChequeWithrawTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ChequeWithrawReverse:
                    {
                        await AddChequeWithrawReveseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.AssuranceEdit:
                    {
                        await AddAssuranceEditTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.AssuranceEditReverse:
                    {
                        await AddAssuranceEditReverseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.IrancellTopup:
                    {
                        await AddTopUpTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.InstallmentPayment:
                    {
                        await AddInstallmentPaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.InstallmentRepayment:
                    {
                        await AddInstallmentRepaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.IssueDocumentReverse:
                    {
                        await AddIssueDocReverseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.UpdateTransaction:
                    {
                        await UpdateTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ProxyReverse:
                    {
                        await AddProxyReverseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CardInformation:
                case TransactionKind.TransferCardToIban:
                case TransactionKind.GetIbanInformation:
                case TransactionKind.PayOrder:
                    {
                        await AddTransferCartTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PayOrderReverse:
                    {
                        await AddTransferCartReverseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.IssueSecondCard:
                    {
                        await AddIssueSecondCard(transaction, data);
                        break;
                    }
                case TransactionKind.LoanSettlement:
                case TransactionKind.LoanSettlementIb1:
                    {
                        await AddInstallmentPaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.UnblockDeposit:
                case TransactionKind.BlockDeposit:
                case TransactionKind.UnBlockAmountForSiagh:
                case TransactionKind.BlockAmountForSiagh:
                case TransactionKind.FullBlockDeposit:
                case TransactionKind.CancelFullBlockDeposit:
                    {
                        await AddDepositStateChangeTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ReceiveInstallmentPod:
                    {
                        await AddReceiveInstallmentPodTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.DirectCharge:
                    {
                        await AddDirectChargeTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CyberCard:
                    {
                        await AddCyberCardTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.DirectChargeReverse:
                    {
                        await AddDirectChargeTransactionReverse(transaction, data);
                        break;
                    }
                case TransactionKind.UpdateAsyncRequest:
                    {
                        await UpdateAsyncRequest(transaction, data);
                        break;
                    }
                case TransactionKind.CharityPayment:
                    {
                        await AddCharityPaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CharityPaymentReverse:
                    {
                        await AddReverseCharityPaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ShopTopUPCharge:
                case TransactionKind.ShopTopUPCharge_inquiry:
                    {
                        await AddShopTopUpChargeTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ShopTopUPChargeReverse:
                case TransactionKind.ShopTopUPCharge_inquiryReverse:
                    {
                        await AddShopTopUpChargeReverseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.IntegrationInstallmentPayment:
                    {
                        await AddIntegrationInstallmentPaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.IntegrationInstallmentPaymentReverse:
                    {
                        await AddIntegrationInstallmentPaymentReverseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PinChargePurchase:
                    {
                        await AddPinChargePurchaseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.SatnaB2C:
                    {
                        await AddTransferSatnaRequestB2CTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PolPaymentOrder:
                    {
                        await AddPolPaymentOrderTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.SatnaB2B:
                    {
                        await AddTransferSatnaRequestB2BTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.Commission:
                    {
                        await AddCommissionTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ChargeTopupPayment:
                    {
                        await AddChargeTopupPaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ThirdPartyPayment:
                    {
                        await AddThirdPartyPaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.BillPayment:
                    {
                        await AddBillPaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.UpdateTransactionState:
                    {
                        await UpdateTransactionState(transaction);
                        break;
                    }
                case TransactionKind.NegativeBlockDeposit:
                    {
                        await AddDepositStateChangeTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.InstallmentOffline:
                    {
                        await AddInstallmentOfflineTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PodTransferMoney:
                case TransactionKind.PodTransferMoneyV2:
                    {
                        _logger.LogInformation($"SingleTransactionProcessor.InsertTransaction => TransactionKind: ( {(TransactionKind)transaction.DataKind}, {transaction.DataKind} ), DataKindName: {transaction.DataKindName}");
                        await AddPodTransferMoneyTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ConditionalArdReverse:
                    {
                        if (NeedReverse(transaction).Result)
                            await AddReverseJobInfo(transaction, data);
                        break;
                    }
                case TransactionKind.PodBlockAccount:
                    {
                        await AddPodBlockAccountTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PodUnblockCustomerAccount:
                    {
                        await AddPodUnblockCustomerAccount(transaction, data);
                        break;
                    }
                case TransactionKind.PodBlockAccountReverse:
                    {
                        await ReversePodBlockAccount(transaction, data);
                        break;
                    }
                case TransactionKind.ReverseInProgressTransaction:
                    {
                        await ReverseInprogressTrx(transaction);
                        break;
                    }
                case TransactionKind.PodUnblockCustomerAccountReverse:
                    {
                        await ReversePodUnblockCustomerAccount(transaction, data);
                        break;
                    }
                case TransactionKind.AnsarInstallmentPayment:
                case TransactionKind.MehrInstallmentPayment:
                case TransactionKind.HekmatInstallmentPayment:
                    {
                        await AddEdghamInstallmentPaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CreateToGrantLoan:
                    {
                        await AddCreateToGrantLoanTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.BillPaymentReverse:
                    {
                        await AddBillPaymentReverseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ChargeCard:
                    {
                        await AddChargeCardPaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ChargeCardReverse:
                    {
                        await AddChargeCardPaymentReverseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.FinalizePromissory:
                    {
                        await AddFinalizePromissoryTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.FinalizePromissoryHovitaV3:
                    {
                        await AddFinalizePromissoryHovitaV3Transaction(transaction, data);
                        break;
                    }
                //case TransactionKind.FinalizePromissoryV3_inquiry:
                //    {
                //        await AddFinalizePromissoryV3Transaction(transaction, data);
                //        break;
                //    }
                case TransactionKind.PaymentAndIssueThirdPartyInsurance:
                    {
                        await AddPaymentAndIssueThirdPartyInsuranceTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.SayahFollowCode:
                    {
                        await AddGetFollowCdTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ScoreUsage:
                    {
                        await AddScoreUsageTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.SatnaFile:
                    {
                        await AddSatnaFileTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PayaFile:
                    {
                        await AddPayaFileTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.GroupPaymentTransaction:
                    {
                        await AddGroupPaymentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.FullBlockingAccount:
                    {
                        await AddFullBlockingAccount(transaction, data);
                        break;
                    }
                case TransactionKind.FullUnBlockingAccount:
                    {
                        await AddFullUnBlockingAccount(transaction, data);
                        break;
                    }
                case TransactionKind.CancelTransferPaya:
                    {
                        await AddCancelTransferPayaTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CancelTransferSatna:
                    {
                        await AddCancelTransferSatnaTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CurrencyExchangeRequestAndGetResponse:
                    {
                        await AddCurrencyExchangeRequestAndGetResponseTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.Ipg:
                    {
                        await AddIPGTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ChakadActivation:
                    {
                        await AddChakadActivationTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.GroupPaymentUpdateTransaction:
                    {
                        UpdateGroupPaymentTransaction(transaction, data).Wait();
                        break;
                    }
                //case TransactionKind.SameSession:
                //    {
                //        await AddSameSessionTransaction(transaction, data);
                //        break;
                //    }
                case TransactionKind.ChakadChequeIssue:
                    {
                        await AddChakadChequeIssueTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.TransferWallet:
                case TransactionKind.PurchaseWallet:
                case TransactionKind.DechargeWallet:
                    {
                        await AddWalletTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CompleteSettlement:
                    {
                        await AddCompleteSettlementTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PodIssueDocument:
                    {
                        await AddPodIssueDocumentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PodIssueDocumentReverse:
                    {
                        await ReversePodIssueDocumentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.IpgReverse:
                    {
                        await AddIPGReverseTransaction(transaction, data);
                        break;
                    }

                //case TransactionKind.CurrencyExchangeRequestAndGetResponseReverse:
                //    {
                //        await AddCurrencyExchangeRequestAndGetResponseReverseTransaction(transaction, data);
                //        break;
                //    }


                case TransactionKind.UnBlockDepositWithoutAmountPhoenix:
                case TransactionKind.FullUnblockDepositWithoutAmountPhoenix:
                case TransactionKind.BlockDepositWithoutAmountPhoenix:
                case TransactionKind.UnBlockDepositAmountPhoenix:
                case TransactionKind.BlockDepositAmountPhoenix:
                case TransactionKind.UnBlockDepositMortgageAmountPhoenix:
                case TransactionKind.BlockDepositMortgageAmountPhoenix:
                    {
                        await AddDepositStateChangesPhoenixTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.UpdateAsyncInquiry:
                    {
                        await UpdateAsyncInquiry(transaction, data);
                        break;
                    }
                case TransactionKind.DepositUsage:
                    {
                        await AddDepositUsageTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PodShaparakIssueDocument:
                    {
                        await AddPodShaparakIssueDocumentTransaction(transaction, data);
                        break;
                    }

                case TransactionKind.PodShaparakIssueDocumentReverse:
                    {
                        await ReversePodShaparakIssueDocumentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CashInCheque:
                case TransactionKind.CashOutCheque:
                    {
                        await AddCashInChequeTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CashingCheque:
                    {
                        await AddCashingChequeTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.OpeningLongTermDeposit:
                    {
                        await AddOpeningLongTermDepositTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CompleteSettlementReverse:
                    {
                        await ReverseCompleteSettlementTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PodTransferMoneyReverse:
                case TransactionKind.PodTransferMoneyV2Reverse:
                    {
                        _logger.LogInformation($"SingleTransactionProcessor.InsertTransaction.Reverse => TransactionKind: ( {(TransactionKind)transaction.DataKind}, {transaction.DataKind} ), DataKindName: {transaction.DataKindName}");
                        await ReversePodTransferMoneyTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CashOutChequeReverse:
                    {
                        await ReverseCashOutChequeTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.CashInChequeReverse:
                    {
                        _logger.LogInformation($@"CashInReverse:SingleProcessor-Case-Step");
                        await ReverseCashInChequeTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PayFacility:
                    {
                        await AddPayFacilityTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PayFacilityReverse:
                    {
                        await ReversePayFacilityTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.IssueInterestDocument:
                    {
                        await AddIssueInterestDocumentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.IssueInterestDocumentReverse:
                    {
                        await ReverseIssueInterestDocumentTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.BlockCredit:
                    {
                        await AddOrUpdateBlockCreditTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.UnBlockCredit:
                    {
                        await AddOrUpdateBlockCreditTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.RejectSettlement:
                    {
                        await AddOrUpdateRejectSettlementTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PodSettlementIssueDoc:
                    {
                        await AddOrUpdatePodSettlementIssueDocTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.PayaFromBranch:
                    {
                        await AddPayaFromBranchTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.ReverseUnBlockCredit:
                    {
                        await ReverseUnBlockCreditTransaction(transaction, data);
                        break;
                    }
                case TransactionKind.BlockCreditReverse:
                    {
                        await ReverseBlockCreditTransaction(transaction, data);
                        break;
                    }
                default:
                    {
                        throw new Exception($@"TransactionType not found.");
                    }
            }
        }

        private async Task<bool> AddOrUpdatePodSettlementIssueDocTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to PodSettlementIssueDocTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainPodSettlementIssueDocTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed,

                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.PodSettlementIssueDocTransactions.AddAsync(new PodSettlementIssueDocTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        ErrorCode = transactionObject.ErrorCode,
                        UserId = transactionObject.UserId,
                        EndPointAddress = transactionObject.EndPointAddress,
                        SettlementStatus = transactionObject.SettlementStatus,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        PaymentId = transactionObject.PaymentId,
                        ToolCode = transactionObject.ToolCode,
                        DestinationToolId = transactionObject.DestinationToolId,
                        Amount = transactionObject.Amount,
                        DoneDate = transactionObject.DoneDate,
                        SettlementId = transactionObject.SettlementId,
                        SourceToolId = transactionObject.SourceToolId,
                        PodSettlementType = transactionObject.PodSettlementType,
                        DetailType = transactionObject.DetailType,
                        EndToEndId = transactionObject.EndToEndId,
                        OriginalTransactionId = transactionObject.OriginalTransactionId,
                        GuildCode = transactionObject.GuildCode,
                        Token = transactionObject.Token
                    });
                    _logger.LogInformation($@"PodSettlementIssueDocTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PodSettlementIssueDocTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"PodSettlementIssueDocTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> NeedReverse(DomainTransaction domainTransaction)
        {
            bool result = false;
            try
            {
                _logger.LogInformation($@"Try to check ArdTransaction need reverse or not");

                using (_context = new TransactionsContext())
                {
                    var extraData = domainTransaction.ExtraData?.JsonDeserializeWithSafeTime<ArdPaymentInvoice>();

                    _logger.LogInformation($@"get ArdPaymentInvoices by tokenId: {extraData.TokenId}, TrxId: {domainTransaction.TransactionId}");
                    if (extraData != null)
                    {
                        await Task.Delay(_options.Job.Ard.ConditionalReverseDelayTime);
                        // todo: چک کنم اگر وریفای شده بود دیگه به جاب ریورس اضافه نشه؟

                        var invoiceTransaction = await _context.ArdPaymentInvoices.FirstOrDefaultAsync(a => a.TokenId == extraData.TokenId);

                        if (invoiceTransaction == null)
                            throw new Exception($@"ArdPaymentInvoices trx Not Found: {extraData.TokenId}");

                        _logger.LogInformation($@"ArdPaymentInvoice found. Current TransferState is: {invoiceTransaction.TransferState}. Expected TransferState is :{extraData.TransferState} ");

                        if (invoiceTransaction.TransferState != extraData.TransferState)
                            return true;
                    }
                    else
                        _logger.LogInformation($@"There is no data to compare");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");

            return result;
        }

        private DomainTransaction CreateDomainTrx(ITextMessage textMessage)
        {
            var stateTrx = textMessage.Properties["State"]?.ToSafeString()?.ToSafeInt(null);

            return new DomainTransaction
            {
                ClientId = textMessage.Properties["ClientId"].ToSafeString().ToSafeInt(),
                DataKind = textMessage.NMSType.ToSafeInt(),
                DataKindName = textMessage.Properties["NMSGroupID"].ToSafeString(),
                TransactionId = textMessage.Properties["TransactionId"].ToSafeString(),
                Index = textMessage.Properties["Index"].ToSafeString().ToSafeInt(),
                RequestId = _requestId,
                RequestZone = textMessage.Properties["Zone"].ToSafeString(),
                RsCode = textMessage.Properties["RsCode"].ToSafeString().ToSafeInt(),
                CreateDateTime = DateTime.Parse(textMessage.Properties["CreateDateTime"].ToSafeString()),
                SkipFailedReverse = textMessage.Properties["SkipFailedReverse"].ToSafeBool(),
                Irreversible = textMessage.Properties["Irreversible"].ToSafeBool(),
                PaymentTimeout = textMessage.Properties["PaymentTimeout"].ToSafeString().ToSafeInt(),
                ExtraData = textMessage.Properties["ExtraData"].ToSafeString(),
                IsAllSubTrxSuccess = Convert.ToBoolean(textMessage.Properties["IsAllSubTrxSuccess"]),
                State = stateTrx != null && stateTrx != -1 ? (TransactionState?)stateTrx : null,
                SenderNodeKey = textMessage.Properties["SenderNodeKey"].ToSafeString()
            };
        }

        private async Task SolvingRedisContradiction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            try
            {
                _logger.LogInformation($@"SolvingRedisContradiction Trx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");

                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<ContratictionTransactionHeaderDeserializer>();
                using (_context = new TransactionsContext())
                {
                    //var tracker = await _context.TransactionTrackers.OrderBy(m => m.Id).LastOrDefaultAsync(m => m.TransactionId == transactionObject.TransactionId);
                    var trackerList = await _context.TransactionTrackers.Where(m => m.TransactionId == transactionObject.TransactionId).ToListAsync();
                    var tracker = trackerList.OrderBy(m => m.DbInsertDate).LastOrDefault();

                    var transaction = await _context.Transactions.FirstOrDefaultAsync(m => m.TransactionId == transactionObject.TransactionId);

                    if (tracker is not null && tracker.State == 0 &&
                        tracker.SenderNodeCreationDateTime < transactionObject.NodeStartDateTime &&
                        domainTransaction.IssueDate != null &&
                        transaction.UpdatedDateTime < domainTransaction.IssueDate)
                    {
                        ActiveMqQueueName activeMqQueueName = ActiveMqQueueName.Transactions;
                        if (transactionObject.Transactions.LastOrDefault().DataKind == (int)TransactionKind.ReverseInProgressTransaction)
                            activeMqQueueName = ActiveMqQueueName.ReverseInProgress;

                        var qMessage = ActiveMqSendTrxMessageRange.Create(ActiveMqTrxMessage.Set(transactionObject.Transactions), QueueExecutorZoneManager.Get(activeMqQueueName));
                        await dynamicHandler.SendRangeTrxToQueueAsync(qMessage);
                    }
                    else
                        _logger.LogInformation($@"SolvingRedisContradiction not valid for resolving. TransactionTrackers: {(tracker == null ? "NULL" : $"state: {tracker.State}, SenderNodeCreationDateTime: {tracker.SenderNodeCreationDateTime}, NodeStartDateTime:{transactionObject.NodeStartDateTime}")}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                throw;
            }
        }

        private async Task<bool> AddAssuranceEditTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"AddAssuranceEditTrx Trx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.AssuranceEditTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.AssuranceEditTransactions.AddAsync(new AssuranceEditTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        TransactionCode = transactionObject.TransactionCode,
                        InsertDate = DateTime.Now,
                        Serial = transactionObject.Serial,
                        BankAccount = transactionObject.BankAccount,
                        BankComment = transactionObject.BankComment,
                        BankShare = transactionObject.BankShare,
                        CustomerAccount = transactionObject.CustomerAccount,
                        CustomerComment = transactionObject.CustomerComment,
                        DifferenceInsuranceAmount = transactionObject.DifferenceInsuranceAmount,
                        InsuranceCompany = transactionObject.InsuranceCompany,
                        InsuranceDate = transactionObject.InsuranceDate,
                        InsuranceDeadLine = transactionObject.InsuranceDeadLine,
                        InsuranceNumber = transactionObject.InsuranceNumber,
                        InsurerAccount = transactionObject.InsurerAccount,
                        InsurerComment = transactionObject.InsurerComment,
                        InsurerShare = transactionObject.InsurerShare,
                        ErrorCode = transactionObject.ErrorCode,
                        IsSuccess = transactionObject.IsSuccess,
                        RsCode = domainTransaction.RsCode,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress,
                    });

                    _logger.LogInformation($@"AssuranceEdit DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"AssuranceEdit Tbl Updated.");
                    else
                        _logger.LogError($@"AssuranceEdit Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}");
            return result;
        }

        private async Task<bool> AddChequeWithrawTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddChequeWithrawTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.ChequeWithrawTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.ChequeWithrawTransactions.AddAsync(new ChequeWithrawTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        TransactionCode = transactionObject.TransactionCode,
                        InsertDate = DateTime.Now,
                        CarrierAddress = transactionObject.CarrierAddress,
                        CarrierLastName = transactionObject.CarrierLastName,
                        CarrierMobileNumber = transactionObject.CarrierMobileNumber,
                        CarrierName = transactionObject.CarrierName,
                        CarrierNationalCode = transactionObject.CarrierNationalCode,
                        CarrierNationalityIsoCode = transactionObject.CarrierNationalityIsoCode,
                        CarrierPostalCode = transactionObject.CarrierPostalCode,
                        CommittedDepositNumber = transactionObject.CommittedDepositNumber,
                        CreditorDepositNumber = transactionObject.CreditorDepositNumber,
                        CreditorMobileNumber = transactionObject.CreditorMobileNumber,
                        CreditorNationalCode = transactionObject.CreditorNationalCode,
                        CreditorPostalCode = transactionObject.CreditorPostalCode,
                        CurrencySwiftCode = transactionObject.CurrencySwiftCode,
                        DocumentComment = transactionObject.DocumentComment,
                        SayadNumber = transactionObject.SayadNumber,
                        Seri = transactionObject.Seri,
                        Serial = transactionObject.Serial,
                        TypeOfCreditorCustomer = transactionObject.TypeOfCreditorCustomer,
                        ErrorCode = transactionObject.ErrorCode,
                        IsSuccess = transactionObject.IsSuccess,
                        RsCode = domainTransaction.RsCode,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        Date = transactionObject.Date,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.ErrorMessage,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        EndPointAddress = transactionObject.EndPointAddress,
                    });

                    _logger.LogInformation($@"ChequeWithraw DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"ChequeWithraw Tbl Updated.");
                    else
                        _logger.LogError($@"ChequeWithraw Tbl failed Update. TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddSatnaTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddSatnaTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.SatnaTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.SatnaTransactions.AddAsync(new SatnaTransaction
                    {
                        UserReferenceNumber = transactionObject.UserReferenceNumber,
                        TransactionId = domainTransaction.TransactionId,
                        TransactionCode = transactionObject.TransactionCode,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        AccountType = transactionObject.AccountType,
                        CustomerNumber = transactionObject.CustomerNumber,
                        Date = transactionObject.Date,
                        DepositIBAN = transactionObject.DepositIBAN,
                        DestAccount = transactionObject.DestAccount,
                        DestinationIBAN = transactionObject.DestinationIBAN,
                        FullName = transactionObject.FullName,
                        NationalCode = transactionObject.NationalCode,
                        SourceDepositNumber = transactionObject.SourceDepositNumber,
                        SpecialNumber = transactionObject.SpecialNumber,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        IsAutoVerify = transactionObject.IsAutoVerify,
                        RequestId = domainTransaction.RequestId,
                        ActivationDateTime = transactionObject.ActivationDateTime,
                        BaseDateTime = transaction.InsertDate,
                        IsDirectVerify = transactionObject.IsDirectVerify,
                        Branch = transactionObject.Branch,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress,
                        ShaparakTrackingNumber = transactionObject.ShaparakTrackingNumber,
                        ShaparakReferenceNumber = transactionObject.ShaparakReferenceNumber,
                        Description = transactionObject.Description,
                        Status = transactionObject.Status,
                        Error = transactionObject.Error,
                        RegistrationDate = transactionObject.RegistrationDate,
                        AutoConfirmRequest = transactionObject.AutoConfirmRequest,
                        IsNewSatna = transactionObject.IsNewSatna
                    });

                    _logger.LogInformation($@"Satna DbModel created TrxId: {domainTransaction.TransactionId}");

                    if (domainTransaction.IsAllSubTrxSuccess && transactionObject.IsDirectVerify)
                        transaction.State = TransactionState.Verified;

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Satna Tbl Updated.");
                    else
                        _logger.LogError($@"Satna Tbl failed Update TrxId: {domainTransaction.TransactionId}");

                    if (result && transactionObject.IsSuccess && transactionObject.AutoConfirmRequest != null && (bool)transactionObject.AutoConfirmRequest)
                    {
                        _logger.LogInformation($@"AutoConfirmRequestIsEnabledAndCoreHandledVerification");
                        transaction.State = TransactionState.Verified;

                    }
                    else if (result && transactionObject.IsSuccess && transactionObject.IsAutoVerify != null && (bool)transactionObject.IsAutoVerify && !transactionObject.IsDirectVerify && domainTransaction.IsAllSubTrxSuccess)
                    {
                        _logger.LogInformation($@"Notify DbModel created.");

                        var notifObject = new Notification
                        {
                            Id = domainTransaction.TransactionId,
                            NotifKind = NotificationKind.satna,
                            Body = transactionObjectString,
                            RetryCount = 0,
                            InsertDate = datTimeNow,
                            RequestZone = null,
                            DestinationZone = domainTransaction.RequestZone,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            ActivationDateTime = transactionObject.ActivationDateTime ?? datTimeNow.AddMilliseconds(_options.Btm.NotifCareTime),
                            RequestId = domainTransaction.RequestId,
                            BaseDateTime = transaction.InsertDate
                        };
                        transaction.State = TransactionState.VerifyPending;
                        result = await AddNotification(_context, notifObject);
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddSatnaSmartBranchTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddSatnaSmartBranchTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.SatnaTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.SatnaTransactions.AddAsync(new SatnaTransaction
                    {
                        UserReferenceNumber = transactionObject.UserReferenceNumber,
                        TransactionId = domainTransaction.TransactionId,
                        TransactionCode = transactionObject.TransactionCode,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        AccountType = transactionObject.AccountType,
                        CustomerNumber = transactionObject.CustomerNumber,
                        Date = transactionObject.Date,
                        DepositIBAN = transactionObject.DepositIBAN,
                        DestAccount = transactionObject.DestAccount,
                        DestinationIBAN = transactionObject.DestinationIBAN,
                        FullName = transactionObject.FullName,
                        NationalCode = transactionObject.NationalCode,
                        SourceDepositNumber = transactionObject.SourceDepositNumber,
                        SpecialNumber = transactionObject.SpecialNumber,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        IsAutoVerify = transactionObject.IsAutoVerify,
                        RequestId = domainTransaction.RequestId,
                        ActivationDateTime = transactionObject.ActivationDateTime,
                        BaseDateTime = transaction.InsertDate,
                        IsDirectVerify = transactionObject.IsDirectVerify,
                        Branch = transactionObject.Branch,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress,
                        ShaparakTrackingNumber = transactionObject.ShaparakTrackingNumber,
                        ShaparakReferenceNumber = transactionObject.ShaparakReferenceNumber,
                        Description = transactionObject.Description,
                        Status = transactionObject.Status,
                        Error = transactionObject.Error,
                        RegistrationDate = transactionObject.RegistrationDate,
                        AutoConfirmRequest = transactionObject.AutoConfirmRequest,
                        IsNewSatna = transactionObject.IsNewSatna
                    });

                    _logger.LogInformation($@"Satna DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Satna Tbl Updated.");
                    else
                        _logger.LogError($@"Satna Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPayaTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddPayaTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.PayaTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.PayaTransactions.AddAsync(new PayaTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        TransactionCode = transactionObject.TransactionCode,
                        InsertDate = datTimeNow,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        AccountType = transactionObject.AccountType,
                        CustomerNumber = transactionObject.CustomerNumber,
                        DepositIBAN = transactionObject.DepositIBAN,
                        DestAccount = transactionObject.DestAccount,
                        DestinationIBAN = transactionObject.DestinationIBAN,
                        FullName = transactionObject.FullName,
                        NationalCode = transactionObject.NationalCode,
                        SourceDepositNumber = transactionObject.SourceDepositNumber,
                        SpecialNumber = transactionObject.SpecialNumber,
                        EndToEndId = transactionObject.EndToEndId,
                        TransferMoneyBillNumber = transactionObject.TransferMoneyBillNumber,
                        FlowIndex = domainTransaction.Index,
                        ShaparakTrackingNumber = transactionObject.ShaparakTrackingNumber,
                        ShaparakReferenceNumber = transactionObject.ShaparakReferenceNumber,
                        Error = transactionObject.Error,
                        Description = transactionObject.Description,
                        Status = transactionObject.Status,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        IsAutoVerify = transactionObject.IsAutoVerify,
                        RequestId = domainTransaction.RequestId,
                        ActivationDateTime = transactionObject.ActivationDateTime,
                        BaseDateTime = transaction.InsertDate,
                        IsDirectVerify = transactionObject.IsDirectVerify,
                        Branch = transactionObject.Branch,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress,
                        RegistrationDate = transactionObject.RegistrationDate,
                        IsNewPaya = transactionObject.IsNewPaya,
                        PayaType = transactionObject.PayaType

                    });

                    _logger.LogInformation($@"Paya DbModel created TrxId: {domainTransaction.TransactionId}");

                    if (domainTransaction.IsAllSubTrxSuccess && transactionObject.IsDirectVerify)
                        transaction.State = TransactionState.Verified;
                    else if (domainTransaction.IsAllSubTrxSuccess && transactionObject.IsAutoVerify && transactionObject.IsNewPaya.GetValueOrDefault(false))
                        transaction.State = TransactionState.VerifyPending;

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Paya Tbl Updated.");
                    else
                        _logger.LogError($@"Paya Tbl failed Update TrxId: {domainTransaction.TransactionId}");

                    if (result && transactionObject.IsSuccess && transactionObject.IsAutoVerify && !transactionObject.IsDirectVerify && domainTransaction.IsAllSubTrxSuccess)
                    {
                        _logger.LogInformation($@"Notify DbModel created");

                        var notifObject = new Notification
                        {
                            Id = domainTransaction.TransactionId,
                            NotifKind = NotificationKind.Paya,
                            Body = transactionObjectString,
                            RetryCount = 0,
                            InsertDate = datTimeNow,
                            RequestZone = null,
                            DestinationZone = domainTransaction.RequestZone,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            ActivationDateTime = transactionObject.ActivationDateTime ?? datTimeNow.AddMilliseconds(_options.Btm.NotifCareTime),
                            RequestId = domainTransaction.RequestId,
                            BaseDateTime = transaction.InsertDate
                        };
                        result = await AddNotification(_context, notifObject);
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPayaSmartBranchTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddPayaSmartBranchTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.PayaTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.PayaTransactions.AddAsync(new PayaTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        TransactionCode = transactionObject.TransactionCode,
                        InsertDate = datTimeNow,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        AccountType = transactionObject.AccountType,
                        CustomerNumber = transactionObject.CustomerNumber,
                        DepositIBAN = transactionObject.DepositIBAN,
                        DestAccount = transactionObject.DestAccount,
                        DestinationIBAN = transactionObject.DestinationIBAN,
                        FullName = transactionObject.FullName,
                        NationalCode = transactionObject.NationalCode,
                        SourceDepositNumber = transactionObject.SourceDepositNumber,
                        SpecialNumber = transactionObject.SpecialNumber,
                        EndToEndId = transactionObject.EndToEndId,
                        TransferMoneyBillNumber = transactionObject.TransferMoneyBillNumber,
                        FlowIndex = domainTransaction.Index,
                        ShaparakTrackingNumber = transactionObject.ShaparakTrackingNumber,
                        ShaparakReferenceNumber = transactionObject.ShaparakReferenceNumber,
                        Error = transactionObject.Error,
                        Description = transactionObject.Description,
                        Status = transactionObject.Status,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        IsAutoVerify = transactionObject.IsAutoVerify,
                        RequestId = domainTransaction.RequestId,
                        ActivationDateTime = transactionObject.ActivationDateTime,
                        BaseDateTime = transaction.InsertDate,
                        IsDirectVerify = transactionObject.IsDirectVerify,
                        Branch = transactionObject.Branch,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress,
                        RegistrationDate = transactionObject.RegistrationDate,
                        IsNewPaya = transactionObject.IsNewPaya,
                        PayaType = transactionObject.PayaType

                    });

                    _logger.LogInformation($@"Paya DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Paya Tbl Updated.");
                    else
                        _logger.LogError($@"Paya Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPayaFromBranchTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddPayaFromBranchTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.PayaTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.PayaTransactions.AddAsync(new PayaTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        TransactionCode = transactionObject.TransactionCode,
                        InsertDate = datTimeNow,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        AccountType = transactionObject.AccountType,
                        CustomerNumber = transactionObject.CustomerNumber,
                        DepositIBAN = transactionObject.DepositIBAN,
                        DestAccount = transactionObject.DestAccount,
                        DestinationIBAN = transactionObject.DestinationIBAN,
                        FullName = transactionObject.FullName,
                        NationalCode = transactionObject.NationalCode,
                        SourceDepositNumber = transactionObject.SourceDepositNumber,
                        SpecialNumber = transactionObject.SpecialNumber,
                        EndToEndId = transactionObject.EndToEndId,
                        TransferMoneyBillNumber = transactionObject.TransferMoneyBillNumber,
                        FlowIndex = domainTransaction.Index,
                        ShaparakTrackingNumber = transactionObject.ShaparakTrackingNumber,
                        ShaparakReferenceNumber = transactionObject.ShaparakReferenceNumber,
                        Error = transactionObject.Error,
                        Description = transactionObject.Description,
                        Status = transactionObject.Status,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        IsAutoVerify = transactionObject.IsAutoVerify,
                        RequestId = domainTransaction.RequestId,
                        ActivationDateTime = transactionObject.ActivationDateTime,
                        BaseDateTime = transaction.InsertDate,
                        IsDirectVerify = transactionObject.IsDirectVerify,
                        Branch = transactionObject.Branch,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress,
                        RegistrationDate = transactionObject.RegistrationDate,
                        IsNewPaya = transactionObject.IsNewPaya,
                        PayaType = transactionObject.PayaType,
                        PersonnelCode = transactionObject.PersonnelCode,
                        UserName = transactionObject.UserName
                    });

                    _logger.LogInformation($@"Paya DbModel created TrxId: {domainTransaction.TransactionId}");

                    if (domainTransaction.IsAllSubTrxSuccess && transactionObject.IsDirectVerify)
                        transaction.State = TransactionState.Verified;
                    else if (domainTransaction.IsAllSubTrxSuccess && transactionObject.IsAutoVerify && transactionObject.IsNewPaya.GetValueOrDefault(false))
                        transaction.State = TransactionState.VerifyPending;

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Paya Tbl Updated.");
                    else
                        _logger.LogError($@"Paya Tbl failed Update TrxId: {domainTransaction.TransactionId}");

                    if (result && transactionObject.IsSuccess && transactionObject.IsAutoVerify && !transactionObject.IsDirectVerify && domainTransaction.IsAllSubTrxSuccess)
                    {
                        _logger.LogInformation($@"Notify DbModel created");

                        var notifObject = new Notification
                        {
                            Id = domainTransaction.TransactionId,
                            NotifKind = NotificationKind.PayaFromBranch,
                            Body = transactionObjectString,
                            RetryCount = 0,
                            InsertDate = datTimeNow,
                            RequestZone = null,
                            DestinationZone = domainTransaction.RequestZone,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            ActivationDateTime = transactionObject.ActivationDateTime ?? datTimeNow.AddMilliseconds(_options.Btm.NotifCareTime),
                            RequestId = domainTransaction.RequestId,
                            BaseDateTime = transaction.InsertDate
                        };
                        result = await AddNotification(_context, notifObject);
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPayaSatnaAsyncTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddPayaSatnaAsyncTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.PayaSatnaAsyncTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.PayaSatnaAsyncTransactions.AddAsync(new PayaSatnaAsyncTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        SourceDepositNumber = transactionObject.SourceDepositNumber,
                        CustomerNumber = transactionObject.CustomerNumber,
                        ReceiverFullName = transactionObject.ReceiverFullName,
                        DestinationIBAN = transactionObject.DestinationIBAN,
                        TransactionDate = transactionObject.TransactionDate,
                        IsAutoVerify = transactionObject.IsAutoVerify,
                        Description = transactionObject.Description,
                        TransactionBillNumber = transactionObject.TransactionBillNumber,
                        NationalCode = transactionObject.NationalCode,
                        Amount = transactionObject.Amount,
                        EndToEndId = transactionObject.EndToEndId,
                        IsSuccess = transactionObject.IsSuccess,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        EndPointAddress = transactionObject.EndPointAddress,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                    });

                    _logger.LogInformation($@"PayaSatnaAsync DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PayaSatnaAsync Tbl Updated.");
                    else
                        _logger.LogError($@"PayaSatnaAsync Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddTopUpTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddTopUpTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<IrancellTopUpTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.TopUpTransactions.AddAsync(new TopUpTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RefillTransactionId = transactionObject.RefillTransactionId,
                        ChargeType = transactionObject.ChargeType,
                        MobileNumber = transactionObject.MobileNumber,
                        TransactionDate = transactionObject.TransactionDate,
                        TerminalType = transactionObject.TerminalType,
                        TerminalName = transactionObject.TerminalName,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        EchargeId = transactionObject.EchargeId,
                        ReferenceId = transactionObject.ReferenceId,
                        UserTid = transactionObject.UserTid,
                        EndPointAddress = transactionObject.EndPointAddress,
                    });
                    _logger.LogInformation($@"TopUp DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"TopUp Tbl Updated.");
                    else
                        _logger.LogError($@"TopUp Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddInstallmentPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddInstallmentPayment Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.InstallmentPaymentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.InstallmentPaymentTransactions.AddAsync(new InstallmentPaymentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        EffectiveDate = transactionObject.EffectiveDate,
                        FileNumber = transactionObject.FileNumber,
                        SourceAccount = transactionObject.SourceAccount,
                        TransactionCode = transactionObject.TransactionCode,
                        Type = transactionObject.Type,
                        Amount = transactionObject.Amount,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress,
                        Location = transactionObject.Location
                    });
                    _logger.LogInformation($@"InstallmentPay DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"InstallmentPay Tbl Updated.");
                    else
                        _logger.LogError($@"InstallmentPay Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddInstallmentRepaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddInstallmentRepayment Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.InstallmentPaymentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.InstallmentPaymentTransactions.AddAsync(new InstallmentPaymentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        EffectiveDate = transactionObject.EffectiveDate,
                        FileNumber = transactionObject.FileNumber,
                        SourceAccount = transactionObject.SourceAccount,
                        TransactionCode = transactionObject.TransactionCode,
                        Type = transactionObject.Type,
                        Amount = transactionObject.Amount,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress,
                    });
                    _logger.LogInformation($@"InstallmentPay DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"InstallmentPay Tbl Updated.");
                    else
                        _logger.LogError($@"InstallmentPay Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddReceiveInstallmentPodTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddReceInsPod Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainReceivePodInstallmentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.ReceivePodInstallmentTransactions.AddAsync(new ReceivePodInstallmentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        EffectiveDate = transactionObject.EffectiveDate,
                        FileNumber = transactionObject.FileNumber,
                        SourceAccount = transactionObject.SourceAccount,
                        InterestSourceAccount = transactionObject.InterestSourceAccount,
                        TransactionCode = transactionObject.TransactionCode,
                        Type = transactionObject.Type,
                        Amount = transactionObject.Amount,
                        AssuranceSerials = transactionObject.AssuranceSerials,
                        UsedCosts = transactionObject.UsedCosts,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        Location = transactionObject.Location,
                        EndPointAddress = transactionObject.EndPointAddress
                    });
                    _logger.LogInformation($@"ReceInsPod DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"ReceInsPod Tbl Updated.");
                    else
                        _logger.LogError($@"ReceInsPod Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddDepositStateChangeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddDepositChanges Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.DepositStateChangesTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.DepositStateChangesTransaction.AddAsync(new DepositStateChangesTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        AccountNumber = transactionObject.AccountNumber,
                        DueDate = transactionObject.DueDate,
                        LetterNumber = transactionObject.LetterNumber,
                        Organization = transactionObject.Organization,
                        TransactionCode = transactionObject.TransactionCode,
                        PersonType = transactionObject.PersonType,
                        PersonCode = transactionObject.PersonCode,
                        BlockAmount = transactionObject.BlockAmount,
                        BlockedAmount = transactionObject.BlockedAmount,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        BlockLetterNumber = transactionObject.BlockLetterNumber,
                        LetterCause = transactionObject.LetterCause,
                        BlockTypes = transactionObject.BlockTypes,
                        BlockOrUnBlockLetterId = transactionObject.BlockOrUnBlockLetterId,
                        Port = transactionObject.Port,
                        EndPointAddress = transactionObject.EndPointAddress,
                        TrackingCode = transactionObject.TrackingCode
                    });
                    _logger.LogInformation($@"DepositChanges DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"DepositChanges Tbl Updated.");
                    else
                        _logger.LogError($@"DepositChanges Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddAssuranceTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddOrUpdateAssuranceTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.AssuranceTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.AssuranceTransactions.AddAsync(new AssuranceTransaction
                    {
                        InsuranceAmount = transactionObject.InsuranceAmount,
                        InsuranceDate = transactionObject.InsuranceDate,
                        InsuranceDeadLine = transactionObject.InsuranceDeadLine,
                        InsuranceNumber = transactionObject.InsuranceNumber,
                        RequestedInsurance = transactionObject.RequestedInsurance,
                        InsuranceCompany = transactionObject.InsuranceCompany,
                        Serial = transactionObject.Serial,
                        TransactionCode = transactionObject.TransactionCode,
                        CustomerAccount = transactionObject.CustomerAccount,
                        TransferBillNumber = transactionObject.TransferBillNumber,
                        CustomerComment = transactionObject.CustomerComment,
                        InsurerShare = transactionObject.InsurerShare,
                        InsurerComment = transactionObject.InsurerComment,
                        BankShare = transactionObject.BankShare,
                        BankComment = transactionObject.BankComment,
                        InsurerAccount = transactionObject.InsurerAccount,
                        BankAccount = transactionObject.BankAccount,
                        InsertDate = DateTime.Now,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        FlowIndex = domainTransaction.Index,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress
                    });

                    _logger.LogInformation($@"Assurance DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Assurance Tbl Updated.");
                    else
                        _logger.LogError($@"Assurance Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddOrUpdateArdTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($"Try to AddOrUpdateArdTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainArdTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            PaymentTimeout = domainTransaction.CreateDateTime.AddSeconds(domainTransaction.PaymentTimeout == 0 ? _options.Job.Ard.TransactionTimeout.TotalSeconds : domainTransaction.PaymentTimeout),
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                        transaction.PaymentTimeout = domainTransaction.CreateDateTime.AddSeconds(domainTransaction.PaymentTimeout == 0 ? _options.Job.Ard.TransactionTimeout.TotalSeconds : domainTransaction.PaymentTimeout);
                    }

                    await _context.ArdTransactions.AddAsync(new ArdTransaction
                    {
                        TotalAmount = transactionObject.Amount,
                        RsCode = domainTransaction.RsCode,
                        TransactionCode = transactionObject.TransactionCode,
                        DestinationTransferInfoList = transactionObject.DestAccList,
                        DocNumber = transactionObject.DocNumber,
                        EscrowAccountNumber = transactionObject.EscrowAccNo,
                        PaymentId = transactionObject.PaymentId,
                        SecondDocNumber = transactionObject.SecondDocNumber,
                        SecondPaymentId = transactionObject.SecondPaymentId,
                        SourceAccountNumber = transactionObject.SrcAccNo,
                        ErrorCode = transactionObject.ErrorCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        BillSerialNumber = transactionObject.BillSerialNumber,
                        SecondaryBillSerialNumber = transactionObject.SecondaryBillSerialNumber,
                        Transaction = transaction,
                        State = transactionObject.TransferState,
                        InsertDate = DateTime.Now,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        TokenId = transactionObject.TokenId,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        EndPointAddress = transactionObject.EndPointAddress,
                        ArdTransactionItems = transactionObject.DocumentItemList.Select(a => new ArdTransactionItem
                        {
                            PaymentId = a.PaymentId,
                            Amount = a.Amount,
                            DestinationAccountNumber = a.DestinationAccountNumber,
                            DestinationComment = a.DestinationComment,
                            EscrowComment = a.EscrowComment,
                            EscrowAccountNumber = a.EscrowAccountNumber,
                            BaseDateTime = transaction.InsertDate
                        }).ToList(),
                        Version = transactionObject.Version

                    });

                    _logger.LogInformation($"Ard DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($"Ard Tbl Updated.");
                    else
                        _logger.LogError($"Ard Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($"Res: {result}.");
            return result;
        }

        private async Task<bool> AddOrUpdateBillChargeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddOrUpdateBillChargeTrx. domainTrx: {domainTransaction.ToJson()}, traxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainBillChargeTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.BillChargeTransactions.AddAsync(new BillChargeTransaction
                    {
                        InsertDate = DateTime.Now,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        ProductId = transactionObject.ProductId,
                        Guid = transactionObject.Guid,
                        BranchIndex = transactionObject.BranchIndex,
                        RegionIndex = transactionObject.RegionIndex,
                        RequestDate = transactionObject.RequestDate,
                        RequestTime = transactionObject.RequestTime,
                        RsCode = domainTransaction.RsCode,
                        Amount = transactionObject.Amount,
                        BillId = transactionObject.BillId,
                        PaymentId = transactionObject.PaymentId,
                        Period = transactionObject.Period,
                        OrganizationType = transactionObject.OrganizationType,
                        FileNumber = transactionObject.FileNumber,
                        CompanyCode = transactionObject.CompanyCode,
                        PAN = transactionObject.PAN,
                        ReferenceNo = transactionObject.ReferenceNo,
                        TraceNo = transactionObject.TraceNo,
                        TerminalType = transactionObject.TerminalType,
                        ReceivedDt = transactionObject.ReceivedDt,
                        IsSuccess = transactionObject.IsSuccess,
                        jwtToken = transactionObject.jwtToken,
                        Transaction = transaction,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        TerminalId = transactionObject.TerminalId,
                        EndPointAddress = transactionObject.EndPointAddress,
                        Rial = transactionObject.Rial
                    });

                    _logger.LogInformation($@"BillCharge DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"BillCharge Tbl Updated.");
                    else
                        _logger.LogError($@"BillCharge Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddOrUpdateChargingTransactionForReserve(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddOrUpdateChargingTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainChargingTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = true;
                    }

                    await _context.ChargingTransactions.AddAsync(new ChargingTransaction
                    {
                        InsertDate = DateTime.Now,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        ProductId = transactionObject.ProductId,
                        Guid = transactionObject.Guid,
                        ProductItems = transactionObject.ProductItems,
                        RequestDate = transactionObject.RequestDate,
                        RequestTime = transactionObject.RequestTime,
                        RsCode = domainTransaction.RsCode,
                        ChargeAmt = transactionObject.ChargeAmt,
                        ChargeCount = transactionObject.ChargeCount,
                        CompanyCode = transactionObject.CompanyCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        EndPointAddress = transactionObject.EndPointAddress,

                    });

                    _logger.LogInformation($@"Charging DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Charging Tbl Updated.");
                    else
                        _logger.LogError($@"Charging Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddOrUpdateChargingTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddOrUpdateChargingTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainChargingTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.ChargingTransactions.AddAsync(new ChargingTransaction
                    {
                        InsertDate = DateTime.Now,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        ProductId = transactionObject.ProductId,
                        Guid = transactionObject.Guid,
                        ProductItems = transactionObject.ProductItems,
                        BranchIndex = transactionObject.BranchIndex,
                        RegionIndex = transactionObject.RegionIndex,
                        RequestDate = transactionObject.RequestDate,
                        RequestTime = transactionObject.RequestTime,
                        RsCode = domainTransaction.RsCode,
                        ChargeAmt = transactionObject.ChargeAmt,
                        ChargeCount = transactionObject.ChargeCount,
                        CompanyCode = transactionObject.CompanyCode,
                        PAN = transactionObject.PAN,
                        SerialNum = transactionObject.SerialNum,
                        Pin = transactionObject.Pin,
                        ReferenceNo = transactionObject.ReferenceNo,
                        TraceNo = transactionObject.TraceNo,
                        TerminalType = transactionObject.TerminalType,
                        ReceivedDt = transactionObject.ReceivedDt,
                        IsSuccess = transactionObject.IsSuccess,
                        jwtToken = transactionObject.jwtToken,
                        Transaction = transaction,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        TerminalId = transactionObject.TerminalId,
                        EndPointAddress = transactionObject.EndPointAddress,

                    });

                    _logger.LogInformation($@"Charging DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Charging Tbl Updated.");
                    else
                        _logger.LogError($@"Charging Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddOrUpdateIssueTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddOrUpdateIssueTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainIssueTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    var dateTimeNow = DateTime.Now;
                    if (transactionObject.IssueTransactionDetails != null && transactionObject.IssueTransactionDetails.Any())
                        foreach (var detail in transactionObject.IssueTransactionDetails)
                        {
                            detail.BaseDateTime = transaction.InsertDate;
                            detail.InsertDate = dateTimeNow;
                        }


                    await _context.IssueTransaction.AddAsync(new IssueTransaction
                    {
                        TotalAmount = transactionObject.Amount,
                        RsCode = domainTransaction.RsCode,
                        TransactionCode = transactionObject.TransactionCode,
                        DestinationTransferInfoList = transactionObject.DestAccList,
                        DocNumber = transactionObject.DocNumber,
                        PaymentId = transactionObject.PaymentId,
                        SecondDocNumber = transactionObject.SecondDocNumber,
                        SecondPaymentId = transactionObject.SecondPaymentId,
                        SourceAccountNumber = transactionObject.SrcAccNo,
                        IsSuccess = transactionObject.IsSuccess,
                        BillSerialNumber = transactionObject.BillSerialNumber,
                        SecondaryBillSerialNumber = transactionObject.SecondaryBillSerialNumber,
                        Transaction = transaction,
                        InsertDate = dateTimeNow,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        IssueTransactionDetails = transactionObject.IssueTransactionDetails,
                        Branch = transactionObject.Branch,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress,
                        TransferType = transactionObject.TransferType
                    });

                    _logger.LogInformation($@"Issue DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Issue Tbl Updated.");
                    else
                        _logger.LogError($@"Issue Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($"Res: {result}.");
            return result;
        }

        private async Task<bool> UpdateAsyncRequest(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result = false;
            try
            {

                _logger.LogInformation($@"Try to UpdateAsyncRequest. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<AsyncRequestUpdateTrxModel>();
                using (_context = new TransactionsContext())
                {
                    var asyncReq = await _context.AsyncRequests.FirstOrDefaultAsync(t => t.TrackerId == domainTransaction.TransactionId);
                    if (asyncReq != null)
                    {
                        if (transactionObject.ForceToState.HasValue && asyncReq.State != transactionObject.ForceToState.Value)
                        {
                            if (transactionObject.ForceToState.Value == 1)
                                asyncReq.CompleteDate = DateTime.Now;

                            asyncReq.State = transactionObject.ForceToState.Value;
                            result = await _context.SaveChangesAsync() > 0;
                            _logger.LogInformation($@"AsyncTrx ForcedToState {transactionObject.ForceToState.Value}, Res: {result}.");

                            return result;
                        }
                        else if (transactionObject.ForceToState.HasValue)
                        {
                            _logger.LogInformation($@"AsyncTrx ForcedToState {transactionObject.ForceToState.Value} with wrong state.");
                            return true;
                        }
                        else if (asyncReq.State == 1)
                        {
                            _logger.LogWarning("Compeleted AsyncTrx state should not be change");
                            return true;
                        }


                        var dateTimeNow = DateTime.Now;

                        var trxIds = asyncReq.TransactionIds.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                        var acceptableRsCodes = asyncReq.AcceptableRsCodes.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                        if (string.IsNullOrEmpty(asyncReq.ResponseBody))
                            asyncReq.ResponseBody = transactionObject.ResponseBody;
                        if (acceptableRsCodes.Count == 0)
                            acceptableRsCodes = new List<string> { "1" };

                        if (trxIds.Count == 0)
                            _logger.LogWarning("TrxIds are empty");
                        else
                        {
                            var transactions = _context.Transactions.Where(a => trxIds.Any(b => b == a.TransactionId)).ToList();

                            if (transactions
                                .All(a => acceptableRsCodes.Contains(a.EsbResponseRsCode.ToSafeString())) || asyncReq.RegistrationDate.AddSeconds(asyncReq.MaxTryTime) < asyncReq.LastTryTime)
                            {
                                asyncReq.State = 1;
                                asyncReq.CompleteDate = transactionObject.CompleteDate;

                                if (!string.IsNullOrWhiteSpace(asyncReq.CallbackUrl) && _options.Job.AsyncReq.EnableAsyncNotif)
                                {
                                    if (!_context.Notifications.Any(a => a.Id == asyncReq.TrackerId && a.NotifKind == NotificationKind.AsyncRequest))
                                    {
                                        await _context.Notifications.AddAsync(new Notification()
                                        {
                                            Id = domainTransaction.TransactionId,
                                            ActivationDateTime = dateTimeNow,
                                            Body = asyncReq.CallbackUrl,
                                            BaseDateTime = asyncReq.RegistrationDate,
                                            NotifKind = NotificationKind.AsyncRequest,
                                            RequestZone = asyncReq.RequestZone == null ? null : (ActiveMqQueueName?)(int?)asyncReq.RequestZone,
                                            DestinationZone = asyncReq.ExecutorZone,
                                            RequestId = asyncReq.RequestId,
                                            InsertDate = dateTimeNow,
                                            CreateDateTime = dateTimeNow
                                        });
                                        _logger.LogInformation($@"AsyncTrx Added Notif");
                                    }
                                    else
                                        _logger.LogInformation($"Notification was already existed.");
                                }
                                else
                                    _logger.LogInformation($@"AsyncTrx Without Notif");
                            }
                            else
                            {
                                if (asyncReq.State != 1)
                                    asyncReq.State = 2;

                                _logger.LogInformation($@"AsyncTrx ChangeState to WaitForRetry");
                            }

                            result = await _context.SaveChangesAsync() > 0;

                        }

                        if (result)
                            _logger.LogInformation($@"AsyncTrx Tbl Updated.");
                        else
                            _logger.LogError($@"AsyncTrx Tbl failed Update.");
                    }
                    else
                        throw new NullReferenceException($@"AsyncReq NotFound TrackerId: {domainTransaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, $@"{exception.Message}");
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, $@"{exception.Message}");
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($"Res: {result}.");
            return result;
        }

        private async Task<bool> UpdateAsyncInquiry(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result = false;
            try
            {
                _logger.LogInformation($@"Try to UpdateAsyncInquiry. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<AsyncRequestUpdateTrxModel>();
                var bodies = transactionObject.ResponseBody.JsonDeserialize<List<AsyncInquiryRequestDetailDto>>();
                using (_context = new TransactionsContext())
                {
                    var asyncInq = await _context.AsyncInquiry.FirstOrDefaultAsync(t => t.TrackerId == domainTransaction.TransactionId);
                    if (asyncInq != null)
                    {
                        if (transactionObject.ForceToState.HasValue && asyncInq.State == 0)
                        {
                            asyncInq.CompleteDate = DateTime.Now;
                            asyncInq.State = transactionObject.ForceToState.Value;
                            result = await _context.SaveChangesAsync() > 0;
                            _logger.LogInformation($@"AsyncInq ForcedToState {transactionObject.ForceToState.Value}, Res: {result}.");

                            return result;
                        }
                        else if (transactionObject.ForceToState.HasValue)
                        {
                            _logger.LogInformation($@"AsyncInq ForcedToState {transactionObject.ForceToState.Value} with wrong state.");
                            return true;
                        }
                        else if (asyncInq.State == 1)
                        {
                            _logger.LogWarning("Compeleted AsyncInq state should not be change");
                            return true;
                        }

                        var dateTimeNow = DateTime.Now;
                        var acceptableRsCodes = asyncInq.RetryableRsCodes.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();

                        foreach (var item in bodies)
                        {
                            var detail = await _context.AsyncInquiryDetail
                                .Include(m => m.AsyncInquiry).FirstOrDefaultAsync(m =>
                                m.AsyncInquiry.TrackerId == asyncInq.TrackerId &&
                                m.RefId == item.RefId);

                            if (detail != null)
                            {
                                detail.ResponseBody = item.Body;
                                detail.RsCode = JObject.Parse(item.Body)["RsCode"].ToSafeInt();
                                detail.ResponseDate = transactionObject.CompleteDate;
                                detail.UpdateDate = DateTime.Now;
                                if (acceptableRsCodes.Any(m => detail.RsCode.HasValue && m == detail.RsCode.Value.ToString()))
                                    detail.IsCompleted = true;
                                else if (detail.AsyncInquiry.RegistrationDate.AddSeconds(detail.AsyncInquiry.MaxTryTime) < dateTimeNow)
                                    detail.IsCompleted = true;

                                await _context.SaveChangesAsync();
                            }
                            else
                                _logger.LogWarning($@"AsyncInq detail could not find by trackerId({asyncInq.TrackerId}) and refId({item.RefId})");
                        }

                        var checkAsyncInq = await _context.AsyncInquiry
                            .Include(m => m.AsyncInquiryDetails)
                            .FirstOrDefaultAsync(t =>
                                t.TrackerId == domainTransaction.TransactionId &&
                                t.AsyncInquiryDetails.Any(m => !m.IsCompleted));

                        if (checkAsyncInq == null)
                            asyncInq.State = 1;
                        else
                            asyncInq.State = 0;

                        _logger.LogInformation($@"AsyncInq trackerId({asyncInq.TrackerId}) change state to {asyncInq.State}");

                        if (asyncInq.State == 1 && !string.IsNullOrWhiteSpace(asyncInq.CallbackUrl))
                        {
                            if (!_context.Notifications.Any(a => a.Id == asyncInq.TrackerId && a.NotifKind == NotificationKind.AsyncRequest))
                            {
                                await _context.Notifications.AddAsync(new Notification()
                                {
                                    Id = domainTransaction.TransactionId,
                                    ActivationDateTime = dateTimeNow,
                                    Body = asyncInq.CallbackUrl,
                                    BaseDateTime = asyncInq.RegistrationDate,
                                    NotifKind = NotificationKind.AsyncRequest,
                                    DestinationZone = asyncInq.ExecutorZone,
                                    RequestId = asyncInq.RequestId,
                                    InsertDate = dateTimeNow,
                                    CreateDateTime = dateTimeNow
                                });
                                _logger.LogInformation($@"AsyncInq Added Notif");
                            }
                            else
                                _logger.LogInformation($"Notification was already existed.");
                        }
                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"AsyncInq Tbl Updated.");
                        else
                            _logger.LogError($@"AsyncInq Tbl failed Update.");
                    }
                    else
                        throw new NullReferenceException($@"AsyncInq NotFound TrackerId: {domainTransaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, $@"{exception.Message}");
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, $@"{exception.Message}");
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($"Res: {result}.");
            return result;
        }

        private async Task<bool> AddReverseJobInfo(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result = false;
            try
            {
                _logger.LogInformation($@"Try to AddReverseJobInfo. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");

                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<ReverseTransactionModel>();

                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(a => a.TransactionId == domainTransaction.TransactionId);

                    if (transaction == null)
                        _logger.LogWarning($@"Trx Not Found: {domainTransaction.TransactionId}");
                    else
                    {

                        switch (transaction.State)
                        {
                            case TransactionState.Reversed:
                                _logger.LogInformation($@"Trx already been Reversed.");
                                return true;
                            case TransactionState.Reversing:
                                _logger.LogInformation($@"Trx already Reversing.");
                                return true;
                            case TransactionState.Verified:
                                _logger.LogError("Could not reverse verifed transaction");
                                return true;
                        }


                        if (!await _context.ReverseJobInfos.AsNoTracking().AnyAsync(a => a.TransactionId == domainTransaction.TransactionId))
                        {
                            var reverseJobInfo = new ReverseJobInfo
                            {
                                RetryCount = 0,
                                TransactionId = domainTransaction.TransactionId,
                                CreateDateTime = domainTransaction.CreateDateTime,
                                EsbRequestZone = transactionObject.EsbRequestZone.Serialize(),
                                RequestUrl = transactionObject.RequestUrl,
                                ModuleId = transactionObject.ModuleId,
                                ModuleApiId = transactionObject.ModuleApiId,
                                RequestId = domainTransaction.RequestId,
                                AccessToken = transactionObject.MetaData
                            };
                            await _context.ReverseJobInfos.AddAsync(reverseJobInfo);

                            transaction.State = TransactionState.Reversing;

                            _logger.LogInformation($@"ReverseJob DbModel created TrxId: {domainTransaction.TransactionId}");

                            if (_options.Btm.EnableTransactionTracker)
                            {
                                await _context.TransactionTrackers.AddAsync(new TransactionTracker
                                {
                                    TransactionId = domainTransaction.TransactionId,
                                    State = (int)transaction.State,
                                    UpdaterNodeKey = nodeControlManager.GetNodeKey(),
                                    UpdaterStartedNodeTime = nodeControlManager.GetNodeDetail().StartProcessingDateTime,
                                    AppInsertDate = DateTime.Now,
                                    RequesterNodeKey = domainTransaction.SenderNodeKey ?? "---",
                                    SenderNodeCreationDateTime = domainTransaction.CreateDateTime
                                });
                            }

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"ReverseJob Tbl Updated.");
                            else
                                _logger.LogError($@"ReverseJob Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                        }
                        else
                            _logger.LogInformation($@"ReverseJob Trx is Repetitious TrxId: {domainTransaction.TransactionId}");

                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");

            return result;
        }

        private async Task<bool> ReverseInprogressTrx(DomainTransaction domainTransaction)
        {
            bool result = false;
            try
            {
                _logger.LogInformation($@"Try to ReverseInprogressTrx. domainTrx: {domainTransaction.ToJson()}");

                await Task.Delay(_options.Btm.ReverseInprogressTrxDelay);


                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(a => a.TransactionId == domainTransaction.TransactionId && a.RequestId == domainTransaction.RequestId);

                    if (transaction == null)
                        if (domainTransaction.TransactionId.SplitString("-").Length == 3)
                        {
                            var trasactionIds = _context.TransactionIds.SingleOrDefault(a => a.Id == domainTransaction.TransactionId);
                            if (trasactionIds != null)
                            {
                                _context.TransactionIds.Remove(trasactionIds);
                                await _context.SaveChangesAsync();
                                _logger.LogInformation($"TIds Removed. TId: {domainTransaction.TransactionId}");
                            }
                            else
                                _logger.LogInformation($"TIds Not found. TId: {domainTransaction.TransactionId}");
                            return true;
                        }
                        else
                            throw new Exception($@"Trx Not Found: {domainTransaction.TransactionId}");

                    if (transaction.State == TransactionState.Initial || transaction.State == TransactionState.InProgress)
                    {
                        _logger.LogInformation($@"Trx state is changing. TrxId: {domainTransaction.TransactionId}, OldState: {transaction.State}, NewState: {TransactionState.Failed}");
                        transaction.State = TransactionState.Failed;
                        transaction.UpdatedDateTime = DateTime.Now;
                        if (string.IsNullOrWhiteSpace(transaction.ResponseBody))
                            transaction.ResponseBody = new
                            {
                                Message = "خطا در پردازش تراکنش در سیستم بانکی",
                                IsSuccess = false,
                                RsCode = 0
                            }.ToJson();

                        if (_options.Btm.EnableTransactionTracker)
                        {
                            await _context.TransactionTrackers.AddAsync(new TransactionTracker
                            {
                                TransactionId = domainTransaction.TransactionId,
                                State = (int)transaction.State,
                                UpdaterNodeKey = nodeControlManager.GetNodeKey(),
                                UpdaterStartedNodeTime = nodeControlManager.GetNodeDetail().StartProcessingDateTime,
                                AppInsertDate = DateTime.Now,
                                RequesterNodeKey = domainTransaction.SenderNodeKey ?? "---",
                                SenderNodeCreationDateTime = domainTransaction.CreateDateTime
                            });
                        }

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"ReverseInprogressTrx Tbl Updated.");
                        else
                            _logger.LogError($@"ReverseInprogressTrx Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                    }
                    else
                        _logger.LogInformation($@"Trx state not changed. TrxId: {domainTransaction.TransactionId}, State: {transaction.State}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");

            return result;
        }

        private async Task<bool> AddTransferCartTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddTransferCartTrx. domainTrx: {domainTransaction.ToJson()}, traxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.TransferCardTransaction>();
                using (_context = new TransactionsContext())
                {
                    //if (!await _context.TransferCardTransactions.AsNoTracking().AnyAsync(a => a.TransactionId == domainTransaction.TransactionId))
                    //{
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    if (domainTransaction.State != null)
                        transaction.State = domainTransaction.State;

                    await _context.TransferCardTransactions.AddAsync(new TransferCardTransaction
                    {
                        InsertDate = DateTime.Now,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        RsCode = domainTransaction.RsCode,
                        Amount = transactionObject.Amount,
                        TerminalType = transactionObject.TerminalType,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RegistrationDate = transactionObject.RegistrationDate,
                        TransactionDate = transactionObject.TransactionDate,
                        TransactionId = domainTransaction.TransactionId,
                        MerchantId = transactionObject.MerchantId,
                        ApprovalCode = transactionObject.ApprovalCode,
                        AdditionalResponseData = transactionObject.AdditionalResponseData,
                        AutoVerify = transactionObject.AutoVerify,
                        CardHolderName = transactionObject.CardHolderName,
                        EncryptDestinationPAN = transactionObject.EncryptDestinationPAN,
                        EncryptSourcePAN = transactionObject.EncryptSourcePAN,
                        HashDestinationPAN = transactionObject.HashDestinationPAN,
                        HashSourcePAN = transactionObject.HashSourcePAN,
                        MaskDestinationPAN = transactionObject.MaskDestinationPAN,
                        MaskSourcePAN = transactionObject.MaskSourcePAN,
                        IsShaparak = transactionObject.IsShaparak,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        SecurityControl = transactionObject.SecurityControl,
                        SeqNumber = transactionObject.SeqNumber,
                        ShaparakTID = transactionObject.ShaparakTID,
                        ClientIp = transactionObject.ClientIp,
                        SpecialNumber = transactionObject.SpecialNumber,
                        TermId = transactionObject.TermId,
                        SecurityFactor = transactionObject.SecurityFactor,
                        Error = transactionObject.Error,
                        SourceBin = transactionObject.MaskSourcePAN?.Replace("-", "").Substring(0, 6),
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        CardId = transactionObject.CardId,
                        EndPointAddress = transactionObject.EndPointAddress,
                    });

                    _logger.LogInformation($@"TransferCard DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"TransferCard Tbl Updated.");
                    else
                        _logger.LogError($@"TransferCard Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                    //}
                    //else
                    //    _logger.LogInformation($@"Trx is Repetitious");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddNotificationTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result = false;
            try
            {
                _logger.LogInformation($@"Try to AddNotifyTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<NotifTransaction>();
                using (_context = new TransactionsContext())
                {
                    if (!await _context.Notifications.AsNoTracking().AnyAsync(a => a.Id == domainTransaction.TransactionId && a.NotifKind == transactionObject.NotifKind))
                    {
                        var transaction = await _context.Transactions.FirstOrDefaultAsync(f => f.TransactionId == domainTransaction.TransactionId);

                        if (transaction == null)
                            throw new Exception("Trx not Found");

                        await _context.Notifications.AddAsync(new Notification
                        {
                            Id = domainTransaction.TransactionId,
                            NotifKind = transactionObject.NotifKind,
                            Body = transactionObjectString,
                            RetryCount = transactionObject.RetryCount,
                            InsertDate = DateTime.Now,
                            RequestZone = null,
                            DestinationZone = domainTransaction.RequestZone,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            RequestId = domainTransaction.RequestId,
                            BaseDateTime = transaction.InsertDate,
                            EndPointAddress = transactionObject.EndPointAddress
                        });

                        if (transactionObject.NotifKind == NotificationKind.Paya)
                            transaction.State = TransactionState.VerifyPending;

                        _logger.LogInformation($@"Notify DbModel created TrxId: {domainTransaction.TransactionId}");

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"Notify Tbl Updated.");
                        else
                            _logger.LogError($@"Notify Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                    }
                    else
                        _logger.LogInformation($@"Notify Trx is Repetitious TrxId: {domainTransaction.TransactionId}");

                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddNotification(TransactionsContext context, Notification notifObject)
        {
            var result = false;
            try
            {
                _logger.LogInformation($@"Try to AddNotify. TrxId: {notifObject.Id}, NotifyObject: {notifObject.ToJson()}");

                var notifObj = await context.Notifications.FirstOrDefaultAsync(t => t.Id == notifObject.Id);
                if (notifObj == null)
                {
                    await context.Notifications.AddAsync(notifObject);

                    _logger.LogInformation($@"Notify DbModel created.");

                    result = await context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Notify Tbl Updated");
                    else
                        _logger.LogError($@"Notify Tbl failed Update");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddChequeWithrawReveseTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddChequeWithrawReveseTrx. domainTrx: {transaction.ToJson()}, trxObj: {transactionObjectString}");

                using (_context = new TransactionsContext())
                {
                    var withrawTran = await _context.ChequeWithrawTransactions.AsNoTracking()
                        .Where(a => a.TransactionCode == transaction.ExtraData && a.TransactionType == TransactionKind.ChequeWithraw)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();
                    if (withrawTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == withrawTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.ChequeWithrawTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.ChequeWithdraw, transactionObject.ErrorCode, withrawTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
                                tranObj.State = TransactionState.Reversed;

                            withrawTran.Id = 0;
                            withrawTran.IsSuccess = serviceCallValidate.IsSuccess;
                            withrawTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            withrawTran.TransactionType = TransactionKind.ChequeWithrawReverse;
                            withrawTran.InsertDate = DateTime.Now;
                            withrawTran.CreateDateTime = transaction.CreateDateTime;
                            withrawTran.TransactionCode = transactionObject.TransactionCode;
                            withrawTran.RequestId = null;
                            withrawTran.Message = transactionObject.ErrorMessage;
                            withrawTran.RsCode = transaction.RsCode;
                            withrawTran.IsSuccess = transactionObject.IsSuccess;
                            withrawTran.ErrorCode = transactionObject.ErrorCode;
                            withrawTran.BaseDateTime = tranObj.InsertDate;
                            await _context.ChequeWithrawTransactions.AddAsync(withrawTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"ChequeWithraw Tbl Updated.");
                            else
                                throw new DbUpdateException($"ChequeWithraw Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"ChequeWithraw Trx Not Found: {withrawTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"ChequeWithraw TransactionCode Not Found: {transaction.ExtraData}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddBillChargeReveseTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddBillChargeRevTrx. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var watcher = Stopwatch.StartNew();
                    watcher.Start();

                    var billChargeTran = await _context.BillChargeTransactions.AsNoTracking()
                        .Where(w => w.InsertDate > DateTime.Now.AddDays(-1))
                        .Where(a => a.Guid == transaction.ExtraData && a.TransactionType == TransactionKind.ComprehensiveBillPayment)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();
                    watcher.Stop();
                    _logger.LogInformation($@"BillCharge Query:{watcher.ElapsedMilliseconds}ms");
                    if (billChargeTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == billChargeTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainBillChargeTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.Bill, transaction.RsCode.ToString(), billChargeTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
                                tranObj.State = TransactionState.Reversed;

                            billChargeTran.Id = 0;
                            billChargeTran.IsSuccess = serviceCallValidate.IsSuccess;
                            billChargeTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            billChargeTran.TransactionType = TransactionKind.ComprehensiveBillPaymentReverse;
                            billChargeTran.InsertDate = DateTime.Now;
                            billChargeTran.CreateDateTime = transaction.CreateDateTime;
                            billChargeTran.RequestId = null;
                            billChargeTran.Message = transactionObject.Message;
                            billChargeTran.ErrorCode = transactionObject.ErrorCode;
                            billChargeTran.BaseDateTime = tranObj.InsertDate;
                            await _context.BillChargeTransactions.AddAsync(billChargeTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"BillCharge Tbl Updated.");
                            else
                                throw new DbUpdateException($"BillCharge Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"BillCharge Trx Not Found: {billChargeTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"BillCharge Guid Not Found: {transaction.ExtraData}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddChargingReverseTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddChargeRevTrx. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var watcher = Stopwatch.StartNew();
                    watcher.Start();

                    var chargingTran = await _context.ChargingTransactions.AsNoTracking()
                        .Where(w => w.InsertDate > DateTime.Now.AddDays(-1))
                        .Where(a => a.Guid == transaction.ExtraData && a.TransactionType == TransactionKind.ComprehensiveChargePayment)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();

                    watcher.Stop();

                    _logger.LogInformation($@"Charging Query:{watcher.ElapsedMilliseconds}ms");

                    if (chargingTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == chargingTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainChargingTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.Charge, transaction.RsCode.ToString(), chargingTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
                                tranObj.State = TransactionState.Reversed;

                            chargingTran.Id = 0;
                            chargingTran.IsSuccess = serviceCallValidate.IsSuccess;
                            chargingTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            chargingTran.TransactionType = TransactionKind.ComprehensiveChargePaymentReverse;
                            chargingTran.InsertDate = DateTime.Now;
                            chargingTran.CreateDateTime = transaction.CreateDateTime;
                            chargingTran.RequestId = null;
                            chargingTran.Message = transactionObject.Message;
                            chargingTran.ErrorCode = transactionObject.ErrorCode;
                            chargingTran.BaseDateTime = tranObj.InsertDate;

                            await _context.ChargingTransactions.AddAsync(chargingTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"Charging Tbl Updated.");
                            else
                                throw new DbUpdateException($"Charging Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"Charging Trx Not Found: {chargingTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"Charging Guid Not Found: {transaction.ExtraData}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddAssuranceEditReverseTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddAssuranceEditRevTrx. domainTrx: {transaction.ToJson()}, trxObj: {transactionObjectString}");

                using (_context = new TransactionsContext())
                {
                    var assurTran = await _context.AssuranceEditTransactions.AsNoTracking()
                        .Where(a => a.Serial == transaction.ExtraData && a.TransactionType == TransactionKind.AssuranceEdit)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();
                    if (assurTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == assurTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.AssuranceEditTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.AssuranceEdit, transactionObject.ErrorCode, assurTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
                                tranObj.State = TransactionState.Reversed;

                            assurTran.Id = 0;
                            assurTran.IsSuccess = serviceCallValidate.IsSuccess;
                            assurTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            assurTran.TransactionType = TransactionKind.AssuranceEditReverse;
                            assurTran.InsertDate = DateTime.Now;
                            assurTran.CreateDateTime = transaction.CreateDateTime;
                            assurTran.TransactionCode = transactionObject.TransactionCode;
                            assurTran.RequestId = null;
                            assurTran.Message = transactionObject.Message;
                            assurTran.ErrorCode = transactionObject.ErrorCode;
                            assurTran.BaseDateTime = tranObj.InsertDate;
                            assurTran.MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey);

                            await _context.AssuranceEditTransactions.AddAsync(assurTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"AssuranceEdit Tbl Updated.");
                            else
                                throw new DbUpdateException($@"AssuranceEdit Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"AssuranceEdit Trx Not Found: {assurTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"AssuranceEdit Serial Not Found: {transaction.ExtraData}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddAssuranceReverseTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddAssuranceRevTrx. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}");

                using (_context = new TransactionsContext())
                {
                    var assurTran = await _context.AssuranceTransactions.AsNoTracking()
                        .Where(a => a.Serial == transaction.ExtraData && a.TransactionType == TransactionKind.Assurance)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();
                    if (assurTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == assurTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.AssuranceTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.Assurance, transactionObject.ErrorCode, assurTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
                                tranObj.State = TransactionState.Reversed;

                            assurTran.Id = 0;
                            assurTran.IsSuccess = serviceCallValidate.IsSuccess;
                            assurTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            assurTran.TransactionType = TransactionKind.AssuranceReverse;
                            assurTran.InsertDate = DateTime.Now;
                            assurTran.CreateDateTime = transaction.CreateDateTime;
                            assurTran.TransactionCode = transactionObject.TransactionCode;
                            assurTran.RequestId = null;
                            assurTran.Message = transactionObject.Message;
                            assurTran.ErrorCode = transactionObject.ErrorCode;
                            assurTran.BaseDateTime = tranObj.InsertDate;
                            assurTran.MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey);


                            await _context.AssuranceTransactions.AddAsync(assurTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"Assurance Tbl Updated.");
                            else
                                throw new DbUpdateException($@"Assurance Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"Assurance Trx Not Found: {assurTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"Assurance Serial Not Found: {transaction.ExtraData}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> UpdateTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to UpdateTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<TransactionSmallUpdateModel>();
                using (_context = new TransactionsContext())
                {
                    var tranModel = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);

                    if (tranModel != null)
                    {
                        if (tranModel.UpdatedDateTime.HasValue && tranModel.UpdatedDateTime > domainTransaction.IssueDate)
                        {
                            if (tranModel.State == TransactionState.Success ||
                                tranModel.State == TransactionState.VerifyPending ||
                                tranModel.State == TransactionState.Verified)
                            {
                                _logger.LogWarning("TransactionStateChangedBefore");
                                return false;

                            }

                        }

                        tranModel.UpdatedDateTime = DateTime.Now;
                        tranModel.RequestBody = transactionObject.RequestBody.Length > 4000 ?
                            transactionObject.RequestBody.Substring(0, 3990) + "..." : transactionObject.RequestBody;
                        tranModel.ResponseBody = transactionObject.ResponseBody;
                        tranModel.EsbResponseRsCode = transactionObject.RsCode;
                        tranModel.EsbResponseTimes = transactionObject.EsbResponseTimes;
                        tranModel.ProxyResponseTimes = transactionObject.ProxyResponseTimes;
                        tranModel.EsbRequestZone = transactionObject.EsbRequestZone.Serialize();
                        tranModel.RequestUrl = transactionObject.RequestUrl;
                        tranModel.ModuleId = transactionObject.ModuleId;
                        tranModel.ModuleApiId = transactionObject.ModuleApiId;
                        tranModel.RequestDateTime = transactionObject.RequestDateTime;
                        tranModel.SkipFailedReverse = domainTransaction.SkipFailedReverse;
                        tranModel.Irreversible = domainTransaction.Irreversible;
                        tranModel.State = (tranModel.State != TransactionState.Verified && tranModel.State != TransactionState.VerifyPending) && transactionObject.AllowUpdateTranactionState ? (transactionObject.RsCode == 1 || transactionObject.RsCode == 1735) ? TransactionState.Success : TransactionState.Failed : tranModel.State;
                        tranModel.TransactionKindStep = transactionObject.TransactionKindStep?.TrimEnd(',');
                        tranModel.RequestId = domainTransaction.RequestId;
                        tranModel.ReversedObject = null;
                        tranModel.TransactionKindReversed = null;
                    }
                    else
                    {
                        tranModel = new Transaction
                        {
                            RequestBody = transactionObject.RequestBody.Length > 4000 ?
                            transactionObject.RequestBody.Substring(0, 3990) + "..." : transactionObject.RequestBody,
                            ResponseBody = transactionObject.ResponseBody,
                            EsbResponseRsCode = transactionObject.RsCode,
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            EsbResponseTimes = transactionObject.EsbResponseTimes,
                            ProxyResponseTimes = transactionObject.ProxyResponseTimes,
                            EsbRequestZone = transactionObject.EsbRequestZone.Serialize(),
                            RequestUrl = transactionObject.RequestUrl,
                            ModuleId = transactionObject.ModuleId,
                            ModuleApiId = transactionObject.ModuleApiId,
                            RequestDateTime = transactionObject.RequestDateTime,
                            TransactionKindStep = transactionObject.TransactionKindStep?.TrimEnd(','),
                            RequestId = domainTransaction.RequestId,
                            State = (transactionObject.RsCode == 1 || transactionObject.RsCode == 1735) ? TransactionState.Success : TransactionState.Failed
                        };
                        await _context.Transactions.AddAsync(tranModel);
                    }

                    if (_options.Btm.EnableTransactionTracker)
                    {
                        await _context.TransactionTrackers.AddAsync(new TransactionTracker
                        {
                            TransactionId = tranModel.TransactionId,
                            State = (int)tranModel.State,
                            UpdaterNodeKey = nodeControlManager.GetNodeKey(),
                            UpdaterStartedNodeTime = nodeControlManager.GetNodeDetail().StartProcessingDateTime,
                            AppInsertDate = DateTime.Now,
                            RequesterNodeKey = domainTransaction.SenderNodeKey ?? "---",
                            SenderNodeCreationDateTime = domainTransaction.CreateDateTime
                        });
                    }

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Trx Tbl Updated.");
                    else
                        _logger.LogError($@"Trx Tbl failed Update.");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> UpdateTransactionState(DomainTransaction domainTransaction)
        {
            bool result = false;
            try
            {
                _logger.LogInformation($@"Try to UpdateTrx. domainTrx: {domainTransaction.ToJson()}");
                using (_context = new TransactionsContext())
                {
                    var tranModel = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);

                    if (tranModel != null)
                    {
                        tranModel.UpdatedDateTime = DateTime.Now;
                        tranModel.State = domainTransaction.State;
                        tranModel.TransactionKindStep = string.Join(',', tranModel.TransactionKindStep, domainTransaction.DataKindName);

                        if (_options.Btm.EnableTransactionTracker)
                        {
                            await _context.TransactionTrackers.AddAsync(new TransactionTracker
                            {
                                TransactionId = tranModel.TransactionId,
                                State = (int)tranModel.State,
                                UpdaterNodeKey = nodeControlManager.GetNodeKey(),
                                UpdaterStartedNodeTime = nodeControlManager.GetNodeDetail().StartProcessingDateTime,
                                AppInsertDate = DateTime.Now,
                                RequesterNodeKey = domainTransaction.SenderNodeKey ?? "---",
                                SenderNodeCreationDateTime = domainTransaction.CreateDateTime
                            });
                        }

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"Trx Tbl Updated.");
                        else
                            _logger.LogError($@"Trx Tbl failed Update.");
                    }
                    else
                        _logger.LogWarning($@"Trx doesn't exist.");

                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddIssueDocReverseTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddIssueDocRevTrx. domainTrx: {transaction.ToJson()}, trxObj: {transactionObjectString}");

                using (_context = new TransactionsContext())
                {
                    var issueTran = await _context.IssueTransaction.AsNoTracking()
                        .Where(a => a.TransactionCode == transaction.ExtraData && a.TransactionType == TransactionKind.IssueDocument)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();
                    if (issueTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == issueTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.IssueTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.Issue, transactionObject.ErrorCode, issueTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
                                tranObj.State = TransactionState.Reversed;

                            issueTran.Id = 0;
                            issueTran.IsSuccess = serviceCallValidate.IsSuccess;
                            issueTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            issueTran.TransactionType = TransactionKind.IssueDocumentReverse;
                            issueTran.InsertDate = DateTime.Now;
                            issueTran.CreateDateTime = transaction.CreateDateTime;
                            issueTran.TransactionCode = transactionObject.TransactionCode;
                            issueTran.DocNumber = transactionObject.DocNumber;
                            issueTran.RequestId = null;
                            issueTran.Message = transactionObject.Message;
                            issueTran.ErrorCode = transactionObject.ErrorCode;
                            issueTran.BaseDateTime = tranObj.InsertDate;

                            await _context.IssueTransaction.AddAsync(issueTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"Issue Tbl Updated.");
                            else
                                throw new DbUpdateException($@"Issue Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"Issue Trx Not Found: {issueTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"Issue TransactionCode Not Found: {transaction.ExtraData}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddTransferCartReverseTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddTransferCartRevTrx. domainTrx: {transaction.ToJson()}, trxObj: {transactionObjectString}");

                using (_context = new TransactionsContext())
                {
                    var cardTransferTran = await _context.TransferCardTransactions.AsNoTracking()
                        .Where(a =>
                            a.TransactionId == transaction.ExtraData &&
                            a.TransactionType == TransactionKind.PayOrder)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();

                    if (cardTransferTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == cardTransferTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.TransferCardTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.TransferCard, transaction.RsCode.ToString(), cardTransferTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
                                tranObj.State = TransactionState.Reversed;

                            cardTransferTran.Id = 0;
                            cardTransferTran.IsSuccess = serviceCallValidate.IsSuccess;
                            cardTransferTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            cardTransferTran.TransactionType = TransactionKind.PayOrderReverse;
                            cardTransferTran.InsertDate = DateTime.Now;
                            cardTransferTran.CreateDateTime = transaction.CreateDateTime;
                            cardTransferTran.RequestId = null;
                            cardTransferTran.RegistrationDate = transactionObject.RegistrationDate;
                            cardTransferTran.Amount = transactionObject.Amount;
                            cardTransferTran.TransactionDate = transactionObject.TransactionDate;
                            cardTransferTran.Error = transactionObject.Error;
                            cardTransferTran.BaseDateTime = tranObj.InsertDate;

                            await _context.TransferCardTransactions.AddAsync(cardTransferTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"TransferCard Tbl Updated.");
                            else
                                throw new DbUpdateException($@"TransferCard Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"TransferCard Trx Not Found: {cardTransferTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"TransferCard Trx Not Found: {transaction.ExtraData}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddProxyReverseTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddProxyReverseTrx. domainTrx: {domainTransaction.ToJson()}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.ProxyReverseTransaction>();
                using (_context = new TransactionsContext())
                {
                    await _context.ProxyReverseTransactions.AddAsync(new ProxyReverseTransaction
                    {
                        InsertDate = DateTime.Now,
                        RequestZone = transactionObject.ProxyZone,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestUrl = transactionObject.RequestUrl,
                        TransactionId = domainTransaction.TransactionId,
                        RequestBody = transactionObject.RequestBody,
                        ResponseBody = transactionObject.ResponseBody,
                        RequestId = domainTransaction.RequestId
                    });

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"ProxyRev Tbl Updated.");
                    else
                        _logger.LogError($@"ProxyRev Tbl failed Update.");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddIssueSecondCard(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddIssueSecondCard domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.IssueSecondaryCard>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.IssueSecondaryCardTransactions.AddAsync(new IssueSecondaryCard
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        CustomerNumber = transactionObject.CustomerNumber,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        PersianName = transactionObject.PersianName,
                        EnglishName = transactionObject.EnglishName,
                        IssueDate = transactionObject.IssueDate,
                        ExpireDate = transactionObject.ExpireDate,
                        NationalId = transactionObject.NationalId,
                        CardNumber = transactionObject.CardNumber,
                        BranchCode = transactionObject.BranchCode,
                        BranchName = transactionObject.BranchName,
                        CardGroupName = transactionObject.CardGroupName,
                        DocNumbers = transactionObject.DocNumbers,
                        DepositNumber = transactionObject.DepositNumber,
                        Crmno = transactionObject.Crmno,
                        MaknaCode = transactionObject.MaknaCode,
                        BaseDateTime = transaction.InsertDate,
                        EndPointAddress = transactionObject.EndPointAddress,
                    });

                    _logger.LogInformation($@"IssueSec DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"IssueSec Tbl Updated.");
                    else
                        _logger.LogError($@"IssueSec Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddDirectChargeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddDirectChargeTransaction domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainDirectChargingTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                        transaction.EsbResponseRsCode = transactionObject.RsCode;
                    }

                    await _context.DirectChargingTransactions.AddAsync(new DirectChargingTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        Amount = transactionObject.Amount,
                        BranchIndex = transactionObject.BranchIndex,
                        ChargeType = transactionObject.ChargeType,
                        CompanyCode = transactionObject.CompanyCode,
                        Desc = transactionObject.Desc,
                        Guid = transactionObject.Guid,
                        JwtToken = transactionObject.JwtToken,
                        MobileNumber = transactionObject.MobileNumber,
                        NationalCode = transactionObject.NationalCode,
                        PAN = transactionObject.PAN,
                        ProductId = transactionObject.ProductId,
                        ReceivedDt = transactionObject.ReceivedDt,
                        ReferenceNo = transactionObject.ReferenceNo,
                        RegionIndex = transactionObject.RegionIndex,
                        RequestDate = transactionObject.RequestDate,
                        RequestTime = transactionObject.RequestTime,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Sender = transactionObject.Sender,
                        TerminalType = transactionObject.TerminalType,
                        TopUpType = transactionObject.TopUpType,
                        TraceNo = transactionObject.TraceNo,
                        EndPointAddress = transactionObject.EndPointAddress,

                    });

                    _logger.LogInformation($@"DirectCharging DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"DirectCharging Tbl Updated.");
                    else
                        _logger.LogError($@"DirectCharging Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddDirectChargeTransactionReverse(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddDirectChargeRevTrx. domainTrx: {domainTransaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var purchase = await _context.DirectChargingTransactions.AsNoTracking()
                        .Where(a => a.Guid == domainTransaction.ExtraData && a.TransactionType == TransactionKind.DirectCharge)
                        .FirstOrDefaultAsync();

                    if (purchase != null)
                    {
                        var transaction = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == purchase.TransactionId);
                        if (transaction != null)
                        {
                            var reversePurchaseMessage = transactionObjectString.JsonDeserializeWithSafeTime<DomainDirectChargingTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.DirectTopupCharge, domainTransaction.RsCode.ToString(), purchase.InsertDate, domainTransaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess && transaction.TransactionKindStep?.SplitString(",").Length == 1)
                                transaction.State = TransactionState.Reversed;

                            purchase.Id = 0;
                            purchase.IsSuccess = serviceCallValidate.IsSuccess;
                            purchase.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode;
                            purchase.ErrorCode = reversePurchaseMessage.ErrorCode;
                            purchase.TransactionType = TransactionKind.DirectChargeReverse;
                            purchase.InsertDate = DateTime.Now;
                            purchase.CreateDateTime = domainTransaction.CreateDateTime;
                            purchase.Message = reversePurchaseMessage.Message;
                            purchase.BaseDateTime = transaction.InsertDate;
                            purchase.JwtToken = null;
                            purchase.RequestId = null;

                            await _context.DirectChargingTransactions.AddAsync(purchase);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"DirectCharging Tbl Updated.");
                            else
                                throw new DbUpdateException($"DirectCharging Tbl failed Update {domainTransaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"DirectCharging Trx Not Found: {purchase.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"DirectCharging Guid Not Found: {domainTransaction.ExtraData}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddCyberCardTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddCyberCardTransaction : {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.CyberCardTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.CyberCardTransaction.AddAsync(new CyberCardTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        ErrorCode = transactionObject.ErrorCode,
                        RsCode = domainTransaction.RsCode,
                        EndPointAddress = transactionObject.EndPointAddress
                    });

                    _logger.LogInformation($@"CyberCard DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"CyberCard Tbl Updated.");
                    else
                        _logger.LogError($@"CyberCard Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddCharityPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddCharityPaymentTransaction domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<CharityTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.CharityPaymentTransactions.AddAsync(new CharityPaymentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        Amount = transactionObject.Amount,
                        Guid = transactionObject.Guid,
                        JwtToken = transactionObject.JwtToken,
                        PAN = transactionObject.PAN,
                        ProductId = transactionObject.ProductId,
                        ReceivedDt = transactionObject.ReceivedDt,
                        ReferenceNo = transactionObject.ReferenceNo,
                        RequestDate = transactionObject.RequestDate,
                        RequestTime = transactionObject.RequestTime,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Sender = transactionObject.Sender,
                        TerminalType = transactionObject.TerminalType,
                        TraceNo = transactionObject.TraceNo,
                        CompanyCode = transactionObject.CompanyCode,
                        EndPointAddress = transactionObject.EndPointAddress,

                    });

                    _logger.LogInformation($@"CharityPayment DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"CharityPayment Tbl Updated.");
                    else
                        _logger.LogError($@"CharityPayment Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddReverseCharityPaymentTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddReverseCharityPaymentTransaction. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var charityPaymentTran = await _context.CharityPaymentTransactions.AsNoTracking()
                        .Where(a => a.TransactionId == transaction.TransactionId && a.TransactionType == TransactionKind.CharityPayment)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();

                    if (charityPaymentTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == charityPaymentTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<CharityPaymentTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.CharityPayment, transaction.RsCode.ToString(), charityPaymentTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess)
                            {
                                tranObj.State = TransactionState.Reversed;
                                tranObj.UpdatedDateTime = DateTime.Now;
                            }

                            await _context.CharityPaymentTransactions.AddAsync(new CharityPaymentTransaction
                            {
                                TransactionId = transaction.TransactionId,
                                InsertDate = DateTime.Now,
                                IsSuccess = transactionObject.IsSuccess,
                                Transaction = tranObj,
                                TransactionType = (TransactionKind)transaction.DataKind,
                                FlowIndex = transaction.Index,
                                RequestZone = null,
                                DestinationZone = transaction.RequestZone,
                                Message = transactionObject.Message,
                                CreateDateTime = transaction.CreateDateTime,
                                RequestId = transaction.RequestId,
                                BaseDateTime = tranObj.InsertDate,
                                Guid = transactionObject.Guid,
                                JwtToken = transactionObject.JwtToken,
                                ProductId = transactionObject.ProductId,
                                ReceivedDt = transactionObject.ReceivedDt,
                                ReferenceNo = transactionObject.ReferenceNo,
                                RequestDate = transactionObject.RequestDate,
                                RequestTime = transactionObject.RequestTime,
                                RsCode = transaction.RsCode,
                                ErrorCode = transactionObject.ErrorCode,
                                Sender = transactionObject.Sender,
                                TraceNo = transactionObject.TraceNo,
                            });

                            _logger.LogInformation($@"ReverseCharityPayment DbModel created TrxId:{transaction.TransactionId}");

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"CharityPaymentTransaction Tbl Updated.");
                            else
                                throw new DbUpdateException($"CharityPaymentTransaction Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"CharityPaymentTransaction Trx Not Found: {charityPaymentTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"CharityPaymentTransaction SubTrx Not Found: {transaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;

        }

        private async Task<bool> AddShopTopUpChargeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddShopTopUpChargeTransaction domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<BcpTopUpTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction =
                        await _context.Transactions.FirstOrDefaultAsync(t =>
                            t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible
                            ? domainTransaction.Irreversible
                            : transaction.Irreversible;

                    await _context.BcpTopupTransactions.AddAsync(new BcpTopupTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        Amount = transactionObject.Amount,
                        Guid = transactionObject.Guid,
                        JwtToken = transactionObject.JwtToken,
                        PAN = transactionObject.PAN,
                        ProductId = transactionObject.ProductId,
                        ReceivedDt = transactionObject.ReceivedDt,
                        ReferenceNo = transactionObject.ReferenceNo,
                        RequestDate = transactionObject.RequestDate,
                        RequestTime = transactionObject.RequestTime,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Sender = transactionObject.Sender,
                        TerminalType = transactionObject.TerminalType,
                        TraceNo = transactionObject.TraceNo,
                        TopupType = transactionObject.TopupType,
                        ChargeMobileNumber = transactionObject.ChargeMobileNumber,
                        ChargeType = transactionObject.ChargeType,
                        MobileNumber = transactionObject.MobileNumber,
                        TerminalCode = transactionObject.TerminalCode,
                        OperatorId = transactionObject.OperatorId,
                        EndPointAddress = transactionObject.EndPointAddress

                    });

                    _logger.LogInformation($@"BcpTopupTransaction DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"BcpTopupTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"BcpTopupTransaction Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddShopTopUpChargeReverseTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddShopTopUpChargeReverseTransaction. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var bcpTopupTransaction = await _context.BcpTopupTransactions.AsNoTracking()
                        .Where(a => a.TransactionId == transaction.TransactionId &&
                                    a.TransactionType == TransactionKind.ShopTopUPCharge || a.TransactionType == TransactionKind.ShopTopUPCharge_inquiry)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();

                    if (bcpTopupTransaction != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w =>
                            w.TransactionId == bcpTopupTransaction.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString
                                .JsonDeserializeWithSafeTime<BcpTopupTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId,
                                _options.Job.ReverseJobInfo.BcpTopup, transaction.RsCode.ToString(),
                                bcpTopupTransaction.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess)
                            {
                                tranObj.State = TransactionState.Reversed;
                                tranObj.UpdatedDateTime = DateTime.Now;
                            }

                            await _context.BcpTopupTransactions.AddAsync(new BcpTopupTransaction
                            {
                                TransactionId = transaction.TransactionId,
                                InsertDate = DateTime.Now,
                                IsSuccess = transactionObject.IsSuccess,
                                Transaction = tranObj,
                                TransactionType = (TransactionKind)transaction.DataKind,
                                FlowIndex = transaction.Index,
                                RequestZone = null,
                                DestinationZone = transaction.RequestZone,
                                Message = transactionObject.Message,
                                CreateDateTime = transaction.CreateDateTime,
                                RequestId = transaction.RequestId,
                                BaseDateTime = tranObj.InsertDate,
                                Guid = transactionObject.Guid,
                                JwtToken = transactionObject.JwtToken,
                                ProductId = transactionObject.ProductId,
                                ReceivedDt = transactionObject.ReceivedDt,
                                ReferenceNo = transactionObject.ReferenceNo,
                                RsCode = transaction.RsCode,
                                ErrorCode = transactionObject.ErrorCode,
                                Sender = transactionObject.Sender,
                                TraceNo = transactionObject.TraceNo,

                            });

                            _logger.LogInformation($@"ReverseBcpTopupTransaction DbModel created TrxId:{transaction.TransactionId}");

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"BcpTopupTransaction Tbl Updated.");
                            else
                                throw new DbUpdateException($"BcpTopupTransaction Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"BcpTopupTransaction Trx Not Found: {bcpTopupTransaction.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"BcpTopupTransaction SubTrx Not Found: {transaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPinChargePurchaseTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddPinChargeTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<PinChargePurchaseTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    var dateTimeNow = DateTime.Now;
                    if (transactionObject.PinChargeVouchers != null && transactionObject.PinChargeVouchers.Any())
                        foreach (var detail in transactionObject.PinChargeVouchers)
                        {
                            detail.BaseDateTime = transaction.InsertDate;
                            detail.InsertDate = dateTimeNow;
                        }

                    await _context.PinChargePurchaseTransactions.AddAsync(new PinChargePurchaseTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = dateTimeNow,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        ProductId = transactionObject.ProductId,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        MobileNumber = transactionObject.MobileNumber,
                        Count = transactionObject.Count,
                        EChargeId = transactionObject.EChargeId,
                        NationalCode = transactionObject.NationalCode,
                        ReferenceId = transactionObject.ReferenceId,
                        UserTid = transactionObject.UserTid,
                        PinChargeVouchers = transactionObject.PinChargeVouchers,
                        EndPointAddress = transactionObject.EndPointAddress
                    });
                    _logger.LogInformation($@"PinChargePurchaseTrx DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PinChargePurchaseTrx Tbl Updated.");
                    else
                        _logger.LogError($@"PinChargePurchaseTrx Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddIntegrationInstallmentPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddIntegrationInstallmentPaymentTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.InstallmentPaymentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.InstallmentPaymentTransactions.AddAsync(new InstallmentPaymentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        EffectiveDate = transactionObject.EffectiveDate,
                        FileNumber = transactionObject.FileNumber,
                        SourceAccount = transactionObject.SourceAccount,
                        TransactionCode = transactionObject.TransactionCode,
                        Type = transactionObject.Type,
                        Amount = transactionObject.Amount,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        EndPointAddress = transactionObject.EndPointAddress
                    });
                    _logger.LogInformation($@"InstallmentPay DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"InstallmentPay Tbl Updated.");
                    else
                        _logger.LogError($@"InstallmentPay Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddIntegrationInstallmentPaymentReverseTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to IntegrationInstallmentPaymentReverse domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var installmentPaymentTransaction = await _context.InstallmentPaymentTransactions.AsNoTracking()
                        .Where(a => a.TransactionId == transaction.TransactionId &&
                                    a.TransactionType == TransactionKind.IntegrationInstallmentPayment)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();

                    if (installmentPaymentTransaction != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w =>
                            w.TransactionId == installmentPaymentTransaction.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString
                                .JsonDeserializeWithSafeTime<InstallmentPaymentTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.IntegrationInstallmentPayment, transaction.RsCode.ToString(), installmentPaymentTransaction.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess)
                            {
                                tranObj.State = TransactionState.Reversed;
                                tranObj.UpdatedDateTime = DateTime.Now;
                            }

                            await _context.InstallmentPaymentTransactions.AddAsync(new InstallmentPaymentTransaction
                            {
                                TransactionId = transaction.TransactionId,
                                InsertDate = DateTime.Now,
                                IsSuccess = transactionObject.IsSuccess,
                                Transaction = tranObj,
                                TransactionType = (TransactionKind)transaction.DataKind,
                                FlowIndex = transaction.Index,
                                RequestZone = null,
                                DestinationZone = transaction.RequestZone,
                                Message = transactionObject.Message,
                                CreateDateTime = transaction.CreateDateTime,
                                RequestId = transaction.RequestId,
                                BaseDateTime = tranObj.InsertDate,
                                RsCode = transaction.RsCode,
                                ErrorCode = transactionObject.ErrorCode,
                                FileNumber = transactionObject.FileNumber
                            });

                            _logger.LogInformation($@"IntegrationInstallmentPaymentReverse DbModel created TrxId:{transaction.TransactionId}");

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"InstallmentPayment Tbl Updated.");
                            else
                                throw new DbUpdateException($"InstallmentPayment Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"InstallmentPayment Trx Not Found: {installmentPaymentTransaction.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"IntegrationInstallmentPayment SubTrx Not Found: {transaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddTransferSatnaRequestB2CTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddTransferSatnaRequestB2CTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.SatnaB2CTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.SatnaB2CTransactions.AddAsync(new SatnaB2CTransaction
                    {

                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        DetailType = transactionObject.DetailType,
                        SourceAccount = transactionObject.SourceAccount,
                        RecieverNameOrCompanyType = transactionObject.RecieverNameOrCompanyType,
                        RecieverFamilyNameOrCompanyName = transactionObject.RecieverFamilyNameOrCompanyName,
                        DestinationIban = transactionObject.DestinationIban,
                        InstructionId = transactionObject.InstructionId,
                        UserReferenceNumber = transactionObject.UserReferenceNumber,
                        Status = transactionObject.Status,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        TransactionChannel = transactionObject.TransactionChannel,
                        ErrorCode = transactionObject.ErrorCode,
                        RecieverNationalCode = transactionObject.RecieverNationalCode,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        TransactionCode = transactionObject.TransactionCode,
                        Branch = transactionObject.Branch,
                        TransactionNumber = transactionObject.TransactionNumber,
                        EndPointAddress = transactionObject.EndPointAddress,
                        IsDirectVerify = transactionObject.IsDirectVerify,
                        IsAutoVerify = transactionObject.IsAutoVerify,
                        IsNewSatna = transactionObject.IsNewSatna

                    }); _logger.LogInformation($@"SatnaB2C DbModel created TrxId:{domainTransaction.TransactionId}");

                    if (domainTransaction.IsAllSubTrxSuccess && transactionObject.IsDirectVerify)
                        transaction.State = TransactionState.Verified;

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"SatnaB2C Tbl Updated.");
                    else
                        _logger.LogError($@"SatnaB2C Tbl failed Update TrxId: {domainTransaction.TransactionId}");

                    if (result && transactionObject.IsSuccess && transactionObject.IsAutoVerify && !transactionObject.IsDirectVerify && domainTransaction.IsAllSubTrxSuccess)
                    {
                        _logger.LogInformation($@"Notify DbModel created.");

                        var notifObject = new Notification
                        {
                            Id = domainTransaction.TransactionId,
                            NotifKind = NotificationKind.satnaB2C,
                            Body = transactionObjectString,
                            RetryCount = 0,
                            InsertDate = datTimeNow,
                            RequestZone = null,
                            DestinationZone = domainTransaction.RequestZone,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            ActivationDateTime = datTimeNow.AddMilliseconds(_options.Btm.NotifCareTime),
                            RequestId = domainTransaction.RequestId,
                            BaseDateTime = transaction.InsertDate
                        };
                        result = await AddNotification(_context, notifObject);
                    }

                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPolPaymentOrderTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddPolPaymentOrderTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainPolPaymentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.PolPaymentOrderTransactions.AddAsync(new PolPaymentOrderTransaction
                    {

                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        CustomerNumber = transactionObject.CustomerNumber,
                        Identifier = transactionObject.Identifier,
                        IdentifierType = transactionObject.IdentifierType,
                        TerminalType = transactionObject.TerminalType,
                        DestIBAN = transactionObject.DestIBAN,
                        Description = transactionObject.Description,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        ErrorCode = transactionObject.ErrorCode,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        CreditorFullName = transactionObject.CreditorFullName,
                        PurposeCode = transactionObject.PurposeCode,
                        WithOutInquiry = transactionObject.WithOutInquiry,
                        EffectiveDate = transactionObject.EffectiveDate,
                        PaymentId = transactionObject.PaymentId,
                        EndPointAddress = transactionObject.EndPointAddress,

                    }); _logger.LogInformation($@"PolPaymentOrder DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PolPaymentOrder Tbl Updated.");
                    else
                        _logger.LogError($@"PolPaymentOrder Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddTransferSatnaRequestB2BTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddTransferSatnaRequestB2BTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.SatnaB2BTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.SatnaB2BTransactions.AddAsync(new SatnaB2BTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        MoneySourceAccount = transactionObject.MoneySourceAccount,
                        DestBankCode = transactionObject.DestBankCode,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        TransactionNumber = transactionObject.TransactionNumber,
                        ErrorCode = transactionObject.ErrorCode,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        Branch = transactionObject.Branch,
                        TransactionCode = transactionObject.TransactionCode,
                        EndPointAddress = transactionObject.EndPointAddress,
                        IsNewSatna = transactionObject.IsNewSatna

                    }); _logger.LogInformation($@"SatnaB2B DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"SatnaB2B Tbl Updated.");
                    else
                        _logger.LogError($@"SatnaB2B Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddCommissionTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddCommissionTransactionTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.CommissionTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.CommissionTransactions.AddAsync(new CommissionTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DocumentitemType = transactionObject.DocumentitemType,
                        DocumentitemValue = transactionObject.DocumentitemValue,
                        CommissionCode = transactionObject.CommissionCode,
                        ReceiveOrReverse = transactionObject.ReceiveOrReverse,
                        DocumentNumber = transactionObject.DocumentNumber,
                        ErrorCode = transactionObject.ErrorCode,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        TransactionCode = transactionObject.TransactionCode,
                        MetaData = transactionObject.MetaData?.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress,
                        ReturnOnlyCommissionAmount = transactionObject.ReturnOnlyCommissionAmount
                    });
                    _logger.LogInformation($@"CommissionTransaction DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"CommissionTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"CommissionTransaction Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddChargeTopupPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to Add ChargeTopupPaymentReportTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainChargeTopupPaymentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.ChargeTopupPaymentTransactions.AddAsync(new ChargeTopupPaymentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        MaskCardNumber = transactionObject.MaskCardNumber,
                        HashCardNumber = transactionObject.HashCardNumber,
                        EncryptCardNumber = transactionObject.EncryptCardNumber,
                        Email = transactionObject.Email,
                        ClientIP = transactionObject.ClientIP,
                        TransactionDate = transactionObject.TransDate,
                        Terminal = transactionObject.Terminal,
                        MerchantCode = transactionObject.MerchantCode,
                        TerminalCode = transactionObject.TerminalCode,
                        ProductCode = transactionObject.ProductCode,
                        CardAmount = transactionObject.CardAmount,
                        Mobile = transactionObject.Mobile,
                        CardHolderMobileNo = transactionObject.CardHolderMobileNo,
                        AppName = transactionObject.AppName,
                        ChargeCompany = transactionObject.ChargeCompany,
                        VerifyIndex = transactionObject.VerifyIndex,
                        SeqNumber = transactionObject.SeqNumber,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        TransDate = transactionObject.TransDate,
                        UnqReferenceNumber = transactionObject.UnqReferenceNumber,
                        EndPointAddress = transactionObject.EndPointAddress,

                    });

                    _logger.LogInformation($@"ChargeTopupPayment DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"ChargeTopupPayment Tbl Updated.");
                    else
                        _logger.LogError($@"ChargeTopupPayment Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddBillPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to Add BillPaymentTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainBillPaymentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.BillPaymentTransactions.AddAsync(new BillPaymentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = dateTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        MaskCardNumber = transactionObject.MaskCardNumber,
                        EncryptCardNumber = transactionObject.EncryptCardNumber,
                        HashCardNumber = transactionObject.HashCardNumber,
                        Email = transactionObject.Email,
                        ClientIP = transactionObject.ClientIP,
                        BillIdentificationArg = transactionObject.BillIdentificationArg,
                        PaymentIdentificationArg = transactionObject.PaymentIdentificationArg,
                        DestCommandID = transactionObject.DestCommandID,
                        Terminal = transactionObject.Terminal,
                        MerchantCode = transactionObject.MerchantCode,
                        TerminalCode = transactionObject.TerminalCode,
                        Mobile = transactionObject.Mobile,
                        TransactionDate = transactionObject.TransactionDate,
                        ErrorCode = transactionObject.ErrorCode,
                        SeqNumber = transactionObject.SeqNumber,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        TransDate = transactionObject.TransDate,
                        Amount = transactionObject.Amount,
                        AppName = transactionObject.AppName,
                        PinBlock = transactionObject.PinBlock,
                        IsUndefinedBill = transactionObject.IsUndefinedBill,
                        Track2 = transactionObject.Track2,
                        EndPointAddress = transactionObject.EndPointAddress,
                    });

                    _logger.LogInformation($@"BillPayment DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"BillPayment Tbl Updated.");
                    else
                        _logger.LogError($@"BillPayment Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddThirdPartyPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to Add ThirdPartyPaymentReportTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainThirdPartyPaymentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.ThirdPartyPaymentTransactions.AddAsync(new ThirdPartyPaymentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        InsertDate = datTimeNow,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        Message = transactionObject.Message,
                        BaseDateTime = transaction.InsertDate,
                        MaskCardNumber = transactionObject.MaskCardNumber,
                        HashCardNumber = transactionObject.HashCardNumber,
                        EncryptCardNumber = transactionObject.EncryptCardNumber,
                        Email = transactionObject.Email,
                        ClientIP = transactionObject.ClientIP,
                        TransactionDate = transactionObject.TransactionDate,
                        Terminal = transactionObject.Terminal,
                        MerchantCode = transactionObject.MerchantCode,
                        TerminalCode = transactionObject.TerminalCode,
                        CardHolderMobileNo = transactionObject.CardHolderMobileNo,
                        AppName = transactionObject.AppName,
                        Amount = transactionObject.Amount,
                        Company = transactionObject.Company,
                        ErrorCode = transactionObject.ErrorCode,
                        CompanyName = transactionObject.CompanyName,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        SeqNumber = transactionObject.SeqNumber,
                        TransDate = transactionObject.TransDate,
                        EndPointAddress = transactionObject.EndPointAddress
                    });

                    _logger.LogInformation($@"ThirdPartyPayment DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"ThirdPartyPayment Tbl Updated.");
                    else
                        _logger.LogError($@"ThirdPartyPayment Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddInstallmentOfflineTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddInstallmentOfflineTransactionTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.InstallmentPaymentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.InstallmentPaymentTransactions.AddAsync(new InstallmentPaymentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FileNumber = transactionObject.FileNumber,
                        EffectiveDate = transactionObject.EffectiveDate,
                        SourceAccount = transactionObject.SourceAccount,
                        Type = transactionObject.Type,
                        Amount = transactionObject.Amount,
                        ErrorCode = transactionObject.ErrorCode,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        TransactionCode = transactionObject.TransactionCode,
                        EndPointAddress = transactionObject.EndPointAddress

                    });
                    _logger.LogInformation($@"InstallmentOfflineTransaction DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"InstallmentOfflineTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"InstallmentOfflineTransaction Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPodTransferMoneyTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to Add PodTransferMoneyTransaction domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainPodTransferMoneyTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    if (transactionObject.ExtraInfo != null)
                    {
                        transactionObject.ExtraInfo.BaseDateTime = transaction.InsertDate;
                        transactionObject.ExtraInfo.InsertDate = dateTimeNow;
                    }

                    await _context.PodTransferMoneyTransactions.AddAsync(new PodTransferMoneyTransaction
                    {
                        SrcUserId = transactionObject.SrcUserId,
                        PodDescription = transactionObject.PodDescription,
                        Amount = transactionObject.Amount,
                        ToolCode = transactionObject.ToolCode,
                        ToolId = transactionObject.ToolId,
                        Description = transactionObject.Description,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        ErrorCode = transactionObject.ErrorCode,
                        TransferTransactionId = transactionObject.TransferTransactionId,
                        RequestDate = transactionObject.RequestDate,
                        TransferDate = transactionObject.TransferDate,
                        Status = transactionObject.Status,
                        UniqueId = transactionObject.UniqueId,
                        Type = transactionObject.Type,
                        CancelDate = transactionObject.CancelDate,
                        ProfileUserId = transactionObject.ProfileUserId,
                        UserId = transactionObject.UserId,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        EndPointAddress = transactionObject.EndPointAddress,
                        ToolCodeType = transactionObject.ToolCodeType,
                        SrcDepositNumber = transactionObject.SrcDepositNumber,
                        SrcToolCode = transactionObject.SrcToolCode,
                        SrcToolId = transactionObject.SrcToolId,
                        DetailType = transactionObject.DetailType,
                        PaymentId = transactionObject.PaymentId,
                        PodTransferMoneyExtraInfoTransactions = transactionObject.ExtraInfo,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        TransactionId = domainTransaction.TransactionId,
                        BaseDateTime = transaction.InsertDate,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        FlowIndex = domainTransaction.Index,
                        InsertDate = dateTimeNow,
                        RequestId = domainTransaction.RequestId,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        Transaction = transaction,


                    });

                    _logger.LogInformation($@"PodTransferMoneyTransaction DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PodTransferMoneyTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"PodTransferMoneyTransaction Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddEdghamInstallmentPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddEdghamInstallmentPayment Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.InstallmentPaymentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.InstallmentPaymentTransactions.AddAsync(new InstallmentPaymentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        EffectiveDate = transactionObject.EffectiveDate,
                        DocumentNumber = transactionObject.DocumentNumber,
                        TrackerId = transactionObject.TrackerId,
                        FileNumber = transactionObject.FileNumber,
                        SourceAccount = transactionObject.SourceAccount,
                        TransactionCode = transactionObject.TransactionCode,
                        Type = transactionObject.Type,
                        Amount = transactionObject.Amount,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        EndPointAddress = transactionObject.EndPointAddress,
                    });
                    _logger.LogInformation($@"InstallmentPayment DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"InstallmentPayment Tbl Updated.");
                    else
                        _logger.LogError($@"InstallmentPayment Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddCreateToGrantLoanTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to  AddCreateToGrantLoanTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.CreateToGrantLoanTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.CreateToGrantLoanTransactions.AddAsync(new CreateToGrantLoanTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        CustomerNumber = transactionObject.CustomerNumber,
                        LoanTypeCode = transactionObject.LoanTypeCode,
                        GrantAmount = transactionObject.GrantAmount,
                        ManualId = transactionObject.ManualId,
                        GrantDepositNumber = transactionObject.GrantDepositNumber,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        EndPointAddress = transactionObject.EndPointAddress,

                    }); _logger.LogInformation($@"CreateToGrantLoan DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"CreateToGrantLoan Tbl Updated.");
                    else
                        _logger.LogError($@"CreateToGrantLoan Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPodBlockAccountTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to PodBlockAccountTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.DepositStateChangesTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.DepositStateChangesTransaction.AddAsync(new DepositStateChangesTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        DueDate = transactionObject.DueDate,
                        BlockAmount = transactionObject.BlockAmount,
                        LetterCause = transactionObject.LetterCause,
                        BlockLetterNumber = transactionObject.BlockLetterNumber,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        InsertDate = DateTime.Now,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        AccountNumber = transactionObject.AccountNumber,
                        Message = transactionObject.Message,
                        Port = transactionObject.Port,
                        Organization = transactionObject.Organization,
                        BlockTypes = transactionObject.BlockTypes,
                        ErrorCode = transactionObject.ErrorCode,
                        BlockOrUnBlockLetterId = transactionObject.BlockOrUnBlockLetterId,
                        EndPointAddress = transactionObject.EndPointAddress,
                        TrackingCode = transactionObject.TrackingCode
                    });

                    _logger.LogInformation($@"PodBlockAccountTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PodBlockAccountTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"PodBlockAccountTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPodUnblockCustomerAccount(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to PodUnblockAccountTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.DepositStateChangesTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.DepositStateChangesTransaction.AddAsync(new DepositStateChangesTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        BlockAmount = transactionObject.BlockAmount,
                        LetterCause = transactionObject.LetterCause,
                        LetterNumber = transactionObject.LetterNumber,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        InsertDate = DateTime.Now,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        BlockLetterNumber = transactionObject.BlockLetterNumber,
                        BlockOrUnBlockLetterId = transactionObject.BlockOrUnBlockLetterId,
                        Message = transactionObject.Message,
                        AccountNumber = transactionObject.AccountNumber,
                        Port = transactionObject.Port,
                        Organization = transactionObject.Organization,
                        ErrorCode = transactionObject.ErrorCode,
                        EndPointAddress = transactionObject.EndPointAddress,
                        TrackingCode = transactionObject.TrackingCode
                    });

                    _logger.LogInformation($@"PodUnblockAccountTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PodUnblockAccountTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"PodUnblockAccountTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> ReversePodBlockAccount(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddPodBlockAccountRevTrx. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var podBlockAccountTran = await _context.DepositStateChangesTransaction.AsNoTracking()
                        .Where(e => e.TransactionId == transaction.TransactionId && e.TransactionType == TransactionKind.PodBlockAccount)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();
                    if (podBlockAccountTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == podBlockAccountTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DepositStateChangesTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.PodBlockAccount, transaction.RsCode.ToString(), podBlockAccountTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess)
                            {
                                tranObj.State = TransactionState.Reversed;
                                tranObj.UpdatedDateTime = DateTime.Now;
                            }

                            podBlockAccountTran.Id = 0;
                            podBlockAccountTran.IsSuccess = serviceCallValidate.IsSuccess;
                            podBlockAccountTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            podBlockAccountTran.TransactionType = TransactionKind.PodBlockAccountReverse;
                            podBlockAccountTran.InsertDate = DateTime.Now;
                            podBlockAccountTran.CreateDateTime = transaction.CreateDateTime;
                            podBlockAccountTran.RequestId = transaction.RequestId;
                            podBlockAccountTran.Message = transactionObject.Message;
                            podBlockAccountTran.ErrorCode = transactionObject.ErrorCode;
                            podBlockAccountTran.BaseDateTime = tranObj.InsertDate;
                            podBlockAccountTran.TransactionId = transaction.TransactionId;
                            podBlockAccountTran.BlockLetterNumber = transactionObject.BlockLetterNumber;
                            podBlockAccountTran.BlockOrUnBlockLetterId = transactionObject.BlockOrUnBlockLetterId;
                            podBlockAccountTran.AccountNumber = transactionObject.AccountNumber;
                            podBlockAccountTran.Port = transactionObject.Port;
                            podBlockAccountTran.Organization = transactionObject.Organization;
                            podBlockAccountTran.TrackingCode = transactionObject.TrackingCode;

                            await _context.DepositStateChangesTransaction.AddAsync(podBlockAccountTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"DepositStateChanges Tbl Updated.");
                            else
                                throw new DbUpdateException($"DepositStateChanges Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"DepositStateChanges Trx Not Found: {podBlockAccountTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"DepositStateChanges TransactionId Not Found: {transaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> ReversePodUnblockCustomerAccount(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddPodUnblockCustomerAccountRevTrx. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var podUnBlockAccountTran = await _context.DepositStateChangesTransaction.AsNoTracking()
                        .Where(e => e.TransactionId == transaction.TransactionId && e.TransactionType == TransactionKind.PodUnblockCustomerAccount)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();
                    if (podUnBlockAccountTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == podUnBlockAccountTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DepositStateChangesTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.PodUnblockCustomerAccount, transaction.RsCode.ToString(), podUnBlockAccountTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess)
                            {
                                tranObj.State = TransactionState.Reversed;
                                tranObj.UpdatedDateTime = DateTime.Now;
                            }

                            podUnBlockAccountTran.Id = 0;
                            podUnBlockAccountTran.IsSuccess = serviceCallValidate.IsSuccess;
                            podUnBlockAccountTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            podUnBlockAccountTran.TransactionType = TransactionKind.PodUnblockCustomerAccountReverse;
                            podUnBlockAccountTran.InsertDate = DateTime.Now;
                            podUnBlockAccountTran.CreateDateTime = transaction.CreateDateTime;
                            podUnBlockAccountTran.RequestId = transaction.RequestId;
                            podUnBlockAccountTran.Message = transactionObject.Message;
                            podUnBlockAccountTran.ErrorCode = transactionObject.ErrorCode;
                            podUnBlockAccountTran.BaseDateTime = tranObj.InsertDate;
                            podUnBlockAccountTran.TransactionId = transaction.TransactionId;
                            podUnBlockAccountTran.BlockLetterNumber = transactionObject.BlockLetterNumber;
                            podUnBlockAccountTran.BlockOrUnBlockLetterId = transactionObject.BlockOrUnBlockLetterId;
                            podUnBlockAccountTran.AccountNumber = transactionObject.AccountNumber;
                            podUnBlockAccountTran.Organization = transactionObject.Organization;
                            podUnBlockAccountTran.TrackingCode = transactionObject.TrackingCode;

                            await _context.DepositStateChangesTransaction.AddAsync(podUnBlockAccountTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"DepositStateChanges Tbl Updated.");
                            else
                                throw new DbUpdateException($"DepositStateChanges Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"DepositStateChanges Trx Not Found: {podUnBlockAccountTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"DepositStateChanges TransactionId Not Found: {transaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddBillPaymentReverseTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddBillPayRevTrx. domainTrx: {transaction.ToJson()}, trxObj: {transactionObjectString}");

                using (_context = new TransactionsContext())
                {
                    var billTran = await _context.BillPaymentTransactions.AsNoTracking()
                        .Where(a =>
                            a.TransactionId == transaction.ExtraData &&
                            a.TransactionType == TransactionKind.BillPayment)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();

                    if (billTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == billTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainBillPaymentTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.BillPayment, transaction.RsCode.ToString(), billTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
                                tranObj.State = TransactionState.Reversed;

                            billTran.Id = 0;
                            billTran.IsSuccess = serviceCallValidate.IsSuccess;
                            billTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            billTran.TransactionType = TransactionKind.BillPaymentReverse;
                            billTran.InsertDate = DateTime.Now;
                            billTran.CreateDateTime = transaction.CreateDateTime;
                            billTran.RequestId = null;
                            billTran.TransactionDate = transactionObject.TransactionDate;
                            billTran.ErrorCode = transactionObject.ErrorCode;
                            billTran.BaseDateTime = tranObj.InsertDate;
                            billTran.ReferenceNumber = transactionObject.ReferenceNumber;
                            billTran.SeqNumber = transactionObject.SeqNumber;
                            billTran.Message = transactionObject.Message;

                            await _context.BillPaymentTransactions.AddAsync(billTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"BillPay Tbl Updated.");
                            else
                                throw new DbUpdateException($@"BillPay Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"BillPay Trx Not Found: {billTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"BillPay Trx Not Found: {transaction.ExtraData}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddChargeCardPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to Add ChargeCardTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainChargeCardTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.ChargeCardTransactions.AddAsync(new ChargeCardTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = dateTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        MaskCardNumber = transactionObject.MaskCardNumber,
                        EncryptCardNumber = transactionObject.EncryptCardNumber,
                        HashCardNumber = transactionObject.HashCardNumber,
                        Email = transactionObject.Email,
                        ClientIP = transactionObject.ClientIP,
                        DestCommandID = transactionObject.DestCommandID,
                        Terminal = transactionObject.Terminal,
                        MerchantCode = transactionObject.MerchantCode,
                        TerminalCode = transactionObject.TerminalCode,
                        Mobile = transactionObject.Mobile,
                        TransactionDate = transactionObject.TransactionDate,
                        SeqNumber = transactionObject.SeqNumber,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        TransDate = transactionObject.TransDate,
                        CardAmount = transactionObject.CardAmount,
                        CardPin = transactionObject.CardPin,
                        CardSerial = transactionObject.CardSerial,
                        CardRealAmount = transactionObject.CardRealAmount,
                        SeqCounter = transactionObject.SeqCounter,
                        VoucherType = transactionObject.VoucherType,
                        EndPointAddress = transactionObject.EndPointAddress
                    });

                    _logger.LogInformation($@"ChargeCard DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"ChargeCard Tbl Updated.");
                    else
                        _logger.LogError($@"ChargeCard Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddChargeCardPaymentReverseTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddChargeCardRevTrx. domainTrx: {transaction.ToJson()}, trxObj: {transactionObjectString}");

                using (_context = new TransactionsContext())
                {
                    var chargeTran = await _context.ChargeCardTransactions.AsNoTracking()
                        .Where(a =>
                            a.TransactionId == transaction.ExtraData &&
                            a.TransactionType == TransactionKind.ChargeCard)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();

                    if (chargeTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == chargeTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainBillPaymentTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.BillPayment, transaction.RsCode.ToString(), chargeTran.InsertDate, transaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
                                tranObj.State = TransactionState.Reversed;

                            chargeTran.Id = 0;
                            chargeTran.IsSuccess = serviceCallValidate.IsSuccess;
                            chargeTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            chargeTran.TransactionType = TransactionKind.ChargeCardReverse;
                            chargeTran.InsertDate = DateTime.Now;
                            chargeTran.CreateDateTime = transaction.CreateDateTime;
                            chargeTran.RequestId = null;
                            chargeTran.TransactionDate = transactionObject.TransactionDate;
                            chargeTran.ErrorCode = transactionObject.ErrorCode;
                            chargeTran.BaseDateTime = tranObj.InsertDate;
                            chargeTran.ReferenceNumber = transactionObject.ReferenceNumber;
                            chargeTran.SeqNumber = transactionObject.SeqNumber;
                            chargeTran.Message = transactionObject.Message;

                            await _context.ChargeCardTransactions.AddAsync(chargeTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"ChargeCard Tbl Updated.");
                            else
                                throw new DbUpdateException($@"ChargeCard Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"ChargeCard Trx Not Found: {chargeTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"ChargeCard Trx Not Found: {transaction.ExtraData}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddFinalizePromissoryTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddFinalizePromissoryTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainFinalizePublishPromissoryTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.FinalizePublishPromissoryTransactions.AddAsync(new FinalizePublishPromissoryTransaction
                    {

                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        ErrorCode = transactionObject.ErrorCode,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        PaymentId = transactionObject.PaymentId,
                        MultiSignedPdf = transactionObject.MultiSignedPdf,
                        PromissoryId = transactionObject.PromissoryId,
                        SaftehRequestId = transactionObject.SaftehRequestId,
                        SignedPdf = transactionObject.SignedPdf,
                        ClientInfo = transactionObject.ClientInfo,
                        EndPointAddress = transactionObject.EndPointAddress

                    }); _logger.LogInformation($@"FinalizePromissory DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"FinalizePromissory Tbl Updated.");
                    else
                        _logger.LogError($@"FinalizePromissory Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddFinalizePromissoryV3Transaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddFinalizePromissoryV3Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainFinalizePromissoryV3Transaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.FinalizePromissoryV3Transactions.AddAsync(new FinalizePromissoryV3Transaction
                    {

                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        ErrorCode = transactionObject.ErrorCode,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        PaymentId = transactionObject.PaymentId,
                        SaftehRequestId = transactionObject.SaftehRequestId,
                        SignedIssuePdf = transactionObject.SignedIssuePdf,
                        ClientInfo = transactionObject.ClientInfo,
                        EndPointAddress = transactionObject.EndPointAddress,
                        PromissoryId = transactionObject.PromissoryId,
                        MultiSignedIssuePdf = transactionObject.MultiSignedIssuePdf
                    });

                    _logger.LogInformation($@"FinalizePromissoryV3 DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"FinalizePromissoryV3 Tbl Updated.");
                    else
                        _logger.LogError($@"FinalizePromissoryV3 Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddFinalizePromissoryHovitaV3Transaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddFinalizePromissoryHovitaV3Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainFinalizePromissoryHovitaV3Transaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.FinalizePromissoryHovitaV3Transactions.AddAsync(new FinalizePromissoryHovitaV3Transaction
                    {

                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        ErrorCode = transactionObject.ErrorCode,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        PaymentId = transactionObject.PaymentId,
                        SaftehRequestId = transactionObject.SaftehRequestId,
                        PromissoryId = transactionObject.PromissoryId,
                        MultiSignedPdf = transactionObject.MultiSignedPdf,
                        SignedPdf = transactionObject.SignedPdf,
                        UnSignedPdf = transactionObject.UnSignedPdf,
                        ClientInfo = transactionObject.ClientInfo,
                        EndPointAddress = transactionObject.EndPointAddress

                    });

                    _logger.LogInformation($@"FinalizePromissoryHovitaV3 DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"FinalizePromissoryHovitaV3 Tbl Updated.");
                    else
                        _logger.LogError($@"FinalizePromissoryHovitaV3 Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPaymentAndIssueThirdPartyInsuranceTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to  AddPaymentAndIssueThirdPartyInsuranceTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.PaymentAndIssueThirdPartyInsuranceTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.PaymentAndIssueThirdPartyInsuranceTransactions.AddAsync(new PaymentAndIssueThirdPartyInsuranceTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        ErrorCode = transactionObject.ErrorCode,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        Amount = transactionObject.Amount,
                        PaymentId = transactionObject.PaymentId,
                        DestCommandID = transactionObject.DestCommandID,
                        CardNumber = transactionObject.CardNumber,
                        BillIdentificationArg = transactionObject.BillIdentificationArg,
                        PaymentIdentificationArg = transactionObject.PaymentIdentificationArg,
                        Terminal = transactionObject.Terminal,
                        SeqNumber = transactionObject.SeqNumber,
                        RefrenceNumber = transactionObject.RefrenceNumber,
                        TransDate = transactionObject.TransDate,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        EndPointAddress = transactionObject.EndPointAddress
                    }); _logger.LogInformation($@"PaymentAndIssueThirdPartyInsurance DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PaymentAndIssueThirdPartyInsurance Tbl Updated.");
                    else
                        _logger.LogError($@"PaymentAndIssueThirdPartyInsurance Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddGetFollowCdTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddGetFollowCdTransactionTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainGetFollowCdTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.GetFollowCdTransactions.AddAsync(new GetFollowCdTransaction
                    {

                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        ErrorCode = transactionObject.ErrorCode,
                        FlowIndex = domainTransaction.Index,
                        //RequestZone = Enum.Parse<ActiveMqQueueName>(domainTransaction.RequestZone),
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        AccountNature = transactionObject.AccountNature,
                        AccountState = transactionObject.AccountState,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        AccountType = transactionObject.AccountType,
                        BankCode = transactionObject.BankCode,
                        DepositType = transactionObject.DepositType,
                        FollowCodeRequest = transactionObject.FollowCodeRequest,
                        FollowCodeResponse = transactionObject.FollowCodeResponse,
                        LegalId = transactionObject.LegalId,
                        NationalCd = transactionObject.NationalCd,
                        OpenDate = transactionObject.OpenDate,
                        ShahabCd = transactionObject.ShahabCd,
                        ShebaId = transactionObject.ShebaId,
                        EndPointAddress = transactionObject.EndPointAddress

                    });
                    _logger.LogInformation($@"GetFollowCdDbModelCreatedTrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"GetFollowCdTblUpdated.");
                    else
                        _logger.LogError($@"GetFollowCdTblFailedUpdateTrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddScoreUsageTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to ScoreUsageTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainScoreUsageTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.ScoreUsageTransactions.AddAsync(new ScoreUsageTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        ErrorCode = transactionObject.ErrorCode,
                        DepositNumber = transactionObject.DepositNumber,
                        FileNumber = transactionObject.FileNumber,
                        FromDate = transactionObject.FromDate,
                        Score = transactionObject.Score,
                        ToDate = transactionObject.ToDate,
                        TransactionCode = transactionObject.TransactionCode,
                        EndPointAddress = transactionObject.EndPointAddress,
                    });
                    _logger.LogInformation($@"ScoreUsageTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"ScoreUsageTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"ScoreUsageTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddSatnaFileTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to SatnaFileTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.FileTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.FileTransactions.AddAsync(new FileTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        FileUniqueIdentifier = transactionObject.FileUniqueIdentifier,
                        SenderDepositNumber = transactionObject.SenderDepositNumber,
                        SenderCustomerNumber = transactionObject.SenderCustomerNumber,
                        TransactionCode = transactionObject.TransactionCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        ErrorCode = transactionObject.ErrorCode,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        BaseDateTime = transaction.InsertDate,
                        RequestId = domainTransaction.RequestId,
                        FlowIndex = domainTransaction.Index,
                        DestinationZone = domainTransaction.RequestZone,
                        EndPointAddress = transactionObject.EndPointAddress
                    });
                    _logger.LogInformation($@"SatnaFileTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"SatnaFileTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"SatnaFileTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPayaFileTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to PayaFileTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.FileTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.FileTransactions.AddAsync(new FileTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        FileUniqueIdentifier = transactionObject.FileUniqueIdentifier,
                        TransferMoneyBillNumber = transactionObject.TransferMoneyBillNumber,
                        TransactionCode = transactionObject.TransactionCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        ErrorCode = transactionObject.ErrorCode,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        BaseDateTime = transaction.InsertDate,
                        RequestId = domainTransaction.RequestId,
                        FlowIndex = domainTransaction.Index,
                        DestinationZone = domainTransaction.RequestZone,
                        EndPointAddress = transactionObject.EndPointAddress,
                    });
                    _logger.LogInformation($@"PayaFileTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PayaFileTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"PayaFileTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddGroupPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to GroupPaymentTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.GroupPaymentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.GroupPaymentTransactions.AddAsync(new GroupPaymentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = transactionObject.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        IsSuccess = transactionObject.RsCode == 1,
                        Message = transactionObject.Message,
                        CustomerNumber = transactionObject.CustomerNumber,
                        JobState = transactionObject.JobState,
                        RetryCount = 0,
                        LineCount = transactionObject.LineCount,
                        ErrorCount = transactionObject.ErrorCount,
                        SourceDeposit = transactionObject.SourceDeposit,
                        RefundDeposit = transactionObject.RefundDeposit,
                        DiscountPercent = transactionObject.DiscountPercent,
                        SourceDepositCommission = transactionObject.SourceDepositCommission,
                        SourceFilePath = transactionObject.SourceFilePath,
                        FileName = transactionObject.FileName,
                        ProgressState = transactionObject.ProgressState,
                        EndPointAddress = transactionObject.EndPointAddress,
                        RecordErrorsList = transactionObject.RecordErrorsList,
                        IsAutoVerify = transactionObject.IsAutoVerify,
                        AutoContinue = transactionObject.AutoContinue,
                        ThresholdAmount = transactionObject.ThresholdAmount,
                        TotalAmount = transactionObject.TotalAmount,
                        Description = transactionObject.Description,
                        Billnumber = transactionObject.Billnumber
                    });

                    _logger.LogInformation($@"GroupPaymentTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"GroupPaymentTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"GroupPaymentTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }
        private async Task<bool> UpdateGroupPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to UpdateTrx and GroupPaymentTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.GroupPaymentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var tranModel = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    var groupPaymentTranModel = await _context.GroupPaymentTransactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (tranModel != null)
                    {
                        tranModel.UpdatedDateTime = DateTime.Now;
                        tranModel.EsbResponseRsCode = domainTransaction.RsCode;
                        tranModel.State = domainTransaction.State;

                    }
                    if (groupPaymentTranModel != null)
                    {
                        groupPaymentTranModel.RsCode = transactionObject.RsCode;
                        groupPaymentTranModel.Message = transactionObject.Message;
                        groupPaymentTranModel.ProgressState = transactionObject.ProgressState;
                    }

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Trx Tbl Updated.");
                    else
                        _logger.LogError($@"Trx Tbl failed Update.");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddFullBlockingAccount(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to FullBlockingAccountTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.DepositStateChangesTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.DepositStateChangesTransaction.AddAsync(new DepositStateChangesTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        AccountNumber = transactionObject.AccountNumber,
                        DueDate = transactionObject.DueDate,
                        LetterNumber = transactionObject.LetterNumber,
                        Organization = transactionObject.Organization,
                        TransactionCode = transactionObject.TransactionCode,
                        PersonType = transactionObject.PersonType,
                        PersonCode = transactionObject.PersonCode,
                        BlockAmount = transactionObject.BlockAmount,
                        BlockedAmount = transactionObject.BlockedAmount,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        BlockLetterNumber = transactionObject.BlockLetterNumber,
                        LetterCause = transactionObject.LetterCause,
                        BlockTypes = transactionObject.BlockTypes,
                        BlockOrUnBlockLetterId = transactionObject.BlockOrUnBlockLetterId,
                        Port = transactionObject.Port,
                        EndPointAddress = transactionObject.EndPointAddress,
                    });
                    _logger.LogInformation($@"FullBlockingAccountTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"FullBlockingAccountTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"FullBlockingAccountTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddFullUnBlockingAccount(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to FullUnBlockingAccountTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.DepositStateChangesTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.DepositStateChangesTransaction.AddAsync(new DepositStateChangesTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        AccountNumber = transactionObject.AccountNumber,
                        DueDate = transactionObject.DueDate,
                        LetterNumber = transactionObject.LetterNumber,
                        Organization = transactionObject.Organization,
                        TransactionCode = transactionObject.TransactionCode,
                        PersonType = transactionObject.PersonType,
                        PersonCode = transactionObject.PersonCode,
                        BlockAmount = transactionObject.BlockAmount,
                        BlockedAmount = transactionObject.BlockedAmount,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        BlockLetterNumber = transactionObject.BlockLetterNumber,
                        LetterCause = transactionObject.LetterCause,
                        BlockTypes = transactionObject.BlockTypes,
                        BlockOrUnBlockLetterId = transactionObject.BlockOrUnBlockLetterId,
                        Port = transactionObject.Port,
                        EndPointAddress = transactionObject.EndPointAddress,

                    });
                    _logger.LogInformation($@"FullUnBlockingAccountTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"FullUnBlockingAccountTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"FullUnBlockingAccountTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddCancelTransferPayaTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to CancelTransferPayaTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<CancelTransferPayaTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.CancelTransferPayaTransaction.AddAsync(new CancelTransferPayaTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        EndToEndId = transactionObject.EndToEndId,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        EndPointAddress = transactionObject.EndPointAddress,
                    });
                    _logger.LogInformation($@"CancelTransferPayaTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"CancelTransferPayaTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"CancelTransferPayaTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddCancelTransferSatnaTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to CancelTransferPayaTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<CancelTransferPayaTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.CancelTransferPayaTransaction.AddAsync(new CancelTransferPayaTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        ErrorCode = transactionObject.ErrorCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        EndPointAddress = transactionObject.EndPointAddress,
                    });
                    _logger.LogInformation($@"CancelTransferPayaTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"CancelTransferPayaTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"CancelTransferPayaTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddCurrencyExchangeRequestAndGetResponseTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddCurrencyExchangeRequestAndGetResponseTransaction domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<CurrencyExchangeTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.CurrencyExchangeTransactions.AddAsync(new CurrencyExchangeRequestAndGetResponseTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = DateTime.Now,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        ExchangeType = transactionObject.ExchangeType,
                        ReceivedExchangeRate = transactionObject.ReceivedExchangeRate,
                        PaymentExchangeRate = transactionObject.PaymentExchangeRate,
                        ReceivedCurrencyAmount = transactionObject.ReceivedCurrencyAmount,
                        PaymentCurrencyAmount = transactionObject.PaymentCurrencyAmount,
                        SourceReceivedType = transactionObject.SourceReceivedType,
                        SourcePaymentType = transactionObject.SourcePaymentType,
                        SourceReceivedNumber = transactionObject.SourceReceivedNumber,
                        SourcePaymentNumber = transactionObject.SourcePaymentNumber,
                        BranchCode = transactionObject.BranchCode,
                        TransactionCode = transactionObject.TransactionCode,
                        EndPointAddress = transactionObject.EndPointAddress,
                        MetaData = transactionObject.MetaData?.EncryptText(_options.Esb.SymmetricKey)
                    });

                    _logger.LogInformation($@"CurrencyExchangeRequestAndGetResponseTransactions DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"CurrencyExchangeRequestAndGetResponseTransactions Tbl Updated.");
                    else
                        _logger.LogError($@"CurrencyExchangeRequestAndGetResponseTransactions Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        //private async Task<bool> AddCurrencyExchangeRequestAndGetResponseReverseTransaction(DomainTransaction transaction, string transactionObjectString)
        //{
        //    bool result;
        //    try
        //    {
        //        _logger.LogInformation($@"Try to AddCurrencyExchangeRequestAndGetResponseReverseTransaction. domainTrx: {transaction.ToJson()}, trxObj: {transactionObjectString}");

        //        using (_context = new TransactionsContext())
        //        {
        //            var currencyExchangeRequestAndGetResponseTransaction = await _context.CurrencyExchangeRequestAndGetResponseTransactions.AsNoTracking()
        //                .Where(a => a.TransactionCode == transaction.ExtraData && a.TransactionType == TransactionKind.CurrencyExchangeRequestAndGetResponse)
        //                .OrderByDescending(o => o.Id)
        //                .FirstOrDefaultAsync();
        //            if (currencyExchangeRequestAndGetResponseTransaction != null)
        //            {
        //                var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == currencyExchangeRequestAndGetResponseTransaction.TransactionId);
        //                if (tranObj != null)
        //                {
        //                    var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.CurrencyExchangeTransaction>();

        //                    var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.Issue, transactionObject.ErrorCode, currencyExchangeRequestAndGetResponseTransaction.InsertDate, transaction.CreateDateTime);

        //                    if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
        //                        tranObj.State = TransactionState.Reversed;

        //                    currencyExchangeRequestAndGetResponseTransaction.Id = 0;
        //                    currencyExchangeRequestAndGetResponseTransaction.IsSuccess = serviceCallValidate.IsSuccess;
        //                    currencyExchangeRequestAndGetResponseTransaction.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
        //                    currencyExchangeRequestAndGetResponseTransaction.TransactionType = TransactionKind.CurrencyExchangeRequestAndGetResponseReverse;
        //                    currencyExchangeRequestAndGetResponseTransaction.InsertDate = DateTime.Now;
        //                    currencyExchangeRequestAndGetResponseTransaction.CreateDateTime = transaction.CreateDateTime;
        //                    currencyExchangeRequestAndGetResponseTransaction.TransactionCode = transactionObject.TransactionCode;
        //                    currencyExchangeRequestAndGetResponseTransaction.RequestId = null;
        //                    currencyExchangeRequestAndGetResponseTransaction.Message = transactionObject.Message;
        //                    currencyExchangeRequestAndGetResponseTransaction.ErrorCode = transactionObject.ErrorCode;
        //                    currencyExchangeRequestAndGetResponseTransaction.BaseDateTime = tranObj.InsertDate;

        //                    await _context.CurrencyExchangeRequestAndGetResponseTransactions.AddAsync(currencyExchangeRequestAndGetResponseTransaction);

        //                    result = await _context.SaveChangesAsync() > 0;

        //                    if (result)
        //                        _logger.LogInformation($@"CurrencyExchangeRequestAndGetResponseTransactions Tbl Updated.");
        //                    else
        //                        throw new DbUpdateException($@"CurrencyExchangeRequestAndGetResponseTransactions Tbl failed Update {transaction.TransactionId}");
        //                }
        //                else
        //                    throw new NullReferenceException($@"CurrencyExchangeRequestAndGetResponse Trx Not Found: {currencyExchangeRequestAndGetResponseTransaction.TransactionId}");
        //            }
        //            else
        //                throw new NullReferenceException($@"CurrencyExchangeRequestAndGetResponse TransactionCode Not Found: {transaction.ExtraData}");
        //        }
        //    }
        //    catch (NullReferenceException exception)
        //    {
        //        _logger.LogWarning(exception, exception.Message);
        //        throw new NullReferenceException(exception.Message);
        //    }
        //    catch (Exception exception)
        //    {
        //        _logger.LogError(exception, exception.Message);
        //        throw;
        //    }
        //    finally
        //    {
        //        _context.Dispose();
        //    }
        //    _logger.LogInformation($@"Res: {result}.");
        //    return result;
        //}

        private async Task<bool> AddIPGTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddIPGTransaction domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<IPGTransaction>();

                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    var dateTimeNow = DateTime.Now;

                    transaction.EsbResponseRsCode = domainTransaction.RsCode;
                    transactionObject.RsCode = domainTransaction.RsCode;
                    transactionObject.CreateDateTime = dateTimeNow;
                    transactionObject.InsertDate = dateTimeNow;
                    transactionObject.CreateDateTime = dateTimeNow;
                    transactionObject.DestinationZone = domainTransaction.RequestZone;
                    transactionObject.BaseDateTime = transaction.InsertDate;
                    transactionObject.RequestId = domainTransaction.RequestId;

                    if (domainTransaction.ExtraData == TransactionKind.CardInformation.ToString())
                        foreach (var item in transactionObject?.IPGCardInfoDetails)
                        {
                            item.BaseDateTime = transaction.InsertDate;
                            item.RequestId = domainTransaction.RequestId;
                            item.FlowIndex = domainTransaction.Index;
                            item.RequestZone = null;
                            item.DestinationZone = domainTransaction.RequestZone;
                            item.CreateDateTime = domainTransaction.CreateDateTime;
                            item.EndPointAddress = transactionObject.EndPointAddress;
                        }
                    else if (domainTransaction.ExtraData == TransactionKind.PayOrder.ToString())
                        foreach (var item in transactionObject?.IPGTransferCardDetails)
                        {
                            item.BaseDateTime = transaction.InsertDate;
                            item.RequestId = domainTransaction.RequestId;
                            item.FlowIndex = domainTransaction.Index;
                            item.RequestZone = null;
                            item.DestinationZone = domainTransaction.RequestZone;
                            item.CreateDateTime = domainTransaction.CreateDateTime;
                            item.EndPointAddress = transactionObject.EndPointAddress;
                        }
                    else if (domainTransaction.ExtraData == TransactionKind.InstallmentPaymentConfirmation.ToString() || domainTransaction.ExtraData == TransactionKind.IPGInstallmentPayment.ToString())
                    {
                        foreach (var item in transactionObject?.IPGInstallmentPaymentDetails)
                        {
                            item.BaseDateTime = transaction.InsertDate;
                            item.RequestId = domainTransaction.RequestId;
                            item.FlowIndex = domainTransaction.Index;
                            item.RequestZone = null;
                            item.DestinationZone = domainTransaction.RequestZone;
                            item.CreateDateTime = domainTransaction.CreateDateTime;
                            item.EndPointAddress = transactionObject.EndPointAddress;
                        }
                    }
                    else if (domainTransaction.ExtraData == TransactionKind.GetBalance.ToString())
                    {
                        foreach (var item in transactionObject?.IPGGetBalanceDetails)
                        {
                            item.BaseDateTime = transaction.InsertDate;
                            item.RequestId = domainTransaction.RequestId;
                            item.FlowIndex = domainTransaction.Index;
                            item.RequestZone = null;
                            item.DestinationZone = domainTransaction.RequestZone;
                            item.CreateDateTime = domainTransaction.CreateDateTime;
                            item.EndPointAddress = transactionObject.EndPointAddress;
                        }
                    }
                    else if (domainTransaction.ExtraData == TransactionKind.AccountInformation.ToString())
                    {
                        foreach (var item in transactionObject?.IPGGetAccountInformationDetails)
                        {
                            item.BaseDateTime = transaction.InsertDate;
                            item.RequestId = domainTransaction.RequestId;
                            item.FlowIndex = domainTransaction.Index;
                            item.RequestZone = null;
                            item.DestinationZone = domainTransaction.RequestZone;
                            item.CreateDateTime = domainTransaction.CreateDateTime;
                            item.EndPointAddress = transactionObject.EndPointAddress;
                        }
                    }
                    else if (domainTransaction.ExtraData == TransactionKind.TransferToAccount.ToString())
                    {
                        foreach (var item in transactionObject?.IPGTransferFromCardToAccountDetails)
                        {
                            item.BaseDateTime = transaction.InsertDate;
                            item.RequestId = domainTransaction.RequestId;
                            item.FlowIndex = domainTransaction.Index;
                            item.RequestZone = null;
                            item.DestinationZone = domainTransaction.RequestZone;
                            item.CreateDateTime = domainTransaction.CreateDateTime;
                            item.EndPointAddress = transactionObject.EndPointAddress;
                        }
                    }
                    else if (domainTransaction.ExtraData == TransactionKind.GetStatement.ToString())
                    {
                        foreach (var item in transactionObject?.IPGGetStatementDetails)
                        {
                            item.BaseDateTime = transaction.InsertDate;
                            item.RequestId = domainTransaction.RequestId;
                            item.FlowIndex = domainTransaction.Index;
                            item.RequestZone = null;
                            item.DestinationZone = domainTransaction.RequestZone;
                            item.CreateDateTime = domainTransaction.CreateDateTime;
                            item.EndPointAddress = transactionObject.EndPointAddress;
                        }
                    }
                    else if (domainTransaction.ExtraData == TransactionKind.BillPayment.ToString())
                    {
                        foreach (var item in transactionObject?.IPGBillPaymentDetails)
                        {
                            item.BaseDateTime = transaction.InsertDate;
                            item.RequestId = domainTransaction.RequestId;
                            item.FlowIndex = domainTransaction.Index;
                            item.RequestZone = null;
                            item.DestinationZone = domainTransaction.RequestZone;
                            item.CreateDateTime = domainTransaction.CreateDateTime;
                            item.EndPointAddress = transactionObject.EndPointAddress;
                        }
                    }
                    else if (domainTransaction.ExtraData == TransactionKind.ChargeCard.ToString())
                    {
                        foreach (var item in transactionObject?.IPGChargeCardDetails)
                        {
                            item.BaseDateTime = transaction.InsertDate;
                            item.RequestId = domainTransaction.RequestId;
                            item.FlowIndex = domainTransaction.Index;
                            item.RequestZone = null;
                            item.DestinationZone = domainTransaction.RequestZone;
                            item.CreateDateTime = domainTransaction.CreateDateTime;
                            item.EndPointAddress = transactionObject.EndPointAddress;
                        }
                    }

                    await _context.IPGTransactions.AddAsync(transactionObject);

                    _logger.LogInformation($@"IPG DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"IPG Tbl Updated.");
                    else
                        _logger.LogError($@"IPG Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddCompleteSettlementTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to CompleteSettlementTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainCompleteSettlementTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed,

                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.CompleteSettlementTransactions.AddAsync(new CompleteSettlementTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        BranchCode = transactionObject.BranchCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        ErrorCode = transactionObject.ErrorCode,
                        UserId = transactionObject.UserId,
                        EndPointAddress = transactionObject.EndPointAddress,
                        SettlementStatus = transactionObject.SettlementStatus,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        PaymentId = transactionObject.PaymentId,
                        ToolCode = transactionObject.ToolCode,
                        DestinationToolId = transactionObject.DestinationToolId,
                        Amount = transactionObject.Amount,
                        DoneDate = transactionObject.DoneDate,
                        SettlementId = transactionObject.SettlementId,
                        SourceToolId = transactionObject.SourceToolId,
                        SettlementType = transactionObject.SettlementType,
                        DetailType = transactionObject.DetailType
                    });
                    _logger.LogInformation($@"CompleteSettlementTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"CompleteSettlementTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"CompleteSettlementTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddChakadActivationTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddChakadActivationTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainChakadActivationTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    List<ChakadCustomerDetail> chakadCustomerDetails = null;
                    if (transactionObject.ChakadCustomerDetails != null && transactionObject.ChakadCustomerDetails.Any())
                    {
                        chakadCustomerDetails = new List<ChakadCustomerDetail>();
                        foreach (var item in transactionObject.ChakadCustomerDetails)
                        {
                            chakadCustomerDetails.Add(new ChakadCustomerDetail
                            {
                                BaseDateTime = transaction.InsertDate,
                                CustomerType = item.CustomerType,
                                IdCode = item.IdCode,
                                IdType = item.IdType,
                                ShahabId = item.ShahabId,
                                Name = item.Name,
                                ServiceName = item.ServiceName
                            });
                        }
                    }

                    await _context.ChakadActivationTransactions.AddAsync(new ChakadActivationTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        ErrorCode = transactionObject.ErrorCode,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        ActivationTicketId = transactionObject.ActivationTicketId,
                        ChallengeCode = transactionObject.ChallengeCode,
                        MobileNumber = transactionObject.MobileNumber,
                        IdCode = transactionObject.IdCode,
                        IdType = transactionObject.IdType,
                        ShahabId = transactionObject.ShahabId,
                        ChakadCustomerDetails = chakadCustomerDetails
                    });

                    _logger.LogInformation($@"ChakadActivation DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"ChakadActivation Tbl Updated.");
                    else
                        _logger.LogError($@"ChakadActivation Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        //private async Task<bool> AddSameSessionTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        //{
        //    bool result;
        //    try
        //    {
        //        _logger.LogInformation($@"Try to Add SameSessionTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
        //        var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<SameSessionTransaction>();
        //        using (_context = new TransactionsContext())
        //        {
        //            var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
        //            if (transaction == null)
        //            {
        //                transaction = new Transaction
        //                {
        //                    ClientId = domainTransaction.ClientId,
        //                    TransactionId = domainTransaction.TransactionId,
        //                    UpdatedDateTime = DateTime.Now,
        //                    SkipFailedReverse = domainTransaction.SkipFailedReverse,
        //                    Irreversible = domainTransaction.Irreversible,
        //                    RequestId = domainTransaction.RequestId,
        //                    State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
        //                };
        //            }
        //            else
        //            {
        //                transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
        //            }

        //            await _context.SameSessionTransactions.AddAsync(new SameSessionTransaction
        //            {
        //                TransactionId = domainTransaction.TransactionId,
        //                InsertDate = DateTime.Now,
        //                IsSuccess = transactionObject.IsSuccess,
        //                Transaction = transaction,
        //                TransactionType = (TransactionKind)domainTransaction.DataKind,
        //                FlowIndex = domainTransaction.Index,
        //                RequestZone = null,
        //                DestinationZone = domainTransaction.RequestZone,
        //                RsCode = domainTransaction.RsCode,
        //                Message = transactionObject.Message,
        //                CreateDateTime = domainTransaction.CreateDateTime,
        //                RequestId = domainTransaction.RequestId,
        //                BaseDateTime = transaction.InsertDate,
        //                EndPointAddress = transactionObject.EndPointAddress,
        //                SameSessionIndexes = transactionObject.SameSessionIndexes
        //            });

        //            _logger.LogInformation($@"SameSessions DbModel created TrxId: {domainTransaction.TransactionId}");

        //            result = await _context.SaveChangesAsync() > 0;

        //            if (result)
        //                _logger.LogInformation($@"SameSessions Tbl Updated.");
        //            else
        //                _logger.LogError($@"SameSessions Tbl failed Update TrxId: {domainTransaction.TransactionId}");
        //        }
        //    }
        //    catch (Exception exception)
        //    {
        //        _logger.LogError(exception, exception.Message);
        //        throw;
        //    }
        //    finally
        //    {
        //        _context.Dispose();
        //    }
        //    _logger.LogInformation($@"Res: {result}.");
        //    return result;
        //}

        private async Task<bool> AddChakadChequeIssueTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddChakadChequeIssueTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DoaminChakadChequeIssueTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    if (domainTransaction.State != null)
                        transaction.State = domainTransaction.State;

                    List<ChakadCustomerDetail> chakadCustomerDetails = null;
                    if (transactionObject.ChakadCustomerDetails != null && transactionObject.ChakadCustomerDetails.Any())
                    {
                        chakadCustomerDetails = new List<ChakadCustomerDetail>();
                        foreach (var item in transactionObject.ChakadCustomerDetails)
                        {
                            chakadCustomerDetails.Add(new ChakadCustomerDetail
                            {
                                BaseDateTime = transaction.InsertDate,
                                CustomerType = item.CustomerType,
                                IdCode = item.IdCode,
                                IdType = item.IdType,
                                ShahabId = item.ShahabId,
                                Name = item.Name,
                                ServiceName = item.ServiceName,
                                LegalStamp = item.LegalStamp
                            });
                        }
                    }

                    await _context.ChakadChequeIssueTransactions.AddAsync(new ChakadChequeIssueTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        ErrorCode = transactionObject.ErrorCode,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        Amount = transactionObject.Amount,
                        BranchCode = transactionObject.BranchCode,
                        ChequeMedia = transactionObject.ChequeMedia,
                        ChequeType = transactionObject.ChequeType,
                        Currency = transactionObject.Currency,
                        Description = transactionObject.Description,
                        DueDate = transactionObject.DueDate,
                        FromIban = transactionObject.FromIban,
                        Reason = transactionObject.Reason,
                        SayadId = transactionObject.SayadId,
                        SerialNo = transactionObject.SerialNo,
                        SeriesNo = transactionObject.SeriesNo,
                        ToIban = transactionObject.ToIban,
                        ChakadCustomerDetails = chakadCustomerDetails,
                        UserRequestId = transactionObject.UserRequestId,
                    });

                    _logger.LogInformation($@"ChakadChequeIssue DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"ChakadChequeIssue Tbl Updated.");
                    else
                        _logger.LogError($@"ChakadChequeIssue Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddWalletTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var datTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to AddWalletTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainWalletTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = datTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.WalletTransactions.AddAsync(new WalletTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        InsertDate = datTimeNow,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        ErrorCode = transactionObject.ErrorCode,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        Message = transactionObject.Message,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        RequestNo = transactionObject.RequestNo,
                        HostKey = transactionObject.HostKey,
                        WalletAccountNumber = transactionObject.WalletAccountNumber,
                        TargetWalletAccountNo = transactionObject.TargetWalletAccountNo,
                        Amount = transactionObject.Amount,
                        Description = transactionObject.Description
                    });

                    _logger.LogInformation($@"Wallet DbModel created TrxId:{domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"Wallet Tbl Updated.");
                    else
                        _logger.LogError($@"Wallet Tbl failed Update TrxId:{domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPodIssueDocumentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to PodIssueDocumentTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainPodIssueDocumentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.PodIssueDocumentTransaction.AddAsync(new PodIssueDocumentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        ErrorCode = transactionObject.ErrorCode,
                        SourceDepositNumber = transactionObject.SourceDepositNumber,
                        EndPointAddress = transactionObject.EndPointAddress,
                        WorkingDate = transactionObject.WorkingDate,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        MerchantBankId = transactionObject.MerchantBankId,
                        Terminal = transactionObject.Terminal,
                        BranchCode = transactionObject.BranchCode,
                        Amount = transactionObject.Amount,
                        IssuanceDate = transactionObject.IssuanceDate,
                        CurrencyCode = transactionObject.CurrencyCode,
                        TransactionNumber = transactionObject.TransactionNumber,
                        TransactionTypeCodes = transactionObject.TransactionTypeCodes,
                        CardNumber = transactionObject.CardNumber,
                        Description = transactionObject.Description,
                        DestinationDepositNumber = transactionObject.DestinationDepositNumber,
                        DestinationDocumentItemDescription = transactionObject.DestinationDocumentItemDescription,
                        LocalTransactionDate = transactionObject.LocalTransactionDate,
                        LocalTransactionTime = transactionObject.LocalTransactionTime,
                        SourceDocumentItemDescription = transactionObject.SourceDocumentItemDescription,
                        DestTransactionTypeCodes = transactionObject.DestTransactionTypeCodes,
                        IssueDocumentTransactionType = transactionObject.IssueDocumentTransactionType
                    });
                    _logger.LogInformation($@"PodIssueDocumentTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PodIssueDocumentTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"PodIssueDocumentTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> ReversePodIssueDocumentTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to PodIssueDocumentTransactionRevTrx. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var podIssueDocument = await _context.PodIssueDocumentTransaction.AsNoTracking()
                        .Where(e => e.TransactionId == transaction.TransactionId && e.TransactionType == TransactionKind.PodIssueDocument)
                        .OrderByDescending(o => o.Id)
                        .FirstOrDefaultAsync();
                    if (podIssueDocument != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == podIssueDocument.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainPodIssueDocumentTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.PodIssueDocument, transaction.RsCode.ToString(), podIssueDocument.InsertDate, transaction.CreateDateTime);

                            podIssueDocument.Id = 0;
                            podIssueDocument.IsSuccess = serviceCallValidate.IsSuccess;
                            podIssueDocument.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
                            podIssueDocument.TransactionType = TransactionKind.PodIssueDocumentReverse;
                            podIssueDocument.InsertDate = DateTime.Now;
                            podIssueDocument.CreateDateTime = transaction.CreateDateTime;
                            podIssueDocument.RequestId = transaction.RequestId;
                            podIssueDocument.Message = transactionObject.Message;
                            podIssueDocument.ErrorCode = transactionObject.ErrorCode;
                            podIssueDocument.BaseDateTime = tranObj.InsertDate;
                            podIssueDocument.TransactionId = transaction.TransactionId;
                            podIssueDocument.SourceDepositNumber = transactionObject.SourceDepositNumber;
                            podIssueDocument.EndPointAddress = transactionObject.EndPointAddress;
                            podIssueDocument.WorkingDate = transactionObject.WorkingDate;
                            podIssueDocument.ReferenceNumber = transactionObject.ReferenceNumber;
                            podIssueDocument.MerchantBankId = transactionObject.MerchantBankId;
                            podIssueDocument.Terminal = transactionObject.Terminal;
                            podIssueDocument.BranchCode = transactionObject.BranchCode;
                            podIssueDocument.Amount = transactionObject.Amount;
                            podIssueDocument.IssuanceDate = transactionObject.IssuanceDate;
                            podIssueDocument.CurrencyCode = transactionObject.CurrencyCode;
                            podIssueDocument.TransactionNumber = transactionObject.TransactionNumber;
                            podIssueDocument.TransactionTypeCodes = transactionObject.TransactionTypeCodes;
                            podIssueDocument.CardNumber = transactionObject.CardNumber;
                            podIssueDocument.Description = transactionObject.Description;
                            podIssueDocument.DestinationDepositNumber = transactionObject.DestinationDepositNumber;
                            podIssueDocument.DestinationDocumentItemDescription = transactionObject.DestinationDocumentItemDescription;
                            podIssueDocument.LocalTransactionDate = transactionObject.LocalTransactionDate;
                            podIssueDocument.LocalTransactionTime = transactionObject.LocalTransactionTime;
                            podIssueDocument.SourceDocumentItemDescription = transactionObject.SourceDocumentItemDescription;

                            await _context.PodIssueDocumentTransaction.AddAsync(podIssueDocument);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"PodIssueDocumentTransaction Tbl Updated.");
                            else
                                throw new DbUpdateException($"PodIssueDocumentTransaction Tbl failed Update {transaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"PodIssueDocumentTransaction Trx Not Found: {podIssueDocument.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"PodIssueDocumentTransaction TransactionId Not Found: {transaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddIPGReverseTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddIPGRevTrx. domainTrx: {domainTransaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var ipgTransactions = _context.IPGTransactions.AsNoTracking();

                    IPGTransaction ipgTran = new IPGTransaction();
                    switch (domainTransaction.ExtraData.ToString())
                    {
                        case "IPGInstallmentPayment":
                        case "IPGInstallmentPaymentReverse":
                            {
                                ipgTran = ipgTransactions.Include("IPGInstallmentPaymentDetails")
                                .Where(a => a.TransactionId == domainTransaction.TransactionId && a.TransactionType == TransactionKind.IPGInstallmentPayment)
                                .OrderByDescending(o => o.BaseDateTime).FirstOrDefault();
                                break;
                            }

                        case "PayOrder":
                            {
                                ipgTran = ipgTransactions.Include("IPGTransferCardDetails")
                                .Where(a => a.TransactionId == domainTransaction.TransactionId && a.TransactionType == TransactionKind.PayOrder)
                                .OrderByDescending(o => o.BaseDateTime).FirstOrDefault();
                                break;
                            }
                    }

                    if (ipgTran != null)
                    {
                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == ipgTran.TransactionId);
                        if (tranObj != null)
                        {
                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<IPGTransaction>();

                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.Ipg, domainTransaction.RsCode.ToString(), ipgTran.InsertDate, domainTransaction.CreateDateTime);

                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
                                tranObj.State = TransactionState.Reversed;

                            ipgTran.Id = 0;
                            ipgTran.IsSuccess = serviceCallValidate.IsSuccess;
                            ipgTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode;
                            ipgTran.InsertDate = DateTime.Now;
                            ipgTran.CreateDateTime = domainTransaction.CreateDateTime;
                            ipgTran.RequestId = null;
                            ipgTran.Message = transactionObject.Message;
                            ipgTran.BaseDateTime = tranObj.InsertDate;
                            ipgTran.SeqCounter = transactionObject.SeqCounter;
                            //------------
                            switch (domainTransaction.ExtraData.ToString())
                            {
                                case "IPGInstallmentPayment":
                                case "IPGInstallmentPaymentReverse":
                                    {
                                        ipgTran.TransactionType = TransactionKind.IPGInstallmentPaymentReverse;
                                        ipgTran.IPGInstallmentPaymentDetails.FirstOrDefault().Id = 0;
                                        ipgTran.IPGInstallmentPaymentDetails.FirstOrDefault().TransactionType = TransactionKind.IPGInstallmentPaymentReverse;
                                        ipgTran.IPGInstallmentPaymentDetails.FirstOrDefault().SeqCounter = transactionObject.SeqCounter;
                                        ipgTran.IPGInstallmentPaymentDetails.FirstOrDefault().InsertDate = DateTime.Now;
                                        ipgTran.IPGInstallmentPaymentDetails.FirstOrDefault().CreateDateTime = domainTransaction.CreateDateTime;
                                        ipgTran.IPGInstallmentPaymentDetails.FirstOrDefault().BaseDateTime = tranObj.InsertDate;
                                        ipgTran.IPGInstallmentPaymentDetails.FirstOrDefault().IsSuccess = serviceCallValidate.IsSuccess;
                                        ipgTran.IPGInstallmentPaymentDetails.FirstOrDefault().RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode;
                                        ipgTran.IPGInstallmentPaymentDetails.FirstOrDefault().Message = transactionObject.Message;
                                        break;
                                    }

                                case "PayOrder":
                                    {
                                        ipgTran.TransactionType = TransactionKind.PayOrderReverse;
                                        ipgTran.IPGTransferCardDetails.FirstOrDefault().Id = 0;
                                        ipgTran.IPGTransferCardDetails.FirstOrDefault().TransactionType = TransactionKind.PayOrderReverse;
                                        ipgTran.IPGTransferCardDetails.FirstOrDefault().InsertDate = DateTime.Now;
                                        ipgTran.IPGTransferCardDetails.FirstOrDefault().CreateDateTime = domainTransaction.CreateDateTime;
                                        ipgTran.IPGTransferCardDetails.FirstOrDefault().BaseDateTime = tranObj.InsertDate;
                                        ipgTran.IPGTransferCardDetails.FirstOrDefault().IsSuccess = serviceCallValidate.IsSuccess;
                                        ipgTran.IPGTransferCardDetails.FirstOrDefault().RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode;
                                        ipgTran.IPGTransferCardDetails.FirstOrDefault().Message = transactionObject.Message;
                                        break;
                                    }
                            }

                            await _context.IPGTransactions.AddAsync(ipgTran);

                            result = await _context.SaveChangesAsync() > 0;

                            if (result)
                                _logger.LogInformation($@"IPG Tbl Updated.");
                            else
                                throw new DbUpdateException($"IPG Tbl failed Update {domainTransaction.TransactionId}");
                        }
                        else
                            throw new NullReferenceException($@"IPG Trx Not Found: {ipgTran.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"IPG Guid Not Found: {domainTransaction.ExtraData}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddDepositStateChangesPhoenixTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to AddDepositStateChangesTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DepositStateChangesTransaction>();
                _logger.LogInformation($"Add Trx With Type: {transactionObject.TransactionType}");

                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = DateTime.Now,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                    {
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
                    }

                    await _context.DepositStateChangesTransaction.AddAsync(new DepositStateChangesTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        AccountNumber = transactionObject.AccountNumber,
                        Organization = transactionObject.Organization,
                        BlockTypes = transactionObject.BlockTypes,
                        Password = transactionObject.Password,
                        LetterNumber = transactionObject.LetterNumber,
                        LetterCause = transactionObject.LetterCause,
                        TraceNumber = transactionObject.TraceNumber,
                        ErrorCode = transactionObject.ErrorCode,
                        TransactionCode = transactionObject.TransactionCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        InsertDate = DateTime.Now,
                        Transaction = transaction,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        DestinationZone = domainTransaction.RequestZone,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        BaseDateTime = transaction.InsertDate,
                        EndPointAddress = transactionObject.EndPointAddress,
                        Port = transactionObject.Port,
                        DueDate = transactionObject.DueDate,
                        WithdrawTraceNumber = transactionObject.WithdrawTraceNumber,
                        DepositTraceNumber = transactionObject.DepositTraceNumber,
                        BlockedAmount = transactionObject.BlockedAmount,
                        BlockAmount = transactionObject.BlockAmount,
                    }); ;
                    _logger.LogInformation($@"DepositStateChangesTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"DepositStateChangesTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"DepositStateChangesTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddDepositUsageTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to DepositUsageTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainDepositUsageTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.DepositUsageTransactions.AddAsync(new DepositUsageTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        ErrorCode = transactionObject.ErrorCode,
                        EndPointAddress = transactionObject.EndPointAddress,
                        FromDate = transactionObject.FromDate,
                        ToDate = transactionObject.ToDate,
                        DepositNumber = transactionObject.DepositNumber,
                        FileNumber = transactionObject.FileNumber,
                        UsedAmount = transactionObject.UsedAmount,
                        BranchCode = transactionObject.BranchCode,
                        Rate = transactionObject.Rate,
                        RemainingAmount = transactionObject.RemainingAmount,
                        UsedAverageAmount = transactionObject.UsedAverageAmount,
                        Amount = transactionObject.Amount,
                        ReturnTerm = transactionObject.ReturnTerm,
                        StandardRate = transactionObject.StandardRate,
                        ScoreStorageType = transactionObject.ScoreStorageType,
                        RemainingWithRate = transactionObject.RemainingWithRate,
                        TransactionCode = transactionObject.TransactionCode
                    });

                    _logger.LogInformation($@"DepositUsageTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"DepositUsageTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"DepositUsageTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }

            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPodShaparakIssueDocumentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to PodShaparakIssueDocumentTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainPodIssueDocumentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.PodIssueDocumentTransaction.AddAsync(new PodIssueDocumentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        ErrorCode = transactionObject.ErrorCode,
                        SourceDepositNumber = transactionObject.SourceDepositNumber,
                        EndPointAddress = transactionObject.EndPointAddress,
                        WorkingDate = transactionObject.WorkingDate,
                        ReferenceNumber = transactionObject.ReferenceNumber,
                        MerchantBankId = transactionObject.MerchantBankId,
                        Terminal = transactionObject.Terminal,
                        BranchCode = transactionObject.BranchCode,
                        Amount = transactionObject.Amount,
                        IssuanceDate = transactionObject.IssuanceDate,
                        CurrencyCode = transactionObject.CurrencyCode,
                        TransactionNumber = transactionObject.TransactionNumber,
                        TransactionTypeCodes = transactionObject.TransactionTypeCodes,
                        CardNumber = transactionObject.CardNumber,
                        Description = transactionObject.Description,
                        DestinationDepositNumber = transactionObject.DestinationDepositNumber,
                        DestinationDocumentItemDescription = transactionObject.DestinationDocumentItemDescription,
                        LocalTransactionDate = transactionObject.LocalTransactionDate,
                        LocalTransactionTime = transactionObject.LocalTransactionTime,
                        SourceDocumentItemDescription = transactionObject.SourceDocumentItemDescription,
                        IssueDocumentTransactionType = transactionObject.IssueDocumentTransactionType
                    });
                    _logger.LogInformation($@"PodShaparakIssueDocumentTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PodShaparakIssueDocumentTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"PodShaparakIssueDocumentTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> ReversePodShaparakIssueDocumentTransaction(DomainTransaction transaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to PodShaparakIssueDocumentTransactionRevTrx. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == transaction.TransactionId);
                    if (tranObj != null)
                    {
                        var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainPodIssueDocumentTransaction>();
                        var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.PodShaparakIssueDocument, transaction.RsCode.ToString(), transactionObject.InsertDate.Value, transaction.CreateDateTime);

                        var podShaparakIssueDocument = new PodIssueDocumentTransaction
                        {
                            IsSuccess = serviceCallValidate.IsSuccess,
                            RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode,
                            TransactionType = TransactionKind.PodShaparakIssueDocumentReverse,
                            InsertDate = DateTime.Now,
                            CreateDateTime = transaction.CreateDateTime,
                            RequestId = transaction.RequestId,
                            Message = transactionObject.Message,
                            ErrorCode = transactionObject.ErrorCode,
                            BaseDateTime = tranObj.InsertDate,
                            TransactionId = transaction.TransactionId,
                            SourceDepositNumber = transactionObject.SourceDepositNumber,
                            EndPointAddress = transactionObject.EndPointAddress,
                            WorkingDate = transactionObject.WorkingDate,
                            ReferenceNumber = transactionObject.ReferenceNumber,
                            MerchantBankId = transactionObject.MerchantBankId,
                            Terminal = transactionObject.Terminal,
                            BranchCode = transactionObject.BranchCode,
                            Amount = transactionObject.Amount,
                            IssuanceDate = transactionObject.IssuanceDate,
                            CurrencyCode = transactionObject.CurrencyCode,
                            TransactionNumber = transactionObject.TransactionNumber,
                            TransactionTypeCodes = transactionObject.TransactionTypeCodes,
                            CardNumber = transactionObject.CardNumber,
                            Description = transactionObject.Description,
                            DestinationDepositNumber = transactionObject.DestinationDepositNumber,
                            DestinationDocumentItemDescription = transactionObject.DestinationDocumentItemDescription,
                            LocalTransactionDate = transactionObject.LocalTransactionDate,
                            LocalTransactionTime = transactionObject.LocalTransactionTime,
                            SourceDocumentItemDescription = transactionObject.SourceDocumentItemDescription,
                            IssueDocumentTransactionType = transactionObject.IssueDocumentTransactionType
                        };

                        await _context.PodIssueDocumentTransaction.AddAsync(podShaparakIssueDocument);

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"PodShaparakIssueDocumentTransaction Tbl Updated.");
                        else
                            throw new DbUpdateException($"PodShaparakIssueDocumentTransaction Tbl failed Update {transaction.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"PodShaparakIssueDocumentTransaction Trx Not Found: {transaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddCashInChequeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to CashInChequeTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainCashInChequeTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.CashInChequeTransactions.AddAsync(new CashInChequeTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        ErrorCode = transactionObject.ErrorCode,
                        EndPointAddress = transactionObject.EndPointAddress,
                        Amount = transactionObject.Amount,
                        DestinationIban = transactionObject.DestinationIban,
                        SayadId = transactionObject.SayadId,
                        SourceIban = transactionObject.SourceIban,
                        CashType = transactionObject.CashType
                    });

                    _logger.LogInformation($@"CashInChequeTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"CashInChequeTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"CashInChequeTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddOpeningLongTermDepositTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to OpeningLongTermDepositTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainOpeningLongTermDepositTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.OpeningLongTermDepositTransactions.AddAsync(new OpeningLongTermDepositTransaction
                    {
                        TransactionType = TransactionKind.OpeningLongTermDeposit,
                        RequestId = domainTransaction.RequestId,
                        TransactionId = domainTransaction.TransactionId,
                        DepositNumber = transactionObject.DepositNumber,
                        Amount = transactionObject.Amount,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        EndPointAddress = transactionObject.EndPointAddress,
                        CustomerNumber = transactionObject.CustomerNumber,
                        DeposType = transactionObject.DeposType,
                        SourceDeposit = transactionObject.SourceDeposit,
                        DestDeposit = transactionObject.DestDeposit,
                        PayaTransactionId = transactionObject.PayaTransactionId,
                        Iban = transactionObject.Iban,
                        EndToEndId = transactionObject.EndToEndId,
                        TransactionCode = transactionObject.TransactionCode,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        CreateDateTime = domainTransaction.CreateDateTime,
                        BaseDateTime = transaction.InsertDate,
                        InsertDate = dateTimeNow,

                    });

                    _logger.LogInformation($@"OpeningLongTermDepositTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"OpeningLongTermDepositTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"OpeningLongTermDepositTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddCashingChequeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to CashingChequeTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainCashingChequeTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.CashingChequeTransactions.AddAsync(new CashingChequeTransaction
                    {
                        TransactionType = TransactionKind.CashingCheque,
                        RequestId = domainTransaction.RequestId,
                        TransactionId = domainTransaction.TransactionId,
                        SayadId = transactionObject.SayadId,
                        HolderIban = transactionObject.HolderIban,
                        DepositNumber = transactionObject.DepositNumber,
                        DueDate = transactionObject.DueDate,
                        Amount = transactionObject.Amount,
                        RsCode = domainTransaction.RsCode,
                        IsSuccess = transactionObject.IsSuccess,
                        Message = transactionObject.Message,
                        ErrorCode = transactionObject.ErrorCode,
                        EndPointAddress = transactionObject.EndPointAddress,
                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey),
                        CreateDateTime = domainTransaction.CreateDateTime,
                        BaseDateTime = transaction.InsertDate,
                        InsertDate = dateTimeNow,
                        DestinationZone = domainTransaction.RequestZone,
                        RequestZone = null,
                    });

                    _logger.LogInformation($@"CashingChequeTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"CashingChequeTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"CashingChequeTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> ReverseCompleteSettlementTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to CompleteSettlementTransactionRevTrx. domainTrx: {domainTransaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == domainTransaction.TransactionId);
                    if (transaction != null)
                    {
                        var completeSettlementTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainCompleteSettlementTransaction>();

                        DateTime? completeSettlementInsertDate = null;
                        if (completeSettlementTransaction.InsertDate == null)
                        {
                            completeSettlementInsertDate = await _context.CompleteSettlementTransactions.AsNoTracking()
                                .Where(e => e.TransactionId == transaction.TransactionId && e.TransactionType == TransactionKind.CompleteSettlement)
                                .OrderByDescending(o => o.Id).Select(s => s.InsertDate)
                                .FirstOrDefaultAsync();
                        }
                        else
                            completeSettlementInsertDate = completeSettlementTransaction.InsertDate;

                        var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.CompleteSettlement, domainTransaction.RsCode.ToString(), completeSettlementInsertDate.Value, domainTransaction.CreateDateTime);

                        var completeSettlementDocument = new CompleteSettlementTransaction
                        {
                            IsSuccess = serviceCallValidate.IsSuccess,
                            RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode,
                            TransactionType = TransactionKind.CompleteSettlementReverse,
                            InsertDate = DateTime.Now,
                            BaseDateTime = transaction.InsertDate,
                            Transaction = transaction,
                            RequestZone = null,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            RequestId = domainTransaction.RequestId,
                            TransactionId = domainTransaction.TransactionId,
                            DestinationZone = domainTransaction.RequestZone,
                            FlowIndex = domainTransaction.Index,
                            EndPointAddress = completeSettlementTransaction.EndPointAddress,
                            ReferenceNumber = completeSettlementTransaction.ReferenceNumber,
                            BranchCode = completeSettlementTransaction.BranchCode.ToSafeString(),
                            Amount = completeSettlementTransaction.Amount,
                            Message = completeSettlementTransaction.Message.ToSafeString(),
                            ErrorCode = completeSettlementTransaction.ErrorCode.ToSafeString(),
                            DestinationToolId = completeSettlementTransaction.DestinationToolId.ToSafeString(),
                            DoneDate = completeSettlementTransaction.DoneDate,
                            PaymentId = completeSettlementTransaction.PaymentId.ToSafeString(),
                            SettlementId = completeSettlementTransaction.SettlementId,
                            SettlementStatus = completeSettlementTransaction.SettlementStatus.ToSafeString(),
                            SettlementType = completeSettlementTransaction.SettlementType.ToSafeString(),
                            SourceToolId = completeSettlementTransaction.SourceToolId.ToSafeString(),
                            ToolCode = completeSettlementTransaction.ToolCode.ToSafeString(),
                            UserId = completeSettlementTransaction.UserId.ToSafeString()
                        };

                        await _context.CompleteSettlementTransactions.AddAsync(completeSettlementDocument);

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"CompleteSettlementTransaction Tbl Updated.");
                        else
                            throw new DbUpdateException($"CompleteSettlementTransaction Tbl failed Update {domainTransaction.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"CompleteSettlementTransaction Trx Not Found: {domainTransaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> ReversePodTransferMoneyTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to PodTransferMoneyRevTrx. domainTrx: {domainTransaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == domainTransaction.TransactionId);
                    if (transaction != null)
                    {
                        var podTransferTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainPodTransferMoneyTransaction>();

                        _logger.LogInformation($"RId- {domainTransaction.RequestId} - ReversePodTransferMoneyTransaction-Options-ReverseUrl: {_options.Esb.PodTransferMoneyReverseUrl}");
                        _logger.LogInformation($"RId- {domainTransaction.RequestId} - ReversePodTransferMoneyTransaction-Options-ReverseJobInfo: {_options.Job.ReverseJobInfo.PodTransferMoney.ToSafeJson()}");

                        _logger.LogInformation($"RId- {domainTransaction.RequestId} - ReversePodTransferMoneyTransaction-Options-ReverseUrlV2: {_options.Esb.PodTransferMoneyV2ReverseUrl}");
                        _logger.LogInformation($"RId- {domainTransaction.RequestId} - ReversePodTransferMoneyTransaction-Options-ReverseJobInfoV2: {_options.Job.ReverseJobInfo.PodTransferMoneyV2.ToSafeJson()}");

                        var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.PodTransferMoney, domainTransaction.RsCode.ToString(), podTransferTransaction.InsertDate.Value, domainTransaction.CreateDateTime);

                        var transactionType = domainTransaction.DataKind == (int)TransactionKind.PodTransferMoneyReverse ? TransactionKind.PodTransferMoneyReverse : TransactionKind.PodTransferMoneyV2Reverse;

                        _logger.LogInformation($"SingleTransactionProcessor.ReversePodTransferMoneyTransaction => TransactionType: {transactionType}, TransactionKind: ( {(TransactionKind)domainTransaction.DataKind}, { domainTransaction.DataKind} ) DataKindName: {domainTransaction.DataKindName}");

                        var podTransfer = new PodTransferMoneyTransaction
                        {
                            IsSuccess = serviceCallValidate.IsSuccess,
                            RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode,
                            TransactionType = transactionType,
                            InsertDate = DateTime.Now,
                            BaseDateTime = transaction.InsertDate,
                            Transaction = transaction,
                            RequestZone = null,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            RequestId = domainTransaction.RequestId,
                            TransactionId = domainTransaction.TransactionId,
                            DestinationZone = domainTransaction.RequestZone,
                            FlowIndex = domainTransaction.Index,
                            SrcUserId = podTransferTransaction.SrcUserId,
                            Amount = podTransferTransaction.Amount,
                            ToolCode = podTransferTransaction.ToolCode,
                            ToolId = podTransferTransaction.ToolId,
                            Description = podTransferTransaction.Description,
                            ToolCodeType = podTransferTransaction.ToolCodeType,
                            SrcDepositNumber = podTransferTransaction.SrcDepositNumber,
                            SrcToolCode = podTransferTransaction.SrcToolCode,
                            SrcToolId = podTransferTransaction.SrcToolId,
                            DetailType = podTransferTransaction.DetailType,
                            PaymentId = podTransferTransaction.PaymentId,
                            EndPointAddress = podTransferTransaction.EndPointAddress,
                            CancelDate = podTransferTransaction.CancelDate,
                            ErrorCode = podTransferTransaction.ErrorCode,
                            Message = podTransferTransaction.Message,
                            PodDescription = podTransferTransaction.PodDescription,
                            ProfileUserId = podTransferTransaction.ProfileUserId,
                            UserId = podTransferTransaction.UserId,
                            ReferenceNumber = podTransferTransaction.ReferenceNumber,
                            RequestDate = podTransferTransaction.RequestDate,
                            Status = podTransferTransaction.Status,
                            TransferDate = podTransferTransaction.TransferDate,
                            TransferTransactionId = podTransferTransaction.TransferTransactionId,
                            Type = podTransferTransaction.Type,
                            UniqueId = podTransferTransaction.UniqueId
                        };

                        _logger.LogInformation($"SingleTransactionProcessor.ReversePodTransferMoneyTransaction => ReqObj: {podTransfer}");

                        await _context.PodTransferMoneyTransactions.AddAsync(podTransfer);

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"PodTransferMoneyTransaction Tbl Updated.");
                        else
                            throw new DbUpdateException($"PodTransferMoneyTransaction Tbl failed Update {domainTransaction.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"PodTransferMoneyTransaction Trx Not Found: {domainTransaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");

            return result;
        }

        private async Task<bool> ReverseCashOutChequeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to CashOutChequeTransactionRevTrx. domainTrx: {domainTransaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == domainTransaction.TransactionId);
                    if (transaction != null)
                    {
                        var cashInChequeTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainCashInChequeTransaction>();
                        var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.CashOutCheque, domainTransaction.RsCode.ToString(), cashInChequeTransaction.InsertDate.Value, domainTransaction.CreateDateTime);

                        var reverseTrx = new CashInChequeTransaction
                        {
                            IsSuccess = serviceCallValidate.IsSuccess,
                            RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode,
                            TransactionType = TransactionKind.CashOutChequeReverse,
                            InsertDate = DateTime.Now,
                            BaseDateTime = transaction.InsertDate,
                            Transaction = transaction,
                            RequestZone = null,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            RequestId = domainTransaction.RequestId,
                            TransactionId = domainTransaction.TransactionId,
                            DestinationZone = domainTransaction.RequestZone,
                            FlowIndex = domainTransaction.Index,
                            EndPointAddress = cashInChequeTransaction.EndPointAddress,
                            ReferenceNumber = cashInChequeTransaction.ReferenceNumber,
                            Amount = cashInChequeTransaction.Amount,
                            Message = cashInChequeTransaction.Message,
                            ErrorCode = cashInChequeTransaction.ErrorCode,
                            SourceIban = cashInChequeTransaction.SourceIban,
                            CashType = cashInChequeTransaction.CashType,
                            DestinationIban = cashInChequeTransaction.DestinationIban,
                            SayadId = cashInChequeTransaction.SayadId
                        };

                        await _context.CashInChequeTransactions.AddAsync(reverseTrx);

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"CashOutChequeTransaction Tbl Updated.");
                        else
                            throw new DbUpdateException($"CashOutChequeTransaction Tbl failed Update {domainTransaction.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"CashOutChequeTransaction Trx Not Found: {domainTransaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> ReverseCashInChequeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"CashInReverse:ReverseCashInChequeTransaction-Step_Start");

                _logger.LogInformation($@"Try to CashInChequeTransactionRevTrx. domainTrx: {domainTransaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == domainTransaction.TransactionId);
                    if (transaction != null)
                    {
                        _logger.LogInformation($@"CashInReverse:ReverseCashInChequeTransaction-Step:Transaction is not null");
                        var cashInChequeTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainCashInChequeTransaction>();
                        var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.CashInCheque, domainTransaction.RsCode.ToString(), cashInChequeTransaction.InsertDate.Value, domainTransaction.CreateDateTime);

                        _logger.LogInformation($@"CashInReverse:ReverseCashInChequeTransaction-Step: ProcessServiceCall");

                        var reverseTrx = new CashInChequeTransaction
                        {
                            IsSuccess = serviceCallValidate.IsSuccess,
                            RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode,
                            TransactionType = TransactionKind.CashInChequeReverse,
                            InsertDate = DateTime.Now,
                            BaseDateTime = transaction.InsertDate,
                            Transaction = transaction,
                            RequestZone = null,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            RequestId = domainTransaction.RequestId,
                            TransactionId = domainTransaction.TransactionId,
                            DestinationZone = domainTransaction.RequestZone,
                            FlowIndex = domainTransaction.Index,
                            EndPointAddress = cashInChequeTransaction.EndPointAddress,
                            ReferenceNumber = cashInChequeTransaction.ReferenceNumber,
                            Amount = cashInChequeTransaction.Amount,
                            Message = cashInChequeTransaction.Message,
                            ErrorCode = cashInChequeTransaction.ErrorCode,
                            SourceIban = cashInChequeTransaction.SourceIban,
                            CashType = cashInChequeTransaction.CashType,
                            DestinationIban = cashInChequeTransaction.DestinationIban,
                            SayadId = cashInChequeTransaction.SayadId
                        };
                        _logger.LogInformation($@"CashInReverse:ReverseCashInChequeTransaction-Step: ReverseTransaction is :{reverseTrx.ToSafeJson()}");

                        await _context.CashInChequeTransactions.AddAsync(reverseTrx);

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"CashInChequeTransaction Tbl Updated.");
                        else
                            throw new DbUpdateException($"CashInChequeTransaction Tbl failed Update {domainTransaction.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"CashInChequeTransaction Trx Not Found: {domainTransaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddPayFacilityTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to PayFacilityTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var payFacilityTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainPayFacilityTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.PayFacilityTransactions.AddAsync(new PayFacilityTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        IsSuccess = payFacilityTransaction.IsSuccess,
                        Message = payFacilityTransaction.Message,
                        ErrorCode = payFacilityTransaction.ErrorCode,
                        UserId = payFacilityTransaction.UserId,
                        EndPointAddress = payFacilityTransaction.EndPointAddress,
                        ReferenceNumber = payFacilityTransaction.ReferenceNumber,
                        Amount = payFacilityTransaction.Amount,
                        BankAccount = payFacilityTransaction.BankAccount,
                        FacilityType = payFacilityTransaction.FacilityType,
                        CoreAccountNumber = payFacilityTransaction.CoreAccountNumber,
                        CoreAccountType = payFacilityTransaction.CoreAccountType,
                        EffectiveDate = payFacilityTransaction.EffectiveDate,
                        FileNumber = payFacilityTransaction.FileNumber,
                        Location = payFacilityTransaction.Location,
                        SourceDepositNumber = payFacilityTransaction.SourceDepositNumber
                    });
                    _logger.LogInformation($@"PayFacilityTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    if (domainTransaction.RsCode == 1)
                    {


                        _context.Notifications.AddAsync(new Notification
                        {
                            RetryCount = 0,
                            InsertDate = DateTime.Now,
                            BaseDateTime = transaction.InsertDate,
                            NotifKind = NotificationKind.ReceiveInstallmentOffline,
                            RequestId = transaction.RequestId,
                            Body = "",
                            Id = transaction.TransactionId,
                            DestinationZone = domainTransaction.RequestZone,
                            CreateDateTime = DateTime.Now,



                        });
                    }

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"PayFacilityTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"PayFacilityTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> ReversePayFacilityTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to PayFacilityTransactionRevTrx. domainTrx: {domainTransaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == domainTransaction.TransactionId);
                    if (transaction != null)
                    {
                        var payFacilityTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainPayFacilityTransaction>();

                        DateTime? payFacilityInsertDate = null;
                        if (payFacilityTransaction.InsertDate == null)
                        {
                            payFacilityInsertDate = await _context.PayFacilityTransactions.AsNoTracking()
                                .Where(e => e.TransactionId == transaction.TransactionId && e.TransactionType == TransactionKind.PayFacility)
                                .OrderByDescending(o => o.Id).Select(s => s.InsertDate)
                                .FirstOrDefaultAsync();
                        }
                        else
                            payFacilityInsertDate = payFacilityTransaction.InsertDate;

                        var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.PayFacility, domainTransaction.RsCode.ToString(), payFacilityInsertDate.Value, domainTransaction.CreateDateTime);

                        var payFacility = new PayFacilityTransaction
                        {
                            IsSuccess = serviceCallValidate.IsSuccess,
                            RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode,
                            TransactionType = TransactionKind.PayFacilityReverse,
                            InsertDate = DateTime.Now,
                            BaseDateTime = transaction.InsertDate,
                            Transaction = transaction,
                            RequestZone = null,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            RequestId = domainTransaction.RequestId,
                            TransactionId = domainTransaction.TransactionId,
                            DestinationZone = domainTransaction.RequestZone,
                            FlowIndex = domainTransaction.Index,
                            EndPointAddress = payFacilityTransaction.EndPointAddress,
                            ReferenceNumber = payFacilityTransaction.ReferenceNumber,
                            Amount = payFacilityTransaction.Amount,
                            Message = payFacilityTransaction.Message.ToSafeString(),
                            ErrorCode = payFacilityTransaction.ErrorCode.ToSafeString(),
                            UserId = payFacilityTransaction.UserId.ToSafeString(),
                            FacilityType = payFacilityTransaction.FacilityType.ToSafeString(),
                            BankAccount = payFacilityTransaction.BankAccount.ToSafeString()
                        };

                        await _context.PayFacilityTransactions.AddAsync(payFacility);

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"PayFacilityTransaction Tbl Updated.");
                        else
                            throw new DbUpdateException($"PayFacilityTransaction Tbl failed Update {domainTransaction.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"PayFacilityTransaction Trx Not Found: {domainTransaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddIssueInterestDocumentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to IssueInterestDocumentTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var issueInterestDocumentTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainIssueInterestDocumentTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed,
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.IssueInterestDocumentTransactions.AddAsync(new IssueInterestDocumentTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        IsSuccess = issueInterestDocumentTransaction.IsSuccess,
                        Message = issueInterestDocumentTransaction.Message,
                        ErrorCode = issueInterestDocumentTransaction.ErrorCode,
                        EndPointAddress = issueInterestDocumentTransaction.EndPointAddress,
                        ReferenceNumber = issueInterestDocumentTransaction.ReferenceNumber,
                        Amount = issueInterestDocumentTransaction.Amount,
                        SourceDepositNumber = issueInterestDocumentTransaction.SourceDepositNumber,
                        DestinationDepositNumber = issueInterestDocumentTransaction.DestinationDepositNumber,
                        IssueInterestTransactionType = issueInterestDocumentTransaction.IssueInterestTransactionType,
                        DetailType = issueInterestDocumentTransaction.DetailType
                    });
                    _logger.LogInformation($@"IssueInterestDocumentTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"IssueInterestDocumentTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"IssueInterestDocumentTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> ReverseIssueInterestDocumentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to IssueInterestDocumentTransactionRevTrx. domainTrx: {domainTransaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == domainTransaction.TransactionId);
                    if (transaction != null)
                    {
                        var issueInterestDocumentTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainIssueInterestDocumentTransaction>();

                        DateTime? issueInterestDocumentInsertDate = null;
                        if (issueInterestDocumentTransaction.InsertDate == null)
                        {
                            issueInterestDocumentInsertDate = await _context.IssueInterestDocumentTransactions.AsNoTracking()
                                .Where(e => e.TransactionId == transaction.TransactionId && e.TransactionType == TransactionKind.IssueInterestDocument)
                                .OrderByDescending(o => o.Id).Select(s => s.InsertDate)
                                .FirstOrDefaultAsync();
                        }
                        else
                            issueInterestDocumentInsertDate = issueInterestDocumentTransaction.InsertDate;

                        var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.IssueInterestDocument, domainTransaction.RsCode.ToString(), issueInterestDocumentInsertDate.Value, domainTransaction.CreateDateTime);

                        var issueInterestDocument = new IssueInterestDocumentTransaction
                        {
                            IsSuccess = serviceCallValidate.IsSuccess,
                            RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode,
                            TransactionType = TransactionKind.IssueInterestDocumentReverse,
                            InsertDate = DateTime.Now,
                            BaseDateTime = transaction.InsertDate,
                            Transaction = transaction,
                            RequestZone = null,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            RequestId = domainTransaction.RequestId,
                            TransactionId = domainTransaction.TransactionId,
                            DestinationZone = domainTransaction.RequestZone,
                            FlowIndex = domainTransaction.Index,
                            EndPointAddress = issueInterestDocumentTransaction.EndPointAddress,
                            ReferenceNumber = issueInterestDocumentTransaction.ReferenceNumber,
                            Amount = issueInterestDocumentTransaction.Amount,
                            Message = issueInterestDocumentTransaction.Message.ToSafeString(),
                            ErrorCode = issueInterestDocumentTransaction.ErrorCode.ToSafeString(),
                            SourceDepositNumber = issueInterestDocumentTransaction.SourceDepositNumber,
                            DestinationDepositNumber = issueInterestDocumentTransaction.DestinationDepositNumber,
                            IssueInterestTransactionType = issueInterestDocumentTransaction.IssueInterestTransactionType
                        };

                        await _context.IssueInterestDocumentTransactions.AddAsync(issueInterestDocument);

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"IssueInterestDocumentTransaction Tbl Updated.");
                        else
                            throw new DbUpdateException($"IssueInterestDocumentTransaction Tbl failed Update {domainTransaction.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"IssueInterestDocumentTransaction Trx Not Found: {domainTransaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> AddOrUpdateBlockCreditTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {


            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to BlockCreditTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var blockCreditTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainBlockCreditTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };
                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.BlockCreditTransactions.AddAsync(new BlockCreditTransaction
                    {

                        TransactionId = domainTransaction.TransactionId,
                        ErrorCode = blockCreditTransaction.ErrorCode.ToSafeString(),
                        Amount = blockCreditTransaction.Amount,
                        HashCode = blockCreditTransaction.HashCode.ToSafeString(),
                        Wallet = blockCreditTransaction.Wallet.ToSafeString(),
                        PaymentTerminalType = blockCreditTransaction.PaymentTerminalType.ToSafeString(),
                        GroupType = blockCreditTransaction.GroupType.ToSafeString(),
                        ReferenceNumber = blockCreditTransaction.ReferenceNumber,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        IsSuccess = blockCreditTransaction.IsSuccess,
                        Message = blockCreditTransaction.Message.ToSafeString(),
                        EndPointAddress = blockCreditTransaction.EndPointAddress,
                        BlockType = blockCreditTransaction.BlockType.ToSafeString()

                    });
                    _logger.LogInformation($@"BlockCreditTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    //if (domainTransaction.RsCode == 1)
                    //{


                    //    _context.Notifications.AddAsync(new Notification
                    //    {
                    //        RetryCount = 0,
                    //        InsertDate = DateTime.Now,
                    //        BaseDateTime = transaction.InsertDate,
                    //        NotifKind = NotificationKind.ReceiveInstallmentOffline,
                    //        RequestId = transaction.RequestId,
                    //        Body = "",
                    //        Id = transaction.TransactionId,
                    //        DestinationZone = domainTransaction.RequestZone,
                    //        CreateDateTime = DateTime.Now,



                    //    });
                    //}

                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"BlockCreditTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"BlockCreditTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }


        private async Task<bool> AddOrUpdateRejectSettlementTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {


            bool result;
            var dateTimeNow = DateTime.Now;
            try
            {
                _logger.LogInformation($@"Try to RejectSettlementTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
                var rejectSettlementCreditTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainRejectCompleteSettlementTransaction>();
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
                    if (transaction == null)
                    {
                        transaction = new Transaction
                        {
                            ClientId = domainTransaction.ClientId,
                            TransactionId = domainTransaction.TransactionId,
                            UpdatedDateTime = dateTimeNow,
                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
                            Irreversible = domainTransaction.Irreversible,
                            RequestId = domainTransaction.RequestId,
                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
                        };

                    }
                    else
                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

                    await _context.RejectSettlementTransactions.AddAsync(new RejectSettlementTransaction
                    {
                        TransactionId = domainTransaction.TransactionId,
                        OriginalTransactionId = rejectSettlementCreditTransaction.OriginalTransactionId,
                        ReferenceNumber = rejectSettlementCreditTransaction.ReferenceNumber,
                        RsCode = domainTransaction.RsCode,
                        CreateDateTime = domainTransaction.CreateDateTime,
                        RequestId = domainTransaction.RequestId,
                        TransactionType = (TransactionKind)domainTransaction.DataKind,
                        DestinationZone = domainTransaction.RequestZone,
                        FlowIndex = domainTransaction.Index,
                        RequestZone = null,
                        InsertDate = dateTimeNow,
                        Transaction = transaction,
                        BaseDateTime = transaction.InsertDate,
                        IsSuccess = rejectSettlementCreditTransaction.IsSuccess,
                        Message = rejectSettlementCreditTransaction.Message,
                        EndPointAddress = rejectSettlementCreditTransaction.EndPointAddress,
                        ErrorCode = rejectSettlementCreditTransaction.ErrorCode,
                        SettlementId = rejectSettlementCreditTransaction.SettlementId

                    });
                    _logger.LogInformation($@"RejectSettlementTransaction DbModel created TrxId: {domainTransaction.TransactionId}");

                    //if (domainTransaction.RsCode == 1)
                    //{


                    //    _context.Notifications.AddAsync(new Notification
                    //    {
                    //        RetryCount = 0,
                    //        InsertDate = DateTime.Now,
                    //        BaseDateTime = transaction.InsertDate,
                    //        NotifKind = NotificationKind.ReceiveInstallmentOffline,
                    //        RequestId = transaction.RequestId,
                    //        Body = "",
                    //        Id = transaction.TransactionId,
                    //        DestinationZone = domainTransaction.RequestZone,
                    //        CreateDateTime = DateTime.Now,



                    //    });
                    //}



                    result = await _context.SaveChangesAsync() > 0;

                    if (result)
                        _logger.LogInformation($@"RejectSettlementTransaction Tbl Updated.");
                    else
                        _logger.LogError($@"RejectSettlementTransaction Tbl failed Update TrxId: {domainTransaction.TransactionId}");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> ReverseUnBlockCreditTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"UnBlockCreditReverse:ReverseUnBlockCreditTransaction-Step_Start");

                _logger.LogInformation($@"Try to UnBlockCreditTransactionRevTrx. domainTrx: {domainTransaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == domainTransaction.TransactionId);
                    if (transaction != null)
                    {
                        _logger.LogInformation($@"UnBlockCreditReverse:ReverseUnBlockCreditTransaction-Step:Transaction is not null");

                        var unBlockCreditTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainBlockCreditTransaction>();

                        DateTime? unBlockCreditInsertDate = null;
                        if (unBlockCreditTransaction.InsertDate == null)
                        {
                            unBlockCreditInsertDate = await _context.BlockCreditTransactions.AsNoTracking()
                                .Where(e => e.TransactionId == transaction.TransactionId && e.TransactionType == TransactionKind.ReverseUnBlockCredit)
                                .OrderByDescending(o => o.Id).Select(s => s.InsertDate)
                                .FirstOrDefaultAsync();
                        }
                        else
                            unBlockCreditInsertDate = unBlockCreditTransaction.InsertDate;

                        _logger.LogInformation($"RId- {domainTransaction.RequestId} - ReverseUnBlockCreditTransaction-Options-ReverseUrl: {_options.Esb.UnBlockCreditReverseUrl}");
                        _logger.LogInformation($"RId- {domainTransaction.RequestId} - ReverseUnBlockCreditTransaction-Options-ReverseJobInfo: {_options.Job.ReverseJobInfo.UnBlockCredit.ToSafeJson()}");

                        var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.UnBlockCredit, domainTransaction.RsCode.ToString(), unBlockCreditInsertDate.Value, domainTransaction.CreateDateTime);

                        _logger.LogInformation($@"UnBlockCreditReverse:ReverseUnBlockCreditTransaction-Step: ProcessServiceCall");

                        var unBlockCredit = new BlockCreditTransaction
                        {
                            IsSuccess = serviceCallValidate.IsSuccess,
                            RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode,
                            TransactionType = TransactionKind.ReverseUnBlockCredit,
                            InsertDate = DateTime.Now,
                            BaseDateTime = transaction.InsertDate,
                            Transaction = transaction,
                            RequestZone = null,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            RequestId = domainTransaction.RequestId,
                            TransactionId = domainTransaction.TransactionId,
                            DestinationZone = domainTransaction.RequestZone,
                            FlowIndex = domainTransaction.Index,
                            EndPointAddress = unBlockCreditTransaction.EndPointAddress,
                            ReferenceNumber = unBlockCreditTransaction.ReferenceNumber,
                            Amount = unBlockCreditTransaction.Amount,
                            BlockType = unBlockCreditTransaction.BlockType.ToSafeString(),
                            Message = unBlockCreditTransaction.Message.ToSafeString(),
                            ErrorCode = unBlockCreditTransaction.ErrorCode.ToSafeString(),
                            HashCode = unBlockCreditTransaction.HashCode.ToSafeString(),
                            
                        };

                        _logger.LogInformation($@"UnBlockCreditReverse:ReverseUnBlockCreditTransaction-Step: ReverseTransaction is :{unBlockCredit.ToSafeJson()}");

                        await _context.BlockCreditTransactions.AddAsync(unBlockCredit);

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"UnBlockCreditTransaction Tbl Updated.");
                        else
                            throw new DbUpdateException($"UnBlockCreditTransaction Tbl failed Update {domainTransaction.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"UnBlockCreditTransaction Trx Not Found: {domainTransaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }
            _logger.LogInformation($@"Res: {result}.");
            return result;
        }

        private async Task<bool> ReverseBlockCreditTransaction(DomainTransaction domainTransaction, string transactionObjectString)
        {
            bool result;
            try
            {
                _logger.LogInformation($@"Try to BlockCreditTransactionRevTrx. domainTrx: {domainTransaction.ToJson()},trxObj: {transactionObjectString}.");
                using (_context = new TransactionsContext())
                {
                    var transaction = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == domainTransaction.TransactionId);
                    if (transaction != null)
                    {
                        var blockCreditTransaction = transactionObjectString.JsonDeserializeWithSafeTime<DomainBlockCreditTransaction>();

                        DateTime? blockCreditInsertDate = null;
                        if (blockCreditTransaction.InsertDate == null)
                        {
                            blockCreditInsertDate = await _context.BlockCreditTransactions.AsNoTracking()
                                .Where(e => e.TransactionId == transaction.TransactionId && e.TransactionType == TransactionKind.BlockCredit)
                                .OrderByDescending(o => o.Id).Select(s => s.InsertDate)
                                .FirstOrDefaultAsync();
                        }
                        else
                            blockCreditInsertDate = blockCreditTransaction.InsertDate;

                        _logger.LogInformation($"RId- {domainTransaction.RequestId} - ReverseBlockCreditTransaction-Options-ReverseUrl: {_options.Esb.BlockCreditReverseUrl}");
                        _logger.LogInformation($"RId- {domainTransaction.RequestId} - ReverseBlockCreditTransaction-Options-ReverseJobInfo: {_options.Job.ReverseJobInfo.BlockCredit.ToSafeJson()}");

                        var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.BlockCredit, domainTransaction.RsCode.ToString(), blockCreditInsertDate.Value, domainTransaction.CreateDateTime);

                        var blockCredit = new BlockCreditTransaction
                        {
                            IsSuccess = serviceCallValidate.IsSuccess,
                            RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode,
                            TransactionType = TransactionKind.BlockCreditReverse,
                            InsertDate = DateTime.Now,
                            BaseDateTime = transaction.InsertDate,
                            Transaction = transaction,
                            RequestZone = null,
                            CreateDateTime = domainTransaction.CreateDateTime,
                            RequestId = domainTransaction.RequestId,
                            TransactionId = domainTransaction.TransactionId,
                            DestinationZone = domainTransaction.RequestZone,
                            FlowIndex = domainTransaction.Index,
                            EndPointAddress = blockCreditTransaction.EndPointAddress,
                            ReferenceNumber = blockCreditTransaction.ReferenceNumber,
                            Amount = blockCreditTransaction.Amount,
                            Message = blockCreditTransaction.Message.ToSafeString(),
                            ErrorCode = blockCreditTransaction.ErrorCode.ToSafeString(),
                            HashCode = blockCreditTransaction.HashCode.ToSafeString(),
                            Wallet = blockCreditTransaction.Wallet.ToSafeString(),
                            PaymentTerminalType = blockCreditTransaction.PaymentTerminalType.ToSafeString(),
                            GroupType = blockCreditTransaction.GroupType.ToSafeString(),
                            BlockType = blockCreditTransaction.BlockType.ToSafeString()
                        };

                        await _context.BlockCreditTransactions.AddAsync(blockCredit);

                        result = await _context.SaveChangesAsync() > 0;

                        if (result)
                            _logger.LogInformation($@"BlockCreditTransaction Tbl Updated.");
                        else
                            throw new DbUpdateException($"BlockCreditTransaction Tbl failed Update {domainTransaction.TransactionId}");
                    }
                    else
                        throw new NullReferenceException($@"BlockCreditTransaction Trx Not Found: {domainTransaction.TransactionId}");
                }
            }
            catch (NullReferenceException exception)
            {
                _logger.LogWarning(exception, exception.Message);
                throw new NullReferenceException(exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
                throw;
            }
            finally
            {
                _context.Dispose();
            }

            _logger.LogInformation($@"Res: {result}.");

            return result;
        }

        #endregion
    }
}