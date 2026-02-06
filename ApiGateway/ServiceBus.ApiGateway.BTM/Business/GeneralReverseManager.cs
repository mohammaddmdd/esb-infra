using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Services;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using AssuranceEditTransaction = ServiceBus.ApiGateway.BTM.Models.AssuranceEditTransaction;
using AssuranceTransaction = ServiceBus.ApiGateway.BTM.Models.AssuranceTransaction;
using BillChargeTransaction = ServiceBus.ApiGateway.BTM.Models.BillChargeTransaction;
using ChargingTransaction = ServiceBus.ApiGateway.BTM.Models.ChargingTransaction;
using ChequeWithrawTransaction = ServiceBus.ApiGateway.BTM.Models.ChequeWithrawTransaction;
using DepositStateChangesTransaction = ServiceBus.ApiGateway.BTM.Models.DepositStateChangesTransaction;
using CyberCardTransaction = ServiceBus.ApiGateway.BTM.Models.CyberCardTransaction;
using InstallmentPaymentTransaction = ServiceBus.ApiGateway.BTM.Models.InstallmentPaymentTransaction;
using IssueTransaction = ServiceBus.ApiGateway.BTM.Models.IssueTransaction;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using PayaTransaction = ServiceBus.ApiGateway.BTM.Models.PayaTransaction;
using SatnaTransaction = ServiceBus.ApiGateway.BTM.Models.SatnaTransaction;
using Transaction = ServiceBus.ApiGateway.BTM.Models.Transaction;

namespace ServiceBus.ApiGateway.BTM.Business
{

    public interface IGeneralReverseManager
    {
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
        public GeneralReverseManager(ILogger<GeneralReverseManager> logger, IOptions<Options> options, IReverseHandler reverseHandler, IProcessReverseResponse processServiceCall)
        {
            _logger = logger;
            _options = options.Value;
            _reverseHandler = reverseHandler;
            _processServiceCall = processServiceCall;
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
                                ReverseManager = new SatnaReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<SatnaReverseResult>() : null
                            });
                            break;
                        }
                    case "Paya":
                        {
                            collection.Add(new ReverseCollectionItem
                            {
                                TransactionId = transaction.TransactionId,
                                RequestTransactionId = reqTid,
                                ReverseManager = new PayaReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
                                RequestId = transaction.RequestId,
                                IsReversed = isReversed,
                                FlowIndex = i,
                                ReverseTransaction = isReversed && getReversedResult ? tranReversedModels[i].ToString().JsonDeserialize<PayaReverseResult>() : null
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
                        ReverseManager = new SatnaReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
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
                        ReverseManager = new PayaReverseManager(_options, _logger, _reverseHandler, _processServiceCall),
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

            }
            return res;

        }
    }
}
