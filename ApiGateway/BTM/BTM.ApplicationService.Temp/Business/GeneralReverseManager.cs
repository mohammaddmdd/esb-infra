using BTM.ApplicationService.Temp.Business.BlockCredits;
using BTM.ApplicationService.Temp.Business.CashInCheque;
using BTM.ApplicationService.Temp.Business.CashOutCheque;
using BTM.ApplicationService.Temp.Business.CompleteSettlement;
using BTM.ApplicationService.Temp.Business.IssueInterestDocument;
using BTM.ApplicationService.Temp.Business.PayFacility;
using BTM.ApplicationService.Temp.Business.PodTransferMoney;
using BTM.Domain.AssuranceTransactions;
using BTM.Domain.BillChargeTransactions;
using BTM.Domain.ChargingTransactions;
using BTM.Domain.ChequeWithrawTransactions;
using BTM.Domain.CommissionTransactions;
using BTM.Domain.CurrencyExchangeRequestAndGetResponseTransactions;
using BTM.Domain.CyberCardTransactions;
using BTM.Domain.DepositStateChangesTransactions;
using BTM.Domain.InstallmentPaymentTransactions;
using BTM.Domain.IssueTransactions;
using BTM.Domain.PayaTransactions;
using BTM.Domain.SatnaB2CTransactions;
using BTM.Domain.SatnaTransactions;
using BTM.Domain.Transactions;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.ExternalRequestHandler.Queue;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.Business
{

    public interface IGeneralReverseManager
    {
        ArdReverseManager GetArdReverseManager();
        List<ReverseCollectionItem> GetReverseCollection(Transaction transaction);
        IDomainReverseTransaction GetReverseData(BaseTransactionModel transaction);
        List<ReverseCollectionItem> GetReverseCollection(Transaction transaction, bool getReversedResult, List<object> tranReversedModels, List<string> tranKindReversed = null);
    }
    public class GeneralReverseManager : IGeneralReverseManager
    {
        private readonly ILogger<GeneralReverseManager> _logger;
        private readonly Options _options;
        private readonly IReverseHandler _reverseHandler;
        private readonly IProcessReverseResponse _processServiceCall;
        private readonly IProcessInquiryResponse _processInquiryServiceCall;
        private readonly IQueueRequestHandler _queueRequestHandler;
        private readonly QueueConfiguration _queueConfig;


        public GeneralReverseManager(
            ILogger<GeneralReverseManager> logger,
            Options options,
            IReverseHandler reverseHandler,
            IProcessReverseResponse processServiceCall, IProcessInquiryResponse processInquiryServiceCall, IQueueRequestHandler queueRequestHandler, QueueConfiguration queueConfig)
        {
            _logger = logger;
            _options = options;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
            _processInquiryServiceCall = processInquiryServiceCall;
            _queueRequestHandler = queueRequestHandler;
            _queueConfig = queueConfig;
        }

        public ArdReverseManager GetArdReverseManager()
        {
            return new ArdReverseManager(_options, _logger, _reverseHandler, _processServiceCall);
        }

        public List<ReverseCollectionItem> GetReverseCollection(Transaction transaction, bool getReversedResult, List<object> tranReversedModels, List<string> tranKindReversed = null)
        {
            var collection = new List<ReverseCollectionItem>();

            var tranKindStep = transaction.TransactionKindStep?.SplitString(",");
            tranKindReversed = tranKindReversed ?? transaction.TransactionKindReversed?.SplitString(",").ToList();
            tranReversedModels = tranReversedModels ?? transaction.ReversedObject?.JsonDeserialize<List<object>>();
            if (tranKindStep == null || !tranKindStep.Any())
                return null;

            var trxExtraPartStartIndex = transaction.ReusedCount > 0 ? tranKindStep.Length * transaction.ReusedCount : 0;
            for (var i = 0; i < tranKindStep.Length; i++)
            {
                var isReversed = tranKindReversed?.Count > i && tranKindStep[i] == tranKindReversed[i] && tranReversedModels?.Count > i;
                var tempIndex = trxExtraPartStartIndex + i;
                var reqTid = $"{transaction.TransactionId}{(tempIndex > 0 ? $"-{tempIndex}" : "")}";
                switch (tranKindStep[i])
                {
                    case "IssueDocument":
                        {

                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new IssueReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<IssueReverseResult>() : null
                            });
                            break;
                        }
                    case "ComprehensiveBillPayment":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new BillReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<BillChargeReverseResult>() : null
                            });
                            break;
                        }
                    case "ComprehensiveChargePayment":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new ChargeReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<ChargingReverseResult>() : null
                            });
                            break;
                        }
                    case "Assurance":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new AssuranceReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed ? tranReversedModels[i].ToString().JsonDeserialize<AssuranceReverseResult>() : null
                            });
                            break;
                        }
                    case "Satna":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new SatnaReverseManager(_options, _logger, _reverseHandler, _processServiceCall, _queueConfig, _queueRequestHandler),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<SatnaReverseResult>() : null
                            });
                            break;
                        }
                    case "SatnaB2C":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new SatnaB2CReverseManager(_options, _logger, _reverseHandler, _processServiceCall, _queueConfig, _queueRequestHandler),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<SatnaB2CReverseResult>() : null
                            });
                            break;
                        }
                    case "SatnaB2B":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new SatnaB2BReverseManager(_options, _logger, _reverseHandler, _processServiceCall, _queueConfig, _queueRequestHandler),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<SatnaB2BReverseResult>() : null
                            });
                            break;
                        }
                    case "Paya":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new PayaReverseManager(_options, _logger, _reverseHandler, _processServiceCall, _queueRequestHandler, _queueConfig),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<PayaReverseResult>() : null
                            });
                            break;
                        }
                    case "PayaFromBranch":
                        {
                            _logger.LogWarning("PayaFromBranch Not Implemented.");
                            break;
                        }
                    case "PayaSatnaAsync":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new PayaSatnaAsyncReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<PayaSatnaAsyncReverseResult>() : null
                            });
                            break;
                        }
                    case "ChequeWithraw":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new ChequeWithdrawReverse(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<ChequeWithrawReverseResult>() : null
                            });
                            break;
                        }
                    case "AssuranceEdit":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new AssuranceEditReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<AssuranceEditReverseResult>() : null
                            });
                            break;
                        }
                    case "InstallmentPayment":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new InstallmentPaymentManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<InstallmentPaymentReverseResult>() : null
                            });
                            break;
                        }
                    case "InstallmentRepayment":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new InstallmentRepaymentManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<InstallmentPaymentReverseResult>() : null
                            });
                            break;
                        }
                    case "ArdPayment":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                                ReverseManager = new ArdReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed ? tranReversedModels[i].ToString().JsonDeserialize<ArdReverseResult>() : null
                            });
                            break;
                        }
                    case "PayOrder":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new TransferCardReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed ? tranReversedModels[i].ToString().JsonDeserialize<TransferCardReverseResult>() : null
                            });
                            break;
                        }
                    case "LoanSettlement":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new LoanSettlementManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<InstallmentPaymentReverseResult>() : null
                            });
                            break;
                        }
                    case "LoanSettlementIb1":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new LoanSettlementManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<InstallmentPaymentReverseResult>() : null
                            });
                            break;
                        }
                    case "ReceiveInstallmentPod":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new ReceivePodInstallmentReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<ReceivePodInstallmentReverseResult>() : null
                            });
                            break;
                        }
                    case "BlockDeposit":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new BlockDepositReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<BlockDepositReverseResult>() : null
                            });
                            break;
                        }
                    case "FullBlockDeposit":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new FullBlockDepositReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<FullBlockDepositReverseResult>() : null
                            });
                            break;
                        }
                    case "UnblockDeposit":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new UnBlockDepositReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<UnBlockDepositReverseResult>() : null
                            });
                            break;
                        }
                    case "BlockAmountForSiagh":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new BlockAmountForSiaghReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<BlockDepositReverseResult>() : null
                            });
                            break;
                        }
                    case "UnBlockAmountForSiagh":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new UnBlockAmountForSiaghReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<UnBlockDepositReverseResult>() : null
                            });
                            break;
                        }
                    case "CyberCard":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new CyberCardReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<CyberCardReverseResult>() : null
                            });
                            break;
                        }
                    case "IntegrationInstallmentPayment":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new IntegrationInstallmentPaymentReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<InstallmentPaymentReverseResult>() : null
                            });
                            break;
                        }
                    case "Commission":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new CommissionReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<CommissionReverseResult>() : null
                            });
                            break;
                        }
                    case "InstallmentOffline":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new InstalmentOfflineReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<InstalmentOfflineReverseResult>() : null
                            });
                            break;
                        }
                    case "PodBlockAccount":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new PodBlockAccountReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<PodBlockAccountReverseResult>() : null
                            });
                            break;
                        }
                    case "PodUnblockCustomerAccount":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new PodUnblockCustomerAccountReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<PodUnblockCustomerAccountResult>() : null
                            });
                            break;
                        }
                    case "BillPayment":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new BillPaymentReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<BillChargeReverseResult>() : null
                            });
                            break;
                        }
                    case "ChargeCard":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new ChargeCardReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<ChargeCardPaymentReverseResult>() : null
                            });
                            break;
                        }
                    case "ScoreUsage":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new ScoreUsageReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<ScoreUsageReverseResult>() : null
                            });
                            break;
                        }

                    case "CurrencyExchangeRequestAndGetResponse":
                        {

                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new CurrencyExchangeRequestAndGetResponseReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<CurrencyExchangeRequestAndGetResponseReverseResult>() : null
                            });
                            break;
                        }
                    //case "SameSession":
                    //    {

                    //        collection.Add(new ReverseCollectionItem
                    //        {
                    //            TransactionId = transaction.TransactionId,
                    //            RequestTransactionId = reqTid,
                    //            ReverseManager = new SameSessionReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                    //            RequestId = transaction.RequestId,
                    //            IsReversed = isReversed,
                    //            FlowIndex = i,
                    //            ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<DomainReverseTransaction>() : null
                    //        });
                    //        break;
                    //    }
                    case "PodIssueDocument":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new PodIssueDocumentReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<PodIssueDocumentReverseResult>() : null
                            });
                            break;
                        }

                    case "Ipg":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new IpgReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed ? tranReversedModels[i].ToString().JsonDeserialize<IpgReverseResult>() : null
                            });
                            break;
                        }

                    case "BlockDepositWithoutAmountPhoenix":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new BlockDepositWithoutAmountPhoenixReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<BlockDepositWithoutAmountPhoenixReverseResult>() : null
                            });
                            break;
                        }
                    case "UnBlockDepositWithoutAmountPhoenix":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new UnBlockDepositWithoutAmountPhoenixReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<BlockDepositWithoutAmountPhoenixReverseResult>() : null
                            });
                            break;
                        }

                    case "CashingCheque":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new CashingChequeReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<CashingChequeReverseResult>() : null
                            });
                            break;
                        }

                    case "OpeningLongTermDeposit":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new OpeningLongTermDepositReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<OpeningLongTermDepositReverseResult>() : null
                            });
                            break;
                        }

                    case "FullUnblockDepositWithoutAmountPhoenix":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new FullUnblockDepositWithoutAmountPhoenixReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<FullUnblockDepositWithoutAmountPhoenixReverseResult>() : null
                            });
                            break;
                        }
                    case "BlockDepositAmountPhoenix":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new BlockDepositAmountPhoenixReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<BlockDepositAmountPhoenixReverseResult>() : null
                            });
                            break;
                        }

                    case "ShopTopUPCharge_inquiry":
                    case "ShopTopUPCharge_inquiryReverse":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new ShopPurchaseWithFinancialReverseManager(_options, _logger, _reverseHandler, _processInquiryServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<ShopPurchaseWithFinancialReverseResult>() : null
                            });
                            break;
                        }
                    case "DepositUsage":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new DepositUsageReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<DepositUsageReverseResult>() : null
                            });
                            break;
                        }
                    case "UnBlockDepositAmountPhoenix":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new UnBlockDepositAmountPhoenixReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<BlockDepositWithoutAmountPhoenixReverseResult>() : null
                            });
                            break;
                        }
                    case "BlockDepositMortgageAmountPhoenix":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new BlockDepositMortgageAmountPhoenixReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<BlockDepositWithoutAmountPhoenixReverseResult>() : null
                            });
                            break;
                        }
                    case "UnBlockDepositMortgageAmountPhoenix":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new UnBlockDepositMortgageAmountPhoenixReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<UnBlockDepositMortgageAmountPhoenixReverseResult>() : null
                            });
                            break;
                        }
                    case "PodShaparakIssueDocument":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new PodShaparakIssueDocumentReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<PodShaparakIssueDocumentReverseResult>() : null
                            });
                            break;
                        }

                    case "CancelFullBlockDeposit":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new CancelFullBlockDepositReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<CancelFullBlockDepositReverseResult>() : null
                            });
                            break;
                        }
                    case "CompleteSettlement":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new CompleteSettlementReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<CompleteSettlementReverseResult>() : null
                            });
                            break;
                        }
                    case "PodTransferMoneyV2":
                    case "PodTransferMoney":
                        {
                            _logger.LogInformation($"GeneralReverseManager.GetReverseCollection => TrnsactionKindStep {tranKindStep[i]}");
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new PodTransferMoneyReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<PodTransferMoneyReverseResult>() : null
                            });
                            break;
                        }
                    case "CashOutCheque":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new CashOutChequeReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<CashOutChequeReverseResult>() : null
                            });
                            break;
                        }
                    case "CashInCheque":
                        {
                            _logger.LogInformation($@"CashInReverse:GeneralReverseManager-Case-Step");
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new CashInChequeReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<CashInChequeReverseResult>() : null
                            });
                            break;
                        }

                    case "PayFacility":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new PayFacilityReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<PayFacilityReverseResult>() : null
                            });
                            break;
                        }
                    case "IssueInterestDocument":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new IssueInterestDocumentReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<IssueInterestDocumentReverseResult>() : null
                            });
                            break;
                        }
                    case "UnBlockCredit":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new UnBlockCreditReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<UnBlockCreditReverseResult>() : null
                            });
                            break;
                        }
                    case "BlockCredit":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new BlockCreditReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<BlockCreditReverseResult>() : null
                            });
                            break;
                        }
                }

            }
            return collection;
        }

        public List<ReverseCollectionItem> GetReverseCollection(Transaction transaction)
        {
            var collection = new List<ReverseCollectionItem>();
            if (transaction.ArdTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.ArdPayment) && !transaction.ArdTransactions.Any(a => a.IsSuccess && a.State == ArdInvoiceTransferState.ReverseSucceeded))
                collection.Add(new ReverseCollectionItem
                {
                    TransactionId = transaction.TransactionId,
                    RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                    FlowIndex = 0,
                    ReverseManager = new ArdReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                    IsReversed = false,
                    RequestId = transaction.RequestId
                });
            else
            {
                if (transaction.IssueTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.IssueDocument && !string.IsNullOrWhiteSpace(a.BillSerialNumber)))
                {
                    var reversedTrans = transaction.IssueTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.IssueDocumentReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.IssueTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.IssueDocument && !string.IsNullOrWhiteSpace(a.BillSerialNumber)).FlowIndex,
                        ReverseManager = new IssueReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.BillChargeTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode))
                                                                && a.TransactionType == TransactionKind.ComprehensiveBillPayment
                                                                && !string.IsNullOrEmpty(a.Guid)
                                                                && !string.IsNullOrEmpty(a.PaymentId)
                                                                && !string.IsNullOrEmpty(a.BillId)
                                                                && !string.IsNullOrEmpty(a.TraceNo)
                                                                && !string.IsNullOrEmpty(a.ReferenceNo)))
                {
                    var reversedTrans = transaction.BillChargeTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.ComprehensiveBillPaymentReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.BillChargeTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode))
                                                                             && a.TransactionType == TransactionKind.ComprehensiveBillPayment
                                                                             && !string.IsNullOrEmpty(a.Guid)
                                                                             && !string.IsNullOrEmpty(a.PaymentId)
                                                                             && !string.IsNullOrEmpty(a.BillId)
                                                                             && !string.IsNullOrEmpty(a.TraceNo)
                                                                             && !string.IsNullOrEmpty(a.ReferenceNo)).FlowIndex,
                        ReverseManager = new BillReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.ChargingTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode))
                                                              && a.TransactionType == TransactionKind.ComprehensiveChargePayment
                                                              && !string.IsNullOrEmpty(a.Guid)
                                                              && !string.IsNullOrEmpty(a.ProductItems)
                                                              && !string.IsNullOrEmpty(a.TraceNo)
                                                              && !string.IsNullOrEmpty(a.ReferenceNo)))
                {
                    var reversedTrans = transaction.ChargingTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.ComprehensiveChargePaymentReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.ChargingTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode))
                                                                                && a.TransactionType == TransactionKind.ComprehensiveChargePayment
                                                                                && !string.IsNullOrEmpty(a.Guid)
                                                                                && !string.IsNullOrEmpty(a.ProductItems)
                                                                                && !string.IsNullOrEmpty(a.TraceNo)
                                                                                && !string.IsNullOrEmpty(a.ReferenceNo)).FlowIndex,
                        ReverseManager = new ChargeReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.AssuranceTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.Assurance && !string.IsNullOrEmpty(a.Serial)))
                {
                    var reversedTrans = transaction.AssuranceTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.AssuranceReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.AssuranceTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.Assurance && !string.IsNullOrEmpty(a.Serial)).FlowIndex,
                        ReverseManager = new AssuranceReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.SatnaTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.Satna))
                {
                    var reversedTrans = transaction.SatnaTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.SatnaReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.SatnaTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.Satna).FlowIndex,
                        ReverseManager = new SatnaReverseManager(_options, _logger, _reverseHandler, _processServiceCall, _queueConfig, _queueRequestHandler),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.SatnaB2CTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.SatnaB2C))
                {
                    var reversedTrans = transaction.SatnaB2CTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.SatnaB2CReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.SatnaB2CTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.SatnaB2C).FlowIndex,
                        ReverseManager = new SatnaB2CReverseManager(_options, _logger, _reverseHandler, _processServiceCall, _queueConfig, _queueRequestHandler),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.PayaTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.Paya))
                {
                    var reversedTrans = transaction.PayaTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.PayaReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.PayaTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.Paya).FlowIndex,
                        ReverseManager = new PayaReverseManager(_options, _logger, _reverseHandler, _processServiceCall, _queueRequestHandler, _queueConfig),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.PayaTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.PayaFromBranch))
                {
                    var reversedTrans = transaction.PayaTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.PayaFromBranchReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.PayaTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.PayaFromBranch).FlowIndex,
                        ReverseManager = new PayaFromBranchReverseManager(_options, _logger, _reverseHandler, _processServiceCall, _queueRequestHandler, _queueConfig),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.ChequeWithrawTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.ChequeWithraw && !string.IsNullOrWhiteSpace(a.TransactionCode)))
                {
                    var reversedTrans = transaction.ChequeWithrawTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.ChequeWithrawReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.ChequeWithrawTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.ChequeWithraw && !string.IsNullOrWhiteSpace(a.TransactionCode)).FlowIndex,
                        ReverseManager = new ChequeWithdrawReverse(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });

                }

                if (transaction.AssuranceEditTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.AssuranceEdit && !string.IsNullOrWhiteSpace(a.Serial)))
                {
                    var reversedTrans = transaction.AssuranceEditTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.AssuranceEditReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.AssuranceEditTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.AssuranceEdit && !string.IsNullOrWhiteSpace(a.Serial)).FlowIndex,
                        ReverseManager = new AssuranceEditReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.InstallmentPaymentTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.InstallmentPayment))
                {
                    var reversedTrans = transaction.InstallmentPaymentTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.InstallmentPaymentReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.InstallmentPaymentTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.InstallmentPayment).FlowIndex,
                        ReverseManager = new InstallmentPaymentManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.InstallmentPaymentTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.LoanSettlement))
                {
                    var reversedTrans = transaction.InstallmentPaymentTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.LoanSettlementReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.InstallmentPaymentTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.LoanSettlement).FlowIndex,
                        ReverseManager = new LoanSettlementManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.InstallmentPaymentTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.ReceiveInstallmentPodReverse))
                {
                    var reversedTrans = transaction.InstallmentPaymentTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.ReceiveInstallmentPodReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.InstallmentPaymentTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.ReceiveInstallmentPodReverse).FlowIndex,
                        ReverseManager = new ReceivePodInstallmentReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.DepositStateChangesTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.BlockDeposit))
                {
                    var reversedTrans = transaction.DepositStateChangesTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.BlockDepositReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.DepositStateChangesTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.BlockDeposit).FlowIndex,
                        ReverseManager = new BlockDepositReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.DepositStateChangesTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.FullBlockDeposit))
                {
                    var reversedTrans = transaction.DepositStateChangesTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.FullBlockDepositReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.DepositStateChangesTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.FullBlockDeposit).FlowIndex,
                        ReverseManager = new FullBlockDepositReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.DepositStateChangesTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.UnblockDeposit))
                {
                    var reversedTrans = transaction.DepositStateChangesTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.UnblockDepositReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.DepositStateChangesTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.UnblockDeposit).FlowIndex,
                        ReverseManager = new UnBlockDepositReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.CommissionTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.Commission))
                {
                    var reversedTrans = transaction.CommissionTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.CommissionReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.CommissionTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.Commission).FlowIndex,
                        ReverseManager = new CommissionReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }
                if (transaction.DepositStateChangesTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.PodBlockAccountReverse))
                {
                    var reversedTrans = transaction.DepositStateChangesTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.PodBlockAccountReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.DepositStateChangesTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.PodBlockAccountReverse).FlowIndex,
                        ReverseManager = new PodBlockAccountReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.CurrencyExchangeRequestAndGetResponseTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.CurrencyExchangeRequestAndGetResponse))
                {
                    var reversedTrans = transaction.CurrencyExchangeRequestAndGetResponseTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.CurrencyExchangeRequestAndGetResponseReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.CurrencyExchangeRequestAndGetResponseTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.CurrencyExchangeRequestAndGetResponse).FlowIndex,
                        ReverseManager = new CurrencyExchangeRequestAndGetResponseReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }
                if (transaction.PodIssueDocumentTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.PodIssueDocumentReverse))
                {
                    var reversedTrans = transaction.PodIssueDocumentTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.PodIssueDocumentReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.PodIssueDocumentTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.PodIssueDocumentReverse).FlowIndex,
                        ReverseManager = new PodIssueDocumentReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }

                if (transaction.DepositStateChangesTransactions.Any(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.CancelFullBlockDeposit))
                {
                    var reversedTrans = transaction.DepositStateChangesTransactions.FirstOrDefault(a => a.IsSuccess && a.TransactionType == TransactionKind.CancelFullBlockDepositReverse);

                    collection.Add(new ReverseCollectionItem
                    {
                        TransactionId = transaction.TransactionId,
                        RequestTransactionId = $"{transaction.TransactionId}{(transaction.ReusedCount > 0 ? "-" + transaction.ReusedCount : "")}",
                        FlowIndex = transaction.DepositStateChangesTransactions.First(a => (a.IsSuccess || _options.Job.ReverseJobInfo.UnSuccessTrxRsCodesNeedReverse.Any(n => n == a.RsCode)) && a.TransactionType == TransactionKind.CancelFullBlockDeposit).FlowIndex,
                        ReverseManager = new CancelFullBlockDepositReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                        IsReversed = reversedTrans != null,
                        ReverseTransaction = GetReverseData(reversedTrans),
                        RequestId = transaction.RequestId
                    });
                }


            }
            return collection;
        }

        public IDomainReverseTransaction GetReverseData(BaseTransactionModel transaction)
        {
            DomainReverseTransaction res = null;
            if (transaction == null)
                return null;

            switch (transaction.TransactionType)
            {
                case TransactionKind.IssueDocumentReverse:
                    var issueReverseTrans = (IssueTransaction)transaction;
                    res = new IssueReverseResult
                    {
                        DocNumber = issueReverseTrans.DocNumber,
                        SerialNumber = issueReverseTrans.BillSerialNumber,
                        TransactionCode = issueReverseTrans.TransactionCode,
                        TransactionDate = issueReverseTrans.InsertDate,
                        TransactionKind = issueReverseTrans.TransactionType,
                    };
                    break;
                case TransactionKind.ComprehensiveBillPaymentReverse:
                    var billingReverseTrans = (BillChargeTransaction)transaction;
                    res = new BillChargeReverseResult
                    {
                        DocNumber = billingReverseTrans.FileNumber,
                        SerialNumber = billingReverseTrans.BillId,
                        RefNumber = billingReverseTrans.ReferenceNo,
                        SeqCounter = billingReverseTrans.TraceNo,
                        TransactionKind = billingReverseTrans.TransactionType,
                        TransactionDate = billingReverseTrans.InsertDate
                    };
                    break;
                case TransactionKind.ComprehensiveChargePaymentReverse:
                    var chargingReverseTrans = (ChargingTransaction)transaction;
                    res = new ChargingReverseResult
                    {
                        SerialNumber = chargingReverseTrans.SerialNum,
                        RefNumber = chargingReverseTrans.ReferenceNo,
                        SeqCounter = chargingReverseTrans.TraceNo,
                        TransactionKind = chargingReverseTrans.TransactionType,
                        TransactionDate = chargingReverseTrans.InsertDate
                    };
                    break;
                case TransactionKind.AssuranceReverse:
                    var assuranceReverseTrans = (AssuranceTransaction)transaction;
                    res = new AssuranceReverseResult
                    {
                        TransactionCode = assuranceReverseTrans.TransactionCode,
                        SerialNumber = assuranceReverseTrans.Serial,
                        TransactionKind = assuranceReverseTrans.TransactionType,
                        TransactionDate = assuranceReverseTrans.InsertDate

                    };
                    break;
                case TransactionKind.SatnaReverse:
                    var satnaReverseTrans = (SatnaTransaction)transaction;
                    res = new SatnaReverseResult
                    {
                        TransactionCode = satnaReverseTrans.TransactionCode,
                        RefNumber = satnaReverseTrans.UserReferenceNumber,
                        SeqCounter = satnaReverseTrans.SpecialNumber,
                        TransactionDate = satnaReverseTrans.InsertDate
                    };
                    break;

                case TransactionKind.SatnaB2CReverse:
                    var satnaB2CReverseTrans = (SatnaB2CTransaction)transaction;
                    res = new SatnaB2CReverseResult
                    {
                        TransactionDate = satnaB2CReverseTrans.InsertDate
                    };
                    break;

                case TransactionKind.PayaReverse:
                    var payaReverseTrans = (PayaTransaction)transaction;
                    res = new PayaReverseResult
                    {
                        TransactionCode = payaReverseTrans.TransactionCode,
                        SerialNumber = payaReverseTrans.TransferMoneyBillNumber,
                        SeqCounter = payaReverseTrans.SpecialNumber,
                        TransactionDate = payaReverseTrans.InsertDate,
                        RefNumber = payaReverseTrans.EndToEndId
                    };
                    break;

                case TransactionKind.PayaFromBranchReverse:
                    var payaFromBranchReverseTrans = (PayaTransaction)transaction;
                    _logger.LogWarning("PayaFromBranchReverseResult Not Implemented.");
                    break;

                case TransactionKind.ChequeWithrawReverse:
                    var chequeWithrawReverseTrans = (ChequeWithrawTransaction)transaction;
                    res = new ChequeWithrawReverseResult
                    {
                        TransactionCode = chequeWithrawReverseTrans.TransactionCode,
                        SerialNumber = chequeWithrawReverseTrans.Serial,
                        SeqCounter = chequeWithrawReverseTrans.Seri,
                        TransactionDate = chequeWithrawReverseTrans.InsertDate
                    };
                    break;

                case TransactionKind.AssuranceEditReverse:
                    var assuranceEditReverseTrans = (AssuranceEditTransaction)transaction;
                    res = new AssuranceEditReverseResult
                    {
                        TransactionCode = assuranceEditReverseTrans.TransactionCode,
                        SerialNumber = assuranceEditReverseTrans.Serial,
                        TransactionDate = assuranceEditReverseTrans.InsertDate
                    };
                    break;

                case TransactionKind.InstallmentPaymentReverse:
                    var reversedTrans = (InstallmentPaymentTransaction)transaction;
                    res = new InstallmentPaymentReverseResult
                    {
                        TransactionCode = reversedTrans.TransactionCode,
                        DocNumber = reversedTrans.FileNumber,
                        TransactionDate = reversedTrans.InsertDate,
                        TransactionKind = reversedTrans.TransactionType
                    };
                    break;

                case TransactionKind.LoanSettlementReverse:
                    var loanSettlementReverseTrans = (InstallmentPaymentTransaction)transaction;
                    res = new InstallmentPaymentReverseResult
                    {
                        TransactionCode = loanSettlementReverseTrans.TransactionCode,
                        DocNumber = loanSettlementReverseTrans.FileNumber,
                        TransactionDate = loanSettlementReverseTrans.InsertDate,
                        TransactionKind = loanSettlementReverseTrans.TransactionType
                    };
                    break;

                case TransactionKind.ReceiveInstallmentPodReverse:
                    var receiveInstallmentPodReverseTrans = (InstallmentPaymentTransaction)transaction;
                    res = new InstallmentPaymentReverseResult
                    {
                        TransactionCode = receiveInstallmentPodReverseTrans.TransactionCode,
                        DocNumber = receiveInstallmentPodReverseTrans.FileNumber,
                        TransactionDate = receiveInstallmentPodReverseTrans.InsertDate,
                        TransactionKind = receiveInstallmentPodReverseTrans.TransactionType
                    };
                    break;

                case TransactionKind.BlockDepositReverse:
                    var blockDepositReverseTrans = (DepositStateChangesTransaction)transaction;
                    res = new BlockDepositReverseResult()
                    {
                        TransactionCode = blockDepositReverseTrans.TransactionCode,
                        TransactionDate = blockDepositReverseTrans.InsertDate,
                        TransactionKind = blockDepositReverseTrans.TransactionType
                    };
                    break;

                case TransactionKind.FullBlockDepositReverse:
                    var fullblockDepositReverseTrans = (DepositStateChangesTransaction)transaction;
                    res = new BlockDepositReverseResult()
                    {
                        TransactionCode = fullblockDepositReverseTrans.TransactionCode,
                        TransactionDate = fullblockDepositReverseTrans.InsertDate,
                        TransactionKind = fullblockDepositReverseTrans.TransactionType
                    };
                    break;

                case TransactionKind.UnblockDepositReverse:
                    var unblockDepositReverseTrans = (DepositStateChangesTransaction)transaction;
                    res = new UnBlockDepositReverseResult()
                    {
                        TransactionCode = unblockDepositReverseTrans.TransactionCode,
                        TransactionDate = unblockDepositReverseTrans.InsertDate,
                        TransactionKind = unblockDepositReverseTrans.TransactionType
                    };
                    break;
                case TransactionKind.CyberCardReverse:
                    var cyberCardReverseTrans = (CyberCardTransaction)transaction;
                    res = new CyberCardReverseResult()
                    {
                        ReferenceNumber = cyberCardReverseTrans.ReferenceNumber,
                        TransactionDate = cyberCardReverseTrans.InsertDate,
                        TransactionKind = cyberCardReverseTrans.TransactionType
                    };
                    break;
                case TransactionKind.CommissionReverse:
                    var commissionReverseTrans = (CommissionTransaction)transaction;
                    res = new CommissionReverseResult()
                    {
                        DocumentNumbers = commissionReverseTrans?.DocumentNumber?.Split(",")
                    };
                    break;
                case TransactionKind.InstallmentOfflineReverse:
                    var instalmentOfflineReverseTrans = (InstallmentPaymentTransaction)transaction;
                    res = new InstalmentOfflineReverseResult
                    {
                        TransactionDate = instalmentOfflineReverseTrans.InsertDate,
                        TransactionKind = instalmentOfflineReverseTrans.TransactionType,
                        TransactionCode = instalmentOfflineReverseTrans.TransactionCode
                    };
                    break;
                case TransactionKind.CurrencyExchangeRequestAndGetResponseReverse:
                    var currencyExchangeRequestAndGetResponseReverseTransaction = (CurrencyExchangeTransaction)transaction;
                    res = new CurrencyExchangeRequestAndGetResponseReverseResult
                    {
                        TransactionCode = currencyExchangeRequestAndGetResponseReverseTransaction.TransactionCode,
                        TransactionDate = currencyExchangeRequestAndGetResponseReverseTransaction.InsertDate,
                        TransactionKind = currencyExchangeRequestAndGetResponseReverseTransaction.TransactionType
                    };
                    break;

                case TransactionKind.CancelFullBlockDepositReverse:
                    var cancelFullBlockDepositReverseTransaction = (DepositStateChangesTransaction)transaction;
                    res = new CancelFullBlockDepositReverseResult
                    {
                        TransactionCode = cancelFullBlockDepositReverseTransaction.TransactionCode,
                        TransactionDate = cancelFullBlockDepositReverseTransaction.InsertDate,
                        TransactionKind = cancelFullBlockDepositReverseTransaction.TransactionType
                    };
                    break;
            }
            return res;
        }
    }
}