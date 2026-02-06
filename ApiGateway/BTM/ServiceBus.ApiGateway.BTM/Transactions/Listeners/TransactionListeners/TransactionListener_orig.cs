//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using Apache.NMS;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Options;
//using Serilog.Context;
//using ServiceBus.ApiGateway.BTM.Business;
//using ServiceBus.ApiGateway.BTM.DomainModels;
//using ServiceBus.ApiGateway.BTM.Helpers;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.ApiGateway.Core.Business.Models;
//using ServiceBus.ApiGateway.Core.Business.TransactionModels;
//using Spring.Messaging.Nms.Core;
//using ArdTransaction = BTM.Domain.ArdPayments.Entities.ArdTransaction;
//using AssuranceEditTransaction = BTM.Domain.AssuranceTransactions.AssuranceEditTransaction;
//using AssuranceTransaction = BTM.Domain.AssuranceTransactions.AssuranceTransaction;
//using BillChargeTransaction = BTM.Domain.BillChargeTransactions.BillChargeTransaction;
//using ChargingTransaction = BTM.Domain.ChargingTransactions.ChargingTransaction;
//using ChequeWithrawTransaction = BTM.Domain.ChequeWithrawTransactions.ChequeWithrawTransaction;
//using InstallmentPaymentTransaction = BTM.Domain.InstallmentPaymentTransactions.InstallmentPaymentTransaction;
//using IssueSecondaryCard = BTM.Domain.IssueSecondaryCards.IssueSecondaryCard;
//using IssueTransaction = BTM.Domain.IssueTransactions.IssueTransaction;
//using PayaTransaction = BTM.Domain.PayaTransactions.PayaTransaction;
//using ProxyReverseTransaction = BTM.Domain.ProxyReverseTransactions.ProxyReverseTransaction;
//using ReverseJobInfo = BTM.Domain.ReverseJobInfos.ReverseJobInfo;
//using SatnaTransaction = BTM.Domain.SatnaTransactions.SatnaTransaction;
//using Transaction = BTM.Domain.Transactions.Transaction;
//using TransferCardTransaction = BTM.Domain.TransferCards.TransferCardTransaction;
//using DepositStateChangesTransaction = BTM.Domain.DepositStateChangesTransactions.DepositStateChangesTransaction;
//using ReceivePodInstallmentTransaction = BTM.Domain.ReceivePodInstallmentTransactions.ReceivePodInstallmentTransaction;
//using DirectChargingTransaction = BTM.Domain.DirectChargingTransactions.DirectChargingTransaction;
//using CyberCardTransaction = BTM.Domain.CyberCardTransactions.CyberCardTransaction;
//using SatnaB2CTransaction = BTM.Domain.SatnaB2CTransactions.SatnaB2CTransaction;
//using SatnaB2BTransaction = BTM.Domain.SatnaB2BTransactions.SatnaB2BTransaction;
//using CommissionTransaction = BTM.Domain.CommissionTransactions.CommissionTransaction;
//using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
//using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
//using BTM.Domain.Notifications;
//using BTM.Domain.TopUpTransactions;
//using BTM.Domain.ArdPayments.Entities;
//using BTM.Domain.CharityPaymentTransactions;
//using BTM.Domain.BcpTopupTransactions;
//using BTM.Domain.PinChargePurchaseTransactions;
//using BTM.Domain.PolPaymentOrderTransactions;
//using BTM.Domain.ChargeTopupPaymentTransaction;
//using BTM.ApplicationService.Temp.DomainModels;
//using ServiceBus.ApiGateway.Core.Business.Helper;
//using BTM.Domain.ThirdPartyPaymentTransactions;
//using BTM.Domain.BillPaymentTransaction;

//namespace ServiceBus.ApiGateway.BTM.GeneralModels
//{
//    public class TransactionListener : IMessageListener
//    {
//        private readonly ILogger<TransactionListener> _logger;
//        private readonly Configs.Options _options;
//        private string _requestId;
//        private TransactionsContext _context;
//        private readonly IActiveMqHandler _activeMqHandler;
//        private readonly IProcessReverseResponse _processServiceCall;

//        public TransactionListener(
//            ILogger<TransactionListener> logger,
//            IOptions<Configs.Options> options,
//            IActiveMqHandler activeMqHandler,
//            IProcessReverseResponse processServiceCall
//            )
//        {
//            _logger = logger;
//            _options = options.Value;
//            _activeMqHandler = activeMqHandler;
//            _processServiceCall = processServiceCall;
//        }

//        public void OnMessage(IMessage message)
//        {
//            ITextMessage textMessage = null;
//            try
//            {
//                textMessage = message as ITextMessage;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, ex.Message);
//            }

//            if (textMessage != null)
//            {
//                _requestId = textMessage?.Properties["RequestId"]?.ToString() ?? "";

//                using (LogContext.PushProperty("JobId", $"{_requestId}_TrxListener"))
//                {
//                    try
//                    {
//                        var transaction = CreateDomainTrx(textMessage);

//                        _logger.LogInformation($@"ReceivedData: {transaction.ToSafeJson()}.");

//                        var data = textMessage.Text;

//                        switch ((TransactionKind)transaction.DataKind)
//                        {
//                            case TransactionKind.ArdPayment:
//                                {
//                                    AddOrUpdateArdTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.IssueDocument:
//                                {
//                                    AddOrUpdateIssueTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.Reverse:
//                                {
//                                    AddReverseJobInfo(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ComprehensiveBillPayment:
//                                {
//                                    AddOrUpdateBillChargeTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ComprehensiveBillPaymentReverse:
//                                {
//                                    AddBillChargeReveseTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ComprehensiveChargePayment:
//                                {
//                                    AddOrUpdateChargingTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ComprehensiveChargePaymentReverse:
//                                {
//                                    AddChargingReverseTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.Assurance:
//                                {
//                                    AddAssuranceTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.AssuranceReverse:
//                                {
//                                    AddAssuranceReverseTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.Paya:
//                                {
//                                    AddPayaTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.Satna:
//                            case TransactionKind.DetermineSatnaState:

//                                {
//                                    AddSatnaTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.Notification:
//                                {
//                                    AddNotificationTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ChequeWithraw:
//                                {
//                                    AddChequeWithrawTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ChequeWithrawReverse:
//                                {
//                                    AddChequeWithrawReveseTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.AssuranceEdit:
//                                {
//                                    AddAssuranceEditTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.AssuranceEditReverse:
//                                {
//                                    AddAssuranceEditReverseTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.IrancellTopup:
//                                {
//                                    AddTopUpTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.InstallmentPayment:
//                                {
//                                    AddInstallmentPaymentTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.IssueDocumentReverse:
//                                {
//                                    AddIssueDocReverseTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.UpdateTransaction:
//                                {
//                                    UpdateTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ProxyReverse:
//                                {
//                                    AddProxyReverseTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.CardInformation:
//                            case TransactionKind.TransferCardToIban:
//                            case TransactionKind.GetIbanInformation:
//                            case TransactionKind.PayOrder:
//                                {
//                                    AddTransferCartTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.PayOrderReverse:
//                                {
//                                    AddTransferCartReverseTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.IssueSecondCard:
//                                {
//                                    AddIssueSecondCard(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.LoanSettlement:
//                                {
//                                    AddInstallmentPaymentTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.BlockDeposit:
//                                {
//                                    AddDepositStateChangeTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.UnblockDeposit:
//                                {
//                                    AddDepositStateChangeTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ReceiveInstallmentPod:
//                                {
//                                    AddReceiveInstallmentPodTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.DirectCharge:
//                                {
//                                    AddDirectChargeTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.CyberCard:
//                                {
//                                    AddCyberCardTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.DirectChargeReverse:
//                                {
//                                    AddDirectChargeTransactionReverse(transaction, data).Wait();

//                                    break;
//                                }
//                            case TransactionKind.UpdateAsyncRequest:
//                                {
//                                    UpdateAsyncRequest(transaction, data).Wait();

//                                    break;
//                                }
//                            case TransactionKind.CharityPayment:
//                                {
//                                    AddCharityPaymentTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.CharityPaymentReverse:
//                                {
//                                    AddReverseCharityPaymentTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ShopTopUPCharge:
//                                {
//                                    AddShopTopUpChargeTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ShopTopUPChargeReverse:
//                                {
//                                    AddShopTopUpChargeReverseTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.IntegrationInstallmentPayment:
//                                {
//                                    AddIntegrationInstallmentPaymentTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.IntegrationInstallmentPaymentReverse:
//                                {
//                                    AddIntegrationInstallmentPaymentReverseTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.PinChargePurchase:
//                                {
//                                    AddPinChargePurchaseTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.SatnaB2C:
//                                {
//                                    AddTransferSatnaRequestB2CTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.PolPaymentOrder:
//                                {
//                                    AddPolPaymentOrderTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.SatnaB2B:
//                                {
//                                    AddTransferSatnaRequestB2BTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.Commission:
//                                {
//                                    AddCommissionTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ChargeTopupPayment:
//                                {
//                                    AddChargeTopupPaymentTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.ThirdPartyPayment:
//                                {
//                                    AddThirdPartyPaymentTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            case TransactionKind.BillPayment:
//                                {
//                                    AddBillPaymentTransaction(transaction, data).Wait();
//                                    break;
//                                }
//                            default:
//                                {
//                                    throw new Exception($@"TransactionType not found.");
//                                }
//                        }

//                        message.Acknowledge();
//                    }
//                    catch (Exception ex)
//                    {
//                        _logger.LogError(ex, $@"Cid:{message.NMSCorrelationID} - Msg:{ex.Message}");

//                        var retryCount = textMessage?.Properties["RetryCount"] != null
//                            ? Convert.ToInt32(textMessage.Properties["RetryCount"])
//                            : 0;
//                        if (retryCount < _options.Job.TransactionInfo.ExceptionMaxTryCount)
//                        {
//                            _logger.LogInformation($@"RC:{retryCount} send BtmExQ");
//                            if (_activeMqHandler.RetrySendingToQueue(textMessage, ActiveMqQueueName.BtmException, _requestId, _options.Job.TransactionInfo.ExceptionTryDelay).Result)
//                                message.Acknowledge();
//                            else
//                                _logger.LogWarning($@"RC:{retryCount} - Cid:{message.NMSCorrelationID} NoAck Failed Send BtmExQ msg:{message.ToSafeJson()}");
//                        }
//                        else
//                        {
//                            _logger.LogInformation($@"RC:{retryCount} - send BtmExPoolQ");
//                            if (_activeMqHandler.SendingToQueue(textMessage, ActiveMqQueueName.BtmExceptionPool, _requestId).Result)
//                                message.Acknowledge();
//                            else
//                                _logger.LogWarning($@"RC:{retryCount} - Cid:{message.NMSCorrelationID} NoAck Failed Send BtmExPoolQ msg:{message.ToSafeJson()}");
//                        }
//                    }
//                }
//            }
//        }

//        #region PrivateMethods

//        private DomainTransaction CreateDomainTrx(ITextMessage textMessage)
//        {
//            var stateTrx = textMessage.Properties["State"]?.ToSafeString()?.ToSafeInt(null);

//            return new DomainTransaction
//            {
//                ClientId = textMessage.Properties["ClientId"].ToSafeString().ToSafeInt(),
//                DataKind = textMessage.NMSType.ToSafeInt(),
//                DataKindName = textMessage.Properties["NMSGroupID"].ToSafeString(),
//                TransactionId = textMessage.Properties["TransactionId"].ToSafeString(),
//                Index = textMessage.Properties["Index"].ToSafeString().ToSafeInt(),
//                RequestId = _requestId,
//                RequestZone = textMessage.Properties["Zone"].ToSafeString().ToSafeInt(),
//                RsCode = textMessage.Properties["RsCode"].ToSafeString().ToSafeInt(),
//                CreateDateTime = DateTime.Parse(textMessage.Properties["CreateDateTime"].ToSafeString()),
//                SkipFailedReverse = textMessage.Properties["SkipFailedReverse"].ToSafeBool(),
//                Irreversible = textMessage.Properties["Irreversible"].ToSafeBool(),
//                PaymentTimeout = textMessage.Properties["PaymentTimeout"].ToSafeString().ToSafeInt(),
//                ExtraData = textMessage.Properties["ExtraData"].ToSafeString(),
//                IsAllSubTrxSuccess = Convert.ToBoolean(textMessage.Properties["IsAllSubTrxSuccess"]),
//                State = stateTrx != null && stateTrx != -1 ? (TransactionState?)stateTrx : null
//            };
//        }

//        private async Task<bool> AddAssuranceEditTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"AddAssuranceEditTrx Trx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.AssuranceEditTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.AssuranceEditTransactions.AddAsync(new AssuranceEditTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        TransactionCode = transactionObject.TransactionCode,
//                        InsertDate = DateTime.Now,
//                        Serial = transactionObject.Serial,
//                        BankAccount = transactionObject.BankAccount,
//                        BankComment = transactionObject.BankComment,
//                        BankShare = transactionObject.BankShare,
//                        CustomerAccount = transactionObject.CustomerAccount,
//                        CustomerComment = transactionObject.CustomerComment,
//                        DifferenceInsuranceAmount = transactionObject.DifferenceInsuranceAmount,
//                        InsuranceCompany = transactionObject.InsuranceCompany,
//                        InsuranceDate = transactionObject.InsuranceDate,
//                        InsuranceDeadLine = transactionObject.InsuranceDeadLine,
//                        InsuranceNumber = transactionObject.InsuranceNumber,
//                        InsurerAccount = transactionObject.InsurerAccount,
//                        InsurerComment = transactionObject.InsurerComment,
//                        InsurerShare = transactionObject.InsurerShare,
//                        ErrorCode = transactionObject.ErrorCode,
//                        IsSuccess = transactionObject.IsSuccess,
//                        RsCode = domainTransaction.RsCode,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate
//                    });

//                    _logger.LogInformation($@"AssuranceEdit DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"AssuranceEdit Tbl Updated.");
//                    else
//                        _logger.LogError($@"AssuranceEdit Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}");
//            return result;
//        }

//        private async Task<bool> AddChequeWithrawTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddChequeWithrawTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.ChequeWithrawTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.ChequeWithrawTransactions.AddAsync(new ChequeWithrawTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        TransactionCode = transactionObject.TransactionCode,
//                        InsertDate = DateTime.Now,
//                        CarrierAddress = transactionObject.CarrierAddress,
//                        CarrierLastName = transactionObject.CarrierLastName,
//                        CarrierMobileNumber = transactionObject.CarrierMobileNumber,
//                        CarrierName = transactionObject.CarrierName,
//                        CarrierNationalCode = transactionObject.CarrierNationalCode,
//                        CarrierNationalityIsoCode = transactionObject.CarrierNationalityIsoCode,
//                        CarrierPostalCode = transactionObject.CarrierPostalCode,
//                        CommittedDepositNumber = transactionObject.CommittedDepositNumber,
//                        CreditorDepositNumber = transactionObject.CreditorDepositNumber,
//                        CreditorMobileNumber = transactionObject.CreditorMobileNumber,
//                        CreditorNationalCode = transactionObject.CreditorNationalCode,
//                        CreditorPostalCode = transactionObject.CreditorPostalCode,
//                        CurrencySwiftCode = transactionObject.CurrencySwiftCode,
//                        DocumentComment = transactionObject.DocumentComment,
//                        SayadNumber = transactionObject.SayadNumber,
//                        Seri = transactionObject.Seri,
//                        Serial = transactionObject.Serial,
//                        TypeOfCreditorCustomer = transactionObject.TypeOfCreditorCustomer,
//                        ErrorCode = transactionObject.ErrorCode,
//                        IsSuccess = transactionObject.IsSuccess,
//                        RsCode = domainTransaction.RsCode,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        Amount = transactionObject.Amount,
//                        Date = transactionObject.Date,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.ErrorMessage,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate
//                    });

//                    _logger.LogInformation($@"ChequeWithraw DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"ChequeWithraw Tbl Updated.");
//                    else
//                        _logger.LogError($@"ChequeWithraw Tbl failed Update. TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddSatnaTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            var datTimeNow = DateTime.Now;
//            try
//            {
//                _logger.LogInformation($@"Try to AddSatnaTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.SatnaTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = datTimeNow,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.SatnaTransactions.AddAsync(new SatnaTransaction
//                    {
//                        UserReferenceNumber = transactionObject.UserReferenceNumber,
//                        TransactionId = domainTransaction.TransactionId,
//                        TransactionCode = transactionObject.TransactionCode,
//                        InsertDate = datTimeNow,
//                        RsCode = domainTransaction.RsCode,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        Amount = transactionObject.Amount,
//                        AccountType = transactionObject.AccountType,
//                        CustomerNumber = transactionObject.CustomerNumber,
//                        Date = transactionObject.Date,
//                        DepositIBAN = transactionObject.DepositIBAN,
//                        DestAccount = transactionObject.DestAccount,
//                        DestinationIBAN = transactionObject.DestinationIBAN,
//                        FullName = transactionObject.FullName,
//                        NationalCode = transactionObject.NationalCode,
//                        SourceDepositNumber = transactionObject.SourceDepositNumber,
//                        SpecialNumber = transactionObject.SpecialNumber,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        IsAutoVerify = transactionObject.IsAutoVerify,
//                        RequestId = domainTransaction.RequestId,
//                        ActivationDateTime = transactionObject.ActivationDateTime,
//                        BaseDateTime = transaction.InsertDate,
//                        IsDirectVerify = transactionObject.IsDirectVerify,
//                        Branch = transactionObject.Branch,
//                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey)
//                    });

//                    _logger.LogInformation($@"Satna DbModel created TrxId: {domainTransaction.TransactionId}");

//                    if (domainTransaction.IsAllSubTrxSuccess && transactionObject.IsDirectVerify)
//                        transaction.State = TransactionState.Verified;

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"Satna Tbl Updated.");
//                    else
//                        _logger.LogError($@"Satna Tbl failed Update TrxId: {domainTransaction.TransactionId}");

//                    if (result && transactionObject.IsSuccess && transactionObject.IsAutoVerify && !transactionObject.IsDirectVerify && domainTransaction.IsAllSubTrxSuccess)
//                    {
//                        _logger.LogInformation($@"Notify DbModel created.");

//                        var notifObject = new Notification
//                        {
//                            Id = domainTransaction.TransactionId,
//                            NotifKind = NotificationKind.satna,
//                            Body = transactionObjectString,
//                            RetryCount = 0,
//                            InsertDate = datTimeNow,
//                            RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                            CreateDateTime = domainTransaction.CreateDateTime,
//                            ActivationDateTime = transactionObject.ActivationDateTime ?? datTimeNow.AddMilliseconds(_options.Btm.NotifCareTime),
//                            RequestId = domainTransaction.RequestId,
//                            BaseDateTime = transaction.InsertDate
//                        };
//                        result = await AddNotification(_context, notifObject);
//                    }
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddPayaTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            var datTimeNow = DateTime.Now;
//            try
//            {
//                _logger.LogInformation($@"Try to AddPayaTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.PayaTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = datTimeNow,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.PayaTransactions.AddAsync(new PayaTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        TransactionCode = transactionObject.TransactionCode,
//                        InsertDate = datTimeNow,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        Amount = transactionObject.Amount,
//                        AccountType = transactionObject.AccountType,
//                        CustomerNumber = transactionObject.CustomerNumber,
//                        DepositIBAN = transactionObject.DepositIBAN,
//                        DestAccount = transactionObject.DestAccount,
//                        DestinationIBAN = transactionObject.DestinationIBAN,
//                        FullName = transactionObject.FullName,
//                        NationalCode = transactionObject.NationalCode,
//                        SourceDepositNumber = transactionObject.SourceDepositNumber,
//                        SpecialNumber = transactionObject.SpecialNumber,
//                        EndToEndId = transactionObject.EndToEndId,
//                        TransferMoneyBillNumber = transactionObject.TransferMoneyBillNumber,
//                        FlowIndex = domainTransaction.Index,
//                        ShaparakTrackingNumber = transactionObject.ShaparakTrackingNumber,
//                        ShaparakReferenceNumber = transactionObject.ShaparakReferenceNumber,
//                        Error = transactionObject.Error,
//                        Description = transactionObject.Description,
//                        Status = transactionObject.Status,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        RsCode = domainTransaction.RsCode,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        IsAutoVerify = transactionObject.IsAutoVerify,
//                        RequestId = domainTransaction.RequestId,
//                        ActivationDateTime = transactionObject.ActivationDateTime,
//                        BaseDateTime = transaction.InsertDate,
//                        IsDirectVerify = transactionObject.IsDirectVerify,
//                        Branch = transactionObject.Branch,
//                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey)
//                    });

//                    _logger.LogInformation($@"Paya DbModel created TrxId: {domainTransaction.TransactionId}");

//                    if (domainTransaction.IsAllSubTrxSuccess && transactionObject.IsDirectVerify)
//                        transaction.State = TransactionState.Verified;

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"Paya Tbl Updated.");
//                    else
//                        _logger.LogError($@"Paya Tbl failed Update TrxId: {domainTransaction.TransactionId}");

//                    if (result && transactionObject.IsSuccess && transactionObject.IsAutoVerify && !transactionObject.IsDirectVerify && domainTransaction.IsAllSubTrxSuccess)
//                    {
//                        _logger.LogInformation($@"Notify DbModel created");

//                        var notifObject = new Notification
//                        {
//                            Id = domainTransaction.TransactionId,
//                            NotifKind = NotificationKind.Paya,
//                            Body = transactionObjectString,
//                            RetryCount = 0,
//                            InsertDate = datTimeNow,
//                            RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                            CreateDateTime = domainTransaction.CreateDateTime,
//                            ActivationDateTime = transactionObject.ActivationDateTime ?? datTimeNow.AddMilliseconds(_options.Btm.NotifCareTime),
//                            RequestId = domainTransaction.RequestId,
//                            BaseDateTime = transaction.InsertDate
//                        };
//                        result = await AddNotification(_context, notifObject);
//                    }
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddTopUpTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddTopUpTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.IrancellTopUpTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.TopUpTransactions.AddAsync(new TopUpTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        RefillTransactionId = transactionObject.RefillTransactionId,
//                        ChargeType = transactionObject.ChargeType,
//                        MobileNumber = transactionObject.MobileNumber,
//                        TransactionDate = transactionObject.TransactionDate,
//                        TerminalType = transactionObject.TerminalType,
//                        TerminalName = transactionObject.TerminalName,
//                        InsertDate = DateTime.Now,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        Amount = transactionObject.Amount,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        RsCode = domainTransaction.RsCode,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        EchargeId = transactionObject.EchargeId,
//                        ReferenceId = transactionObject.ReferenceId,
//                        UserTid = transactionObject.UserTid
//                    });
//                    _logger.LogInformation($@"TopUp DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"TopUp Tbl Updated.");
//                    else
//                        _logger.LogError($@"TopUp Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddInstallmentPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddInstallmentPayment Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.InstallmentPaymentTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.InstallmentPaymentTransactions.AddAsync(new InstallmentPaymentTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        EffectiveDate = transactionObject.EffectiveDate,
//                        FileNumber = transactionObject.FileNumber,
//                        SourceAccount = transactionObject.SourceAccount,
//                        TransactionCode = transactionObject.TransactionCode,
//                        Type = transactionObject.Type,
//                        Amount = transactionObject.Amount,
//                        InsertDate = DateTime.Now,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        RsCode = domainTransaction.RsCode,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate
//                    });
//                    _logger.LogInformation($@"InstallmentPay DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"InstallmentPay Tbl Updated.");
//                    else
//                        _logger.LogError($@"InstallmentPay Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddReceiveInstallmentPodTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddReceInsPod Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.ReceivePodInstallmentTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.ReceivePodInstallmentTransactions.AddAsync(new ReceivePodInstallmentTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        EffectiveDate = transactionObject.EffectiveDate,
//                        FileNumber = transactionObject.FileNumber,
//                        SourceAccount = transactionObject.SourceAccount,
//                        TransactionCode = transactionObject.TransactionCode,
//                        Type = transactionObject.Type,
//                        Amount = transactionObject.Amount,
//                        AssuranceSerials = transactionObject.AssuranceSerials,
//                        UsedCosts = transactionObject.UsedCosts,
//                        InsertDate = DateTime.Now,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        RsCode = domainTransaction.RsCode,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate
//                    });
//                    _logger.LogInformation($@"ReceInsPod DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"ReceInsPod Tbl Updated.");
//                    else
//                        _logger.LogError($@"ReceInsPod Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddDepositStateChangeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddDepositChanges Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.DepositStateChangesTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.DepositStateChangesTransaction.AddAsync(new DepositStateChangesTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        AccountNumber = transactionObject.AccountNumber,
//                        DueDate = transactionObject.DueDate,
//                        LetterNumber = transactionObject.LetterNumber,
//                        Organization = transactionObject.Organization,
//                        TransactionCode = transactionObject.TransactionCode,
//                        PersonType = transactionObject.PersonType,
//                        PersonCode = transactionObject.PersonCode,
//                        BlockAmount = transactionObject.BlockAmount,
//                        BlockedAmount = transactionObject.BlockedAmount,
//                        InsertDate = DateTime.Now,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        RsCode = domainTransaction.RsCode,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        BlockLetterNumber = transactionObject.BlockLetterNumber
//                    });
//                    _logger.LogInformation($@"DepositChanges DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"DepositChanges Tbl Updated.");
//                    else
//                        _logger.LogError($@"DepositChanges Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddAssuranceTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddOrUpdateAssuranceTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainAssuranceTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.AssuranceTransactions.AddAsync(new AssuranceTransaction
//                    {
//                        InsuranceAmount = transactionObject.InsuranceAmount,
//                        InsuranceDate = transactionObject.InsuranceDate,
//                        InsuranceDeadLine = transactionObject.InsuranceDeadLine,
//                        InsuranceNumber = transactionObject.InsuranceNumber,
//                        RequestedInsurance = transactionObject.RequestedInsurance,
//                        InsuranceCompany = transactionObject.InsuranceCompany,
//                        Serial = transactionObject.Serial,
//                        TransactionCode = transactionObject.TransactionCode,
//                        CustomerAccount = transactionObject.CustomerAccount,
//                        CustomerComment = transactionObject.CustomerComment,
//                        InsurerShare = transactionObject.InsurerShare,
//                        InsurerComment = transactionObject.InsurerComment,
//                        BankShare = transactionObject.BankShare,
//                        BankComment = transactionObject.BankComment,
//                        InsurerAccount = transactionObject.InsurerAccount,
//                        BankAccount = transactionObject.BankAccount,
//                        InsertDate = DateTime.Now,
//                        RsCode = domainTransaction.RsCode,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        FlowIndex = domainTransaction.Index,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate
//                    });

//                    _logger.LogInformation($@"Assurance DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"Assurance Tbl Updated.");
//                    else
//                        _logger.LogError($@"Assurance Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddOrUpdateArdTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($"Try to AddOrUpdateArdTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainArdTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            PaymentTimeout = domainTransaction.CreateDateTime.AddSeconds(domainTransaction.PaymentTimeout == 0 ? _options.Job.Ard.TransactionTimeout.TotalSeconds : domainTransaction.PaymentTimeout),
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                        transaction.PaymentTimeout = domainTransaction.CreateDateTime.AddSeconds(domainTransaction.PaymentTimeout == 0 ? _options.Job.Ard.TransactionTimeout.TotalSeconds : domainTransaction.PaymentTimeout);
//                    }

//                    await _context.ArdTransactions.AddAsync(new ArdTransaction
//                    {
//                        TotalAmount = transactionObject.Amount,
//                        RsCode = domainTransaction.RsCode,
//                        TransactionCode = transactionObject.TransactionCode,
//                        DestinationTransferInfoList = transactionObject.DestAccList,
//                        DocNumber = transactionObject.DocNumber,
//                        EscrowAccountNumber = transactionObject.EscrowAccNo,
//                        PaymentId = transactionObject.PaymentId,
//                        SecondDocNumber = transactionObject.SecondDocNumber,
//                        SecondPaymentId = transactionObject.SecondPaymentId,
//                        SourceAccountNumber = transactionObject.SrcAccNo,
//                        ErrorCode = transactionObject.ErrorCode,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Message = transactionObject.Message,
//                        BillSerialNumber = transactionObject.BillSerialNumber,
//                        SecondaryBillSerialNumber = transactionObject.SecondaryBillSerialNumber,
//                        Transaction = transaction,
//                        State = transactionObject.TransferState,
//                        InsertDate = DateTime.Now,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        TokenId = transactionObject.TokenId,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        ArdTransactionItems = transactionObject.DocumentItemList.Select(a => new ArdTransactionItem
//                        {
//                            PaymentId = a.PaymentId,
//                            Amount = a.Amount,
//                            DestinationAccountNumber = a.DestinationAccountNumber,
//                            DestinationComment = a.DestinationComment,
//                            EscrowComment = a.EscrowComment,
//                            EscrowAccountNumber = a.EscrowAccountNumber,
//                            BaseDateTime = transaction.InsertDate
//                        }).ToList(),
//                        Version = transactionObject.Version

//                    });

//                    _logger.LogInformation($"Ard DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($"Ard Tbl Updated.");
//                    else
//                        _logger.LogError($"Ard Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddOrUpdateBillChargeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddOrUpdateBillChargeTrx. domainTrx: {domainTransaction.ToJson()}, traxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainBillChargeTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.BillChargeTransactions.AddAsync(new BillChargeTransaction
//                    {
//                        InsertDate = DateTime.Now,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        ProductId = transactionObject.ProductId,
//                        Guid = transactionObject.Guid,
//                        BranchIndex = transactionObject.BranchIndex,
//                        RegionIndex = transactionObject.RegionIndex,
//                        RequestDate = transactionObject.RequestDate,
//                        RequestTime = transactionObject.RequestTime,
//                        RsCode = domainTransaction.RsCode,
//                        Amount = transactionObject.Amount,
//                        BillId = transactionObject.BillId,
//                        PaymentId = transactionObject.PaymentId,
//                        Period = transactionObject.Period,
//                        OrganizationType = transactionObject.OrganizationType,
//                        FileNumber = transactionObject.FileNumber,
//                        CompanyCode = transactionObject.CompanyCode,
//                        PAN = transactionObject.PAN,
//                        ReferenceNo = transactionObject.ReferenceNo,
//                        TraceNo = transactionObject.TraceNo,
//                        TerminalType = transactionObject.TerminalType,
//                        ReceivedDt = transactionObject.ReceivedDt,
//                        IsSuccess = transactionObject.IsSuccess,
//                        jwtToken = transactionObject.jwtToken,
//                        Transaction = transaction,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        TerminalId = transactionObject.TerminalId
//                    });

//                    _logger.LogInformation($@"BillCharge DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"BillCharge Tbl Updated.");
//                    else
//                        _logger.LogError($@"BillCharge Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddOrUpdateChargingTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddOrUpdateChargingTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainChargingTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.ChargingTransactions.AddAsync(new ChargingTransaction
//                    {
//                        InsertDate = DateTime.Now,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        ProductId = transactionObject.ProductId,
//                        Guid = transactionObject.Guid,
//                        ProductItems = transactionObject.ProductItems,
//                        BranchIndex = transactionObject.BranchIndex,
//                        RegionIndex = transactionObject.RegionIndex,
//                        RequestDate = transactionObject.RequestDate,
//                        RequestTime = transactionObject.RequestTime,
//                        RsCode = domainTransaction.RsCode,
//                        ChargeAmt = transactionObject.ChargeAmt,
//                        ChargeCount = transactionObject.ChargeCount,
//                        CompanyCode = transactionObject.CompanyCode,
//                        PAN = transactionObject.PAN,
//                        SerialNum = transactionObject.SerialNum,
//                        Pin = transactionObject.Pin,
//                        ReferenceNo = transactionObject.ReferenceNo,
//                        TraceNo = transactionObject.TraceNo,
//                        TerminalType = transactionObject.TerminalType,
//                        ReceivedDt = transactionObject.ReceivedDt,
//                        IsSuccess = transactionObject.IsSuccess,
//                        jwtToken = transactionObject.jwtToken,
//                        Transaction = transaction,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        TerminalId = transactionObject.TerminalId
//                    });

//                    _logger.LogInformation($@"Charging DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"Charging Tbl Updated.");
//                    else
//                        _logger.LogError($@"Charging Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddOrUpdateIssueTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddOrUpdateIssueTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainIssueTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    var dateTimeNow = DateTime.Now;
//                    if (transactionObject.IssueTransactionDetails != null && transactionObject.IssueTransactionDetails.Any())
//                        foreach (var detail in transactionObject.IssueTransactionDetails)
//                        {
//                            detail.BaseDateTime = transaction.InsertDate;
//                            detail.InsertDate = dateTimeNow;
//                        }


//                    await _context.IssueTransaction.AddAsync(new IssueTransaction
//                    {
//                        TotalAmount = transactionObject.Amount,
//                        RsCode = domainTransaction.RsCode,
//                        TransactionCode = transactionObject.TransactionCode,
//                        DestinationTransferInfoList = transactionObject.DestAccList,
//                        DocNumber = transactionObject.DocNumber,
//                        PaymentId = transactionObject.PaymentId,
//                        SecondDocNumber = transactionObject.SecondDocNumber,
//                        SecondPaymentId = transactionObject.SecondPaymentId,
//                        SourceAccountNumber = transactionObject.SrcAccNo,
//                        IsSuccess = transactionObject.IsSuccess,
//                        BillSerialNumber = transactionObject.BillSerialNumber,
//                        SecondaryBillSerialNumber = transactionObject.SecondaryBillSerialNumber,
//                        Transaction = transaction,
//                        InsertDate = dateTimeNow,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        IssueTransactionDetails = transactionObject.IssueTransactionDetails,
//                        Branch = transactionObject.Branch,
//                        MetaData = transactionObject.MetaData.EncryptText(_options.Esb.SymmetricKey)
//                    });

//                    _logger.LogInformation($@"Issue DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"Issue Tbl Updated.");
//                    else
//                        _logger.LogError($@"Issue Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> UpdateAsyncRequest(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to UpdateAsyncRequest. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<AsyncRequestUpdateTrxModel>();
//                using (_context = new TransactionsContext())
//                {
//                    var asyncReq = await _context.AsyncRequests.FirstOrDefaultAsync(t => t.TrackerId == domainTransaction.TransactionId);
//                    if (asyncReq != null)
//                    {
//                        asyncReq.State = transactionObject.State;
//                        asyncReq.CompleteDate = transactionObject.CompleteDate;
//                        asyncReq.ResponseBody = transactionObject.ResponseBody;

//                        result = await _context.SaveChangesAsync() > 0;
//                        var dateTimeNow = DateTime.Now;
//                        if (result && !string.IsNullOrWhiteSpace(asyncReq.CallbackUrl))
//                        {
//                            await _context.Notifications.AddAsync(new Notification()
//                            {
//                                Id = domainTransaction.TransactionId,
//                                ActivationDateTime = dateTimeNow,
//                                Body = asyncReq.CallbackUrl,
//                                BaseDateTime = asyncReq.RegistrationDate,
//                                NotifKind = NotificationKind.AsyncRequest,
//                                RequestZone = (ActiveMqQueueName)(int)asyncReq.RequestZone,
//                                RequestId = asyncReq.RequestId,
//                                InsertDate = dateTimeNow,
//                                CreateDateTime = dateTimeNow
//                            });

//                            result = await _context.SaveChangesAsync() > 0;

//                            _logger.LogInformation($@"AsyncTrx Added Notif");
//                        }

//                        if (result)
//                            _logger.LogInformation($@"AsyncTrx Tbl Updated.");
//                        else
//                            _logger.LogError($@"AsyncTrx Tbl failed Update.");
//                    }
//                    else
//                        throw new NullReferenceException($@"AsyncReq  NotFound TrackerId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, $@"{ exception.Message}");
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, $@"{exception.Message}");
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddReverseJobInfo(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result = false;
//            try
//            {
//                _logger.LogInformation($@"Try to AddReverseJobInfo. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");

//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<ReverseTransactionModel>();

//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(a => a.TransactionId == domainTransaction.TransactionId);

//                    if (transaction == null)
//                        throw new Exception($@"Trx Not Found: {domainTransaction.TransactionId}");

//                    switch (transaction.State)
//                    {
//                        case TransactionState.Reversed:
//                            _logger.LogInformation($@"Trx already been Reversed.");
//                            return true;
//                        case TransactionState.Reversing:
//                            _logger.LogInformation($@"Trx already Reversing.");
//                            return true;
//                    }

//                    if (!await _context.ReverseJobInfos.AsNoTracking().AnyAsync(a => a.TransactionId == domainTransaction.TransactionId))
//                    {
//                        var reverseJobInfo = new ReverseJobInfo
//                        {
//                            RetryCount = 0,
//                            TransactionId = domainTransaction.TransactionId,
//                            CreateDateTime = domainTransaction.CreateDateTime,
//                            EsbRequestZone = transactionObject.EsbRequestZone,
//                            RequestUrl = transactionObject.RequestUrl,
//                            ModuleId = transactionObject.ModuleId,
//                            ModuleApiId = transactionObject.ModuleApiId,
//                            RequestId = domainTransaction.RequestId
//                        };
//                        await _context.ReverseJobInfos.AddAsync(reverseJobInfo);

//                        transaction.State = transaction.State != TransactionState.Verified ? TransactionState.Reversing : TransactionState.Verified;

//                        _logger.LogInformation($@"ReverseJob DbModel created TrxId: {domainTransaction.TransactionId}");

//                        result = await _context.SaveChangesAsync() > 0;

//                        if (result)
//                            _logger.LogInformation($@"ReverseJob Tbl Updated.");
//                        else
//                            _logger.LogError($@"ReverseJob Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                    }
//                    else
//                        _logger.LogInformation($@"ReverseJob Trx is Repetitious TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");

//            return result;
//        }

//        private async Task<bool> AddTransferCartTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddTransferCartTrx. domainTrx: {domainTransaction.ToJson()}, traxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.TransferCardTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    //if (!await _context.TransferCardTransactions.AsNoTracking().AnyAsync(a => a.TransactionId == domainTransaction.TransactionId))
//                    //{
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    if (domainTransaction.State != null)
//                        transaction.State = domainTransaction.State;

//                    await _context.TransferCardTransactions.AddAsync(new TransferCardTransaction
//                    {
//                        InsertDate = DateTime.Now,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        RsCode = domainTransaction.RsCode,
//                        Amount = transactionObject.Amount,
//                        TerminalType = transactionObject.TerminalType,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RegistrationDate = transactionObject.RegistrationDate,
//                        TransactionDate = transactionObject.TransactionDate,
//                        TransactionId = domainTransaction.TransactionId,
//                        MerchantId = transactionObject.MerchantId,
//                        ApprovalCode = transactionObject.ApprovalCode,
//                        AdditionalResponseData = transactionObject.AdditionalResponseData,
//                        AutoVerify = transactionObject.AutoVerify,
//                        CardHolderName = transactionObject.CardHolderName,
//                        EncryptDestinationPAN = transactionObject.EncryptDestinationPAN,
//                        EncryptSourcePAN = transactionObject.EncryptSourcePAN,
//                        HashDestinationPAN = transactionObject.HashDestinationPAN,
//                        HashSourcePAN = transactionObject.HashSourcePAN,
//                        MaskDestinationPAN = transactionObject.MaskDestinationPAN,
//                        MaskSourcePAN = transactionObject.MaskSourcePAN,
//                        IsShaparak = transactionObject.IsShaparak,
//                        ReferenceNumber = transactionObject.ReferenceNumber,
//                        SecurityControl = transactionObject.SecurityControl,
//                        SeqNumber = transactionObject.SeqNumber,
//                        ShaparakTID = transactionObject.ShaparakTID,
//                        ClientIp = transactionObject.ClientIp,
//                        SpecialNumber = transactionObject.SpecialNumber,
//                        TermId = transactionObject.TermId,
//                        SecurityFactor = transactionObject.SecurityFactor,
//                        Error = transactionObject.Error,
//                        SourceBin = transactionObject.MaskSourcePAN?.Replace("-", "").Substring(0, 6),
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        CardId = transactionObject.CardId
//                    });

//                    _logger.LogInformation($@"TransferCard DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"TransferCard Tbl Updated.");
//                    else
//                        _logger.LogError($@"TransferCard Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                    //}
//                    //else
//                    //    _logger.LogInformation($@"Trx is Repetitious");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddNotificationTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result = false;
//            try
//            {
//                _logger.LogInformation($@"Try to AddNotifyTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<NotifTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    if (!await _context.Notifications.AsNoTracking().AnyAsync(a => a.Id == domainTransaction.TransactionId))
//                    {
//                        var transaction = await _context.Transactions.AsNoTracking().FirstOrDefaultAsync(f => f.TransactionId == domainTransaction.TransactionId);

//                        if (transaction == null)
//                            throw new Exception("Trx not Found");

//                        await _context.Notifications.AddAsync(new Notification
//                        {
//                            Id = domainTransaction.TransactionId,
//                            NotifKind = transactionObject.NotifKind,
//                            Body = transactionObjectString,
//                            RetryCount = 0,
//                            InsertDate = DateTime.Now,
//                            RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                            CreateDateTime = domainTransaction.CreateDateTime,
//                            RequestId = domainTransaction.RequestId,
//                            BaseDateTime = transaction.InsertDate
//                        });

//                        _logger.LogInformation($@"Notify DbModel created TrxId: {domainTransaction.TransactionId}");

//                        result = await _context.SaveChangesAsync() > 0;

//                        if (result)
//                            _logger.LogInformation($@"Notify Tbl Updated.");
//                        else
//                            _logger.LogError($@"Notify Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                    }
//                    else
//                        _logger.LogInformation($@"Notify Trx is Repetitious TrxId: {domainTransaction.TransactionId}");

//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddNotification(TransactionsContext context, Notification notifObject)
//        {
//            var result = false;
//            try
//            {
//                _logger.LogInformation($@"Try to AddNotify. TrxId: {notifObject.Id}, NotifyObject: {notifObject.ToJson()}");

//                var notifObj = await context.Notifications.FirstOrDefaultAsync(t => t.Id == notifObject.Id);
//                if (notifObj == null)
//                {
//                    await context.Notifications.AddAsync(notifObject);

//                    _logger.LogInformation($@"Notify DbModel created.");

//                    result = await context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"Notify Tbl Updated");
//                    else
//                        _logger.LogError($@"Notify Tbl failed Update");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddChequeWithrawReveseTransaction(DomainTransaction transaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddChequeWithrawReveseTrx. domainTrx: {transaction.ToJson()}, trxObj: {transactionObjectString}");

//                using (_context = new TransactionsContext())
//                {
//                    var withrawTran = await _context.ChequeWithrawTransactions.AsNoTracking()
//                        .Where(a => a.TransactionCode == transaction.ExtraData && a.TransactionType == TransactionKind.ChequeWithraw)
//                        .OrderByDescending(o => o.Id)
//                        .FirstOrDefaultAsync();
//                    if (withrawTran != null)
//                    {
//                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == withrawTran.TransactionId);
//                        if (tranObj != null)
//                        {
//                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.ChequeWithrawTransaction>();

//                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.ChequeWithdraw, transactionObject.ErrorCode, withrawTran.InsertDate, transaction.CreateDateTime);

//                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
//                                tranObj.State = TransactionState.Reversed;

//                            withrawTran.Id = 0;
//                            withrawTran.IsSuccess = serviceCallValidate.IsSuccess;
//                            withrawTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
//                            withrawTran.TransactionType = TransactionKind.ChequeWithrawReverse;
//                            withrawTran.InsertDate = DateTime.Now;
//                            withrawTran.CreateDateTime = transaction.CreateDateTime;
//                            withrawTran.TransactionCode = transactionObject.TransactionCode;
//                            withrawTran.RequestId = null;
//                            withrawTran.Message = transactionObject.ErrorMessage;
//                            withrawTran.RsCode = transaction.RsCode;
//                            withrawTran.IsSuccess = transactionObject.IsSuccess;
//                            withrawTran.ErrorCode = transactionObject.ErrorCode;
//                            withrawTran.BaseDateTime = tranObj.InsertDate;
//                            await _context.ChequeWithrawTransactions.AddAsync(withrawTran);

//                            result = await _context.SaveChangesAsync() > 0;

//                            if (result)
//                                _logger.LogInformation($@"ChequeWithraw Tbl Updated.");
//                            else
//                                throw new DbUpdateException($"ChequeWithraw Tbl failed Update {transaction.TransactionId}");
//                        }
//                        else
//                            throw new NullReferenceException($@"ChequeWithraw Trx Not Found: {withrawTran.TransactionId}");
//                    }
//                    else
//                        throw new NullReferenceException($@"ChequeWithraw TransactionCode Not Found: {transaction.ExtraData}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, exception.Message);
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddBillChargeReveseTransaction(DomainTransaction transaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddBillChargeRevTrx. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
//                using (_context = new TransactionsContext())
//                {
//                    var billChargeTran = await _context.BillChargeTransactions.AsNoTracking()
//                        .Where(a => a.Guid == transaction.ExtraData && a.TransactionType == TransactionKind.ComprehensiveBillPayment)
//                        .OrderByDescending(o => o.Id)
//                        .FirstOrDefaultAsync();
//                    if (billChargeTran != null)
//                    {
//                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == billChargeTran.TransactionId);
//                        if (tranObj != null)
//                        {
//                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainBillChargeTransaction>();

//                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.Bill, transaction.RsCode.ToString(), billChargeTran.InsertDate, transaction.CreateDateTime);

//                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
//                                tranObj.State = TransactionState.Reversed;

//                            billChargeTran.Id = 0;
//                            billChargeTran.IsSuccess = serviceCallValidate.IsSuccess;
//                            billChargeTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
//                            billChargeTran.TransactionType = TransactionKind.ComprehensiveBillPaymentReverse;
//                            billChargeTran.InsertDate = DateTime.Now;
//                            billChargeTran.CreateDateTime = transaction.CreateDateTime;
//                            billChargeTran.RequestId = null;
//                            billChargeTran.Message = transactionObject.Message;
//                            billChargeTran.ErrorCode = transactionObject.ErrorCode;
//                            billChargeTran.BaseDateTime = tranObj.InsertDate;
//                            await _context.BillChargeTransactions.AddAsync(billChargeTran);

//                            result = await _context.SaveChangesAsync() > 0;

//                            if (result)
//                                _logger.LogInformation($@"BillCharge Tbl Updated.");
//                            else
//                                throw new DbUpdateException($"BillCharge Tbl failed Update {transaction.TransactionId}");
//                        }
//                        else
//                            throw new NullReferenceException($@"BillCharge Trx Not Found: {billChargeTran.TransactionId}");
//                    }
//                    else
//                        throw new NullReferenceException($@"BillCharge Guid Not Found: {transaction.ExtraData}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, exception.Message);
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddChargingReverseTransaction(DomainTransaction transaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddChargeRevTrx. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
//                using (_context = new TransactionsContext())
//                {
//                    var chargingTran = await _context.ChargingTransactions.AsNoTracking()
//                        .Where(a => a.Guid == transaction.ExtraData && a.TransactionType == TransactionKind.ComprehensiveChargePayment)
//                        .OrderByDescending(o => o.Id)
//                        .FirstOrDefaultAsync();
//                    if (chargingTran != null)
//                    {
//                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == chargingTran.TransactionId);
//                        if (tranObj != null)
//                        {
//                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainChargingTransaction>();

//                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.Charge, transaction.RsCode.ToString(), chargingTran.InsertDate, transaction.CreateDateTime);

//                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
//                                tranObj.State = TransactionState.Reversed;

//                            chargingTran.Id = 0;
//                            chargingTran.IsSuccess = serviceCallValidate.IsSuccess;
//                            chargingTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
//                            chargingTran.TransactionType = TransactionKind.ComprehensiveChargePaymentReverse;
//                            chargingTran.InsertDate = DateTime.Now;
//                            chargingTran.CreateDateTime = transaction.CreateDateTime;
//                            chargingTran.RequestId = null;
//                            chargingTran.Message = transactionObject.Message;
//                            chargingTran.ErrorCode = transactionObject.ErrorCode;
//                            chargingTran.BaseDateTime = tranObj.InsertDate;

//                            await _context.ChargingTransactions.AddAsync(chargingTran);

//                            result = await _context.SaveChangesAsync() > 0;

//                            if (result)
//                                _logger.LogInformation($@"Charging Tbl Updated.");
//                            else
//                                throw new DbUpdateException($"Charging Tbl failed Update {transaction.TransactionId}");
//                        }
//                        else
//                            throw new NullReferenceException($@"Charging Trx Not Found: {chargingTran.TransactionId}");
//                    }
//                    else
//                        throw new NullReferenceException($@"Charging Guid Not Found: {transaction.ExtraData}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, exception.Message);
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddAssuranceEditReverseTransaction(DomainTransaction transaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddAssuranceEditRevTrx. domainTrx: {transaction.ToJson()}, trxObj: {transactionObjectString}");

//                using (_context = new TransactionsContext())
//                {
//                    var assurTran = await _context.AssuranceEditTransactions.AsNoTracking()
//                        .Where(a => a.Serial == transaction.ExtraData && a.TransactionType == TransactionKind.AssuranceEdit)
//                        .OrderByDescending(o => o.Id)
//                        .FirstOrDefaultAsync();
//                    if (assurTran != null)
//                    {
//                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == assurTran.TransactionId);
//                        if (tranObj != null)
//                        {
//                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.AssuranceEditTransaction>();

//                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.AssuranceEdit, transactionObject.ErrorCode, assurTran.InsertDate, transaction.CreateDateTime);

//                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
//                                tranObj.State = TransactionState.Reversed;

//                            assurTran.Id = 0;
//                            assurTran.IsSuccess = serviceCallValidate.IsSuccess;
//                            assurTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
//                            assurTran.TransactionType = TransactionKind.AssuranceEditReverse;
//                            assurTran.InsertDate = DateTime.Now;
//                            assurTran.CreateDateTime = transaction.CreateDateTime;
//                            assurTran.TransactionCode = transactionObject.TransactionCode;
//                            assurTran.RequestId = null;
//                            assurTran.Message = transactionObject.Message;
//                            assurTran.ErrorCode = transactionObject.ErrorCode;
//                            assurTran.BaseDateTime = tranObj.InsertDate;

//                            await _context.AssuranceEditTransactions.AddAsync(assurTran);

//                            result = await _context.SaveChangesAsync() > 0;

//                            if (result)
//                                _logger.LogInformation($@"AssuranceEdit Tbl Updated.");
//                            else
//                                throw new DbUpdateException($@"AssuranceEdit Tbl failed Update {transaction.TransactionId}");
//                        }
//                        else
//                            throw new NullReferenceException($@"AssuranceEdit Trx Not Found: {assurTran.TransactionId}");
//                    }
//                    else
//                        throw new NullReferenceException($@"AssuranceEdit Serial Not Found: {transaction.ExtraData}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, exception.Message);
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddAssuranceReverseTransaction(DomainTransaction transaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddAssuranceRevTrx. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}");

//                using (_context = new TransactionsContext())
//                {
//                    var assurTran = await _context.AssuranceTransactions.AsNoTracking()
//                        .Where(a => a.Serial == transaction.ExtraData && a.TransactionType == TransactionKind.Assurance)
//                        .OrderByDescending(o => o.Id)
//                        .FirstOrDefaultAsync();
//                    if (assurTran != null)
//                    {
//                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == assurTran.TransactionId);
//                        if (tranObj != null)
//                        {
//                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.AssuranceTransaction>();

//                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.Assurance, transactionObject.ErrorCode, assurTran.InsertDate, transaction.CreateDateTime);

//                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
//                                tranObj.State = TransactionState.Reversed;

//                            assurTran.Id = 0;
//                            assurTran.IsSuccess = serviceCallValidate.IsSuccess;
//                            assurTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
//                            assurTran.TransactionType = TransactionKind.AssuranceReverse;
//                            assurTran.InsertDate = DateTime.Now;
//                            assurTran.CreateDateTime = transaction.CreateDateTime;
//                            assurTran.TransactionCode = transactionObject.TransactionCode;
//                            assurTran.RequestId = null;
//                            assurTran.Message = transactionObject.Message;
//                            assurTran.ErrorCode = transactionObject.ErrorCode;
//                            assurTran.BaseDateTime = tranObj.InsertDate;

//                            await _context.AssuranceTransactions.AddAsync(assurTran);

//                            result = await _context.SaveChangesAsync() > 0;

//                            if (result)
//                                _logger.LogInformation($@"Assurance Tbl Updated.");
//                            else
//                                throw new DbUpdateException($@"Assurance Tbl failed Update {transaction.TransactionId}");
//                        }
//                        else
//                            throw new NullReferenceException($@"Assurance Trx Not Found: {assurTran.TransactionId}");
//                    }
//                    else
//                        throw new NullReferenceException($@"Assurance Serial Not Found: {transaction.ExtraData}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, exception.Message);
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> UpdateTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to UpdateTrx. domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<TransactionSmallUpdateModel>();
//                using (_context = new TransactionsContext())
//                {
//                    var tranModel = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);

//                    if (tranModel != null)
//                    {
//                        tranModel.UpdatedDateTime = DateTime.Now;
//                        tranModel.RequestBody = transactionObject.RequestBody;
//                        tranModel.ResponseBody = transactionObject.ResponseBody;
//                        tranModel.EsbResponseRsCode = transactionObject.RsCode;
//                        tranModel.EsbResponseTimes = transactionObject.EsbResponseTimes;
//                        tranModel.ProxyResponseTimes = transactionObject.ProxyResponseTimes;
//                        tranModel.EsbRequestZone = transactionObject.EsbRequestZone;
//                        tranModel.RequestUrl = transactionObject.RequestUrl;
//                        tranModel.ModuleId = transactionObject.ModuleId;
//                        tranModel.ModuleApiId = transactionObject.ModuleApiId;
//                        tranModel.RequestDateTime = transactionObject.RequestDateTime;
//                        tranModel.SkipFailedReverse = domainTransaction.SkipFailedReverse;
//                        tranModel.Irreversible = domainTransaction.Irreversible;
//                        tranModel.State = tranModel.State != TransactionState.Verified ? transactionObject.RsCode == 1 ? TransactionState.Success : TransactionState.Failed : tranModel.State;
//                        tranModel.TransactionKindStep = transactionObject.TransactionKindStep?.TrimEnd(',');
//                        tranModel.RequestId = domainTransaction.RequestId;
//                        tranModel.ReversedObject = null;
//                        tranModel.TransactionKindReversed = null;
//                    }
//                    else
//                    {
//                        tranModel = new Transaction
//                        {
//                            RequestBody = transactionObject.RequestBody,
//                            ResponseBody = transactionObject.ResponseBody,
//                            EsbResponseRsCode = transactionObject.RsCode,
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            EsbResponseTimes = transactionObject.EsbResponseTimes,
//                            ProxyResponseTimes = transactionObject.ProxyResponseTimes,
//                            EsbRequestZone = transactionObject.EsbRequestZone,
//                            RequestUrl = transactionObject.RequestUrl,
//                            ModuleId = transactionObject.ModuleId,
//                            ModuleApiId = transactionObject.ModuleApiId,
//                            RequestDateTime = transactionObject.RequestDateTime,
//                            TransactionKindStep = transactionObject.TransactionKindStep?.TrimEnd(','),
//                            RequestId = domainTransaction.RequestId,
//                            State = transactionObject.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                        await _context.Transactions.AddAsync(tranModel);
//                    }

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"Trx Tbl Updated.");
//                    else
//                        _logger.LogError($@"Trx Tbl failed Update.");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddIssueDocReverseTransaction(DomainTransaction transaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddIssueDocRevTrx. domainTrx: {transaction.ToJson()}, trxObj: {transactionObjectString}");

//                using (_context = new TransactionsContext())
//                {
//                    var issueTran = await _context.IssueTransaction.AsNoTracking()
//                        .Where(a => a.TransactionCode == transaction.ExtraData && a.TransactionType == TransactionKind.IssueDocument)
//                        .OrderByDescending(o => o.Id)
//                        .FirstOrDefaultAsync();
//                    if (issueTran != null)
//                    {
//                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == issueTran.TransactionId);
//                        if (tranObj != null)
//                        {
//                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.IssueTransaction>();

//                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.Issue, transactionObject.ErrorCode, issueTran.InsertDate, transaction.CreateDateTime);

//                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
//                                tranObj.State = TransactionState.Reversed;

//                            issueTran.Id = 0;
//                            issueTran.IsSuccess = serviceCallValidate.IsSuccess;
//                            issueTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
//                            issueTran.TransactionType = TransactionKind.IssueDocumentReverse;
//                            issueTran.InsertDate = DateTime.Now;
//                            issueTran.CreateDateTime = transaction.CreateDateTime;
//                            issueTran.TransactionCode = transactionObject.TransactionCode;
//                            issueTran.DocNumber = transactionObject.DocNumber;
//                            issueTran.RequestId = null;
//                            issueTran.Message = transactionObject.Message;
//                            issueTran.ErrorCode = transactionObject.ErrorCode;
//                            issueTran.BaseDateTime = tranObj.InsertDate;

//                            await _context.IssueTransaction.AddAsync(issueTran);

//                            result = await _context.SaveChangesAsync() > 0;

//                            if (result)
//                                _logger.LogInformation($@"Issue Tbl Updated.");
//                            else
//                                throw new DbUpdateException($@"Issue Tbl failed Update {transaction.TransactionId}");
//                        }
//                        else
//                            throw new NullReferenceException($@"Issue Trx Not Found: {issueTran.TransactionId}");
//                    }
//                    else
//                        throw new NullReferenceException($@"Issue TransactionCode Not Found: {transaction.ExtraData}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, exception.Message);
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddTransferCartReverseTransaction(DomainTransaction transaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddTransferCartRevTrx. domainTrx: {transaction.ToJson()}, trxObj: {transactionObjectString}");

//                using (_context = new TransactionsContext())
//                {
//                    var cardTransferTran = await _context.TransferCardTransactions.AsNoTracking()
//                        .Where(a =>
//                            a.TransactionId == transaction.ExtraData &&
//                            a.TransactionType == TransactionKind.PayOrder)
//                        .OrderByDescending(o => o.Id)
//                        .FirstOrDefaultAsync();

//                    if (cardTransferTran != null)
//                    {
//                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == cardTransferTran.TransactionId);
//                        if (tranObj != null)
//                        {
//                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.TransferCardTransaction>();

//                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.TransferCard, transaction.RsCode.ToString(), cardTransferTran.InsertDate, transaction.CreateDateTime);

//                            if (serviceCallValidate.IsSuccess && tranObj.TransactionKindStep?.SplitString(",").Length == 1)
//                                tranObj.State = TransactionState.Reversed;

//                            cardTransferTran.Id = 0;
//                            cardTransferTran.IsSuccess = serviceCallValidate.IsSuccess;
//                            cardTransferTran.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : transaction.RsCode;
//                            cardTransferTran.TransactionType = TransactionKind.PayOrderReverse;
//                            cardTransferTran.InsertDate = DateTime.Now;
//                            cardTransferTran.CreateDateTime = transaction.CreateDateTime;
//                            cardTransferTran.RequestId = null;
//                            cardTransferTran.RegistrationDate = transactionObject.RegistrationDate;
//                            cardTransferTran.Amount = transactionObject.Amount;
//                            cardTransferTran.TransactionDate = transactionObject.TransactionDate;
//                            cardTransferTran.Error = transactionObject.Error;
//                            cardTransferTran.BaseDateTime = tranObj.InsertDate;

//                            await _context.TransferCardTransactions.AddAsync(cardTransferTran);

//                            result = await _context.SaveChangesAsync() > 0;

//                            if (result)
//                                _logger.LogInformation($@"TransferCard Tbl Updated.");
//                            else
//                                throw new DbUpdateException($@"TransferCard Tbl failed Update {transaction.TransactionId}");
//                        }
//                        else
//                            throw new NullReferenceException($@"TransferCard Trx Not Found: {cardTransferTran.TransactionId}");
//                    }
//                    else
//                        throw new NullReferenceException($@"TransferCard Trx Not Found: {transaction.ExtraData}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, exception.Message);
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddProxyReverseTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddProxyReverseTrx. domainTrx: {domainTransaction.ToJson()}.");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.ProxyReverseTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    await _context.ProxyReverseTransactions.AddAsync(new ProxyReverseTransaction
//                    {
//                        InsertDate = DateTime.Now,
//                        RequestZone = transactionObject.ProxyZone,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestUrl = transactionObject.RequestUrl,
//                        TransactionId = domainTransaction.TransactionId,
//                        RequestBody = transactionObject.RequestBody,
//                        ResponseBody = transactionObject.ResponseBody,
//                        RequestId = domainTransaction.RequestId
//                    });

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"ProxyRev Tbl Updated.");
//                    else
//                        _logger.LogError($@"ProxyRev Tbl failed Update.");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddIssueSecondCard(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddIssueSecondCard domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.IssueSecondaryCard>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.IssueSecondaryCardTransactions.AddAsync(new IssueSecondaryCard
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = DateTime.Now,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        CustomerNumber = transactionObject.CustomerNumber,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        RsCode = domainTransaction.RsCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        PersianName = transactionObject.PersianName,
//                        EnglishName = transactionObject.EnglishName,
//                        IssueDate = transactionObject.IssueDate,
//                        ExpireDate = transactionObject.ExpireDate,
//                        NationalId = transactionObject.NationalId,
//                        CardNumber = transactionObject.CardNumber,
//                        BranchCode = transactionObject.BranchCode,
//                        BranchName = transactionObject.BranchName,
//                        CardGroupName = transactionObject.CardGroupName,
//                        DocNumbers = transactionObject.DocNumbers,
//                        DepositNumber = transactionObject.DepositNumber,
//                        Crmno = transactionObject.Crmno,
//                        MaknaCode = transactionObject.MaknaCode,
//                        BaseDateTime = transaction.InsertDate
//                    });

//                    _logger.LogInformation($@"IssueSec DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"IssueSec Tbl Updated.");
//                    else
//                        _logger.LogError($@"IssueSec Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddDirectChargeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddDirectChargeTransaction domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainDirectChargingTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                        transaction.EsbResponseRsCode = transactionObject.RsCode;
//                    }

//                    await _context.DirectChargingTransactions.AddAsync(new DirectChargingTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = DateTime.Now,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        Amount = transactionObject.Amount,
//                        BranchIndex = transactionObject.BranchIndex,
//                        ChargeType = transactionObject.ChargeType,
//                        CompanyCode = transactionObject.CompanyCode,
//                        Desc = transactionObject.Desc,
//                        Guid = transactionObject.Guid,
//                        JwtToken = transactionObject.JwtToken,
//                        MobileNumber = transactionObject.MobileNumber,
//                        NationalCode = transactionObject.NationalCode,
//                        PAN = transactionObject.PAN,
//                        ProductId = transactionObject.ProductId,
//                        ReceivedDt = transactionObject.ReceivedDt,
//                        ReferenceNo = transactionObject.ReferenceNo,
//                        RegionIndex = transactionObject.RegionIndex,
//                        RequestDate = transactionObject.RequestDate,
//                        RequestTime = transactionObject.RequestTime,
//                        RsCode = domainTransaction.RsCode,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Sender = transactionObject.Sender,
//                        TerminalType = transactionObject.TerminalType,
//                        TopUpType = transactionObject.TopUpType,
//                        TraceNo = transactionObject.TraceNo,

//                    });

//                    _logger.LogInformation($@"DirectCharging DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"DirectCharging Tbl Updated.");
//                    else
//                        _logger.LogError($@"DirectCharging Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddDirectChargeTransactionReverse(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddDirectChargeRevTrx. domainTrx: {domainTransaction.ToJson()},trxObj: {transactionObjectString}.");
//                using (_context = new TransactionsContext())
//                {
//                    var purchase = await _context.DirectChargingTransactions.AsNoTracking()
//                        .Where(a => a.Guid == domainTransaction.ExtraData && a.TransactionType == TransactionKind.DirectCharge)
//                        .FirstOrDefaultAsync();

//                    if (purchase != null)
//                    {
//                        var transaction = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == purchase.TransactionId);
//                        if (transaction != null)
//                        {
//                            var reversePurchaseMessage = transactionObjectString.JsonDeserializeWithSafeTime<DomainDirectChargingTransaction>();

//                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.DirectTopupCharge, domainTransaction.RsCode.ToString(), purchase.InsertDate, domainTransaction.CreateDateTime);

//                            if (serviceCallValidate.IsSuccess && transaction.TransactionKindStep?.SplitString(",").Length == 1)
//                                transaction.State = TransactionState.Reversed;

//                            purchase.Id = 0;
//                            purchase.IsSuccess = serviceCallValidate.IsSuccess;
//                            purchase.RsCode = serviceCallValidate.IsSuccess ? serviceCallValidate.RsCode : domainTransaction.RsCode;
//                            purchase.ErrorCode = reversePurchaseMessage.ErrorCode;
//                            purchase.TransactionType = TransactionKind.DirectChargeReverse;
//                            purchase.InsertDate = DateTime.Now;
//                            purchase.CreateDateTime = domainTransaction.CreateDateTime;
//                            purchase.Message = reversePurchaseMessage.Message;
//                            purchase.BaseDateTime = transaction.InsertDate;
//                            purchase.JwtToken = null;
//                            purchase.RequestId = null;

//                            await _context.DirectChargingTransactions.AddAsync(purchase);

//                            result = await _context.SaveChangesAsync() > 0;

//                            if (result)
//                                _logger.LogInformation($@"DirectCharging Tbl Updated.");
//                            else
//                                throw new DbUpdateException($"DirectCharging Tbl failed Update {domainTransaction.TransactionId}");
//                        }
//                        else
//                            throw new NullReferenceException($@"DirectCharging Trx Not Found: {purchase.TransactionId}");
//                    }
//                    else
//                        throw new NullReferenceException($@"DirectCharging Guid Not Found: {domainTransaction.ExtraData}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, exception.Message);
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddCyberCardTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddCyberCardTransaction : {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.CyberCardTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

//                    await _context.CyberCardTransaction.AddAsync(new CyberCardTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = DateTime.Now,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        ReferenceNumber = transactionObject.ReferenceNumber,
//                        ErrorCode = transactionObject.ErrorCode,
//                        RsCode = domainTransaction.RsCode
//                    });

//                    _logger.LogInformation($@"CyberCard DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"CyberCard Tbl Updated.");
//                    else
//                        _logger.LogError($@"CyberCard Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddCharityPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddCharityPaymentTransaction domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<CharityTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

//                    await _context.CharityPaymentTransactions.AddAsync(new CharityPaymentTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = DateTime.Now,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        Amount = transactionObject.Amount,
//                        Guid = transactionObject.Guid,
//                        JwtToken = transactionObject.JwtToken,
//                        PAN = transactionObject.PAN,
//                        ProductId = transactionObject.ProductId,
//                        ReceivedDt = transactionObject.ReceivedDt,
//                        ReferenceNo = transactionObject.ReferenceNo,
//                        RequestDate = transactionObject.RequestDate,
//                        RequestTime = transactionObject.RequestTime,
//                        RsCode = domainTransaction.RsCode,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Sender = transactionObject.Sender,
//                        TerminalType = transactionObject.TerminalType,
//                        TraceNo = transactionObject.TraceNo,
//                        CompanyCode = transactionObject.CompanyCode
//                    });

//                    _logger.LogInformation($@"CharityPayment DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"CharityPayment Tbl Updated.");
//                    else
//                        _logger.LogError($@"CharityPayment Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddReverseCharityPaymentTransaction(DomainTransaction transaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddReverseCharityPaymentTransaction. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
//                using (_context = new TransactionsContext())
//                {
//                    var charityPaymentTran = await _context.CharityPaymentTransactions.AsNoTracking()
//                        .Where(a => a.TransactionId == transaction.TransactionId && a.TransactionType == TransactionKind.CharityPayment)
//                        .OrderByDescending(o => o.Id)
//                        .FirstOrDefaultAsync();

//                    if (charityPaymentTran != null)
//                    {
//                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w => w.TransactionId == charityPaymentTran.TransactionId);
//                        if (tranObj != null)
//                        {
//                            var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<CharityPaymentTransaction>();

//                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.CharityPayment, transaction.RsCode.ToString(), charityPaymentTran.InsertDate, transaction.CreateDateTime);

//                            if (serviceCallValidate.IsSuccess)
//                            {
//                                tranObj.State = TransactionState.Reversed;
//                                tranObj.UpdatedDateTime = DateTime.Now;
//                            }

//                            await _context.CharityPaymentTransactions.AddAsync(new CharityPaymentTransaction
//                            {
//                                TransactionId = transaction.TransactionId,
//                                InsertDate = DateTime.Now,
//                                IsSuccess = transactionObject.IsSuccess,
//                                Transaction = tranObj,
//                                TransactionType = (TransactionKind)transaction.DataKind,
//                                FlowIndex = transaction.Index,
//                                RequestZone = (ActiveMqQueueName)transaction.RequestZone,
//                                Message = transactionObject.Message,
//                                CreateDateTime = transaction.CreateDateTime,
//                                RequestId = transaction.RequestId,
//                                BaseDateTime = tranObj.InsertDate,
//                                Guid = transactionObject.Guid,
//                                JwtToken = transactionObject.JwtToken,
//                                ProductId = transactionObject.ProductId,
//                                ReceivedDt = transactionObject.ReceivedDt,
//                                ReferenceNo = transactionObject.ReferenceNo,
//                                RequestDate = transactionObject.RequestDate,
//                                RequestTime = transactionObject.RequestTime,
//                                RsCode = transaction.RsCode,
//                                ErrorCode = transactionObject.ErrorCode,
//                                Sender = transactionObject.Sender,
//                                TraceNo = transactionObject.TraceNo,
//                            });

//                            _logger.LogInformation($@"ReverseCharityPayment DbModel created TrxId:{transaction.TransactionId}");

//                            result = await _context.SaveChangesAsync() > 0;

//                            if (result)
//                                _logger.LogInformation($@"CharityPaymentTransaction Tbl Updated.");
//                            else
//                                throw new DbUpdateException($"CharityPaymentTransaction Tbl failed Update {transaction.TransactionId}");
//                        }
//                        else
//                            throw new NullReferenceException($@"CharityPaymentTransaction Trx Not Found: {charityPaymentTran.TransactionId}");
//                    }
//                    else
//                        throw new NullReferenceException($@"CharityPaymentTransaction SubTrx Not Found: {transaction.TransactionId}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, exception.Message);
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;

//        }

//        private async Task<bool> AddShopTopUpChargeTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddShopTopUpChargeTransaction domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<BcpTopUpTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction =
//                        await _context.Transactions.FirstOrDefaultAsync(t =>
//                            t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                        transaction.Irreversible = !transaction.Irreversible
//                            ? domainTransaction.Irreversible
//                            : transaction.Irreversible;

//                    await _context.BcpTopupTransactions.AddAsync(new BcpTopupTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = DateTime.Now,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        Amount = transactionObject.Amount,
//                        Guid = transactionObject.Guid,
//                        JwtToken = transactionObject.JwtToken,
//                        PAN = transactionObject.PAN,
//                        ProductId = transactionObject.ProductId,
//                        ReceivedDt = transactionObject.ReceivedDt,
//                        ReferenceNo = transactionObject.ReferenceNo,
//                        RequestDate = transactionObject.RequestDate,
//                        RequestTime = transactionObject.RequestTime,
//                        RsCode = domainTransaction.RsCode,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Sender = transactionObject.Sender,
//                        TerminalType = transactionObject.TerminalType,
//                        TraceNo = transactionObject.TraceNo,
//                        TopupType = transactionObject.TopupType,
//                        ChargeMobileNumber = transactionObject.ChargeMobileNumber,
//                        ChargeType = transactionObject.ChargeType,
//                        MobileNumber = transactionObject.MobileNumber,
//                        TerminalCode = transactionObject.TerminalCode,
//                        OperatorId = transactionObject.OperatorId
//                    });

//                    _logger.LogInformation($@"BcpTopupTransaction DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"BcpTopupTransaction Tbl Updated.");
//                    else
//                        _logger.LogError($@"BcpTopupTransaction Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }

//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddShopTopUpChargeReverseTransaction(DomainTransaction transaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddShopTopUpChargeReverseTransaction. domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
//                using (_context = new TransactionsContext())
//                {
//                    var bcpTopupTransaction = await _context.BcpTopupTransactions.AsNoTracking()
//                        .Where(a => a.TransactionId == transaction.TransactionId &&
//                                    a.TransactionType == TransactionKind.ShopTopUPCharge)
//                        .OrderByDescending(o => o.Id)
//                        .FirstOrDefaultAsync();

//                    if (bcpTopupTransaction != null)
//                    {
//                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w =>
//                            w.TransactionId == bcpTopupTransaction.TransactionId);
//                        if (tranObj != null)
//                        {
//                            var transactionObject = transactionObjectString
//                                .JsonDeserializeWithSafeTime<BcpTopupTransaction>();

//                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId,
//                                _options.Job.ReverseJobInfo.BcpTopup, transaction.RsCode.ToString(),
//                                bcpTopupTransaction.InsertDate, transaction.CreateDateTime);

//                            if (serviceCallValidate.IsSuccess)
//                            {
//                                tranObj.State = TransactionState.Reversed;
//                                tranObj.UpdatedDateTime = DateTime.Now;
//                            }

//                            await _context.BcpTopupTransactions.AddAsync(new BcpTopupTransaction
//                            {
//                                TransactionId = transaction.TransactionId,
//                                InsertDate = DateTime.Now,
//                                IsSuccess = transactionObject.IsSuccess,
//                                Transaction = tranObj,
//                                TransactionType = (TransactionKind)transaction.DataKind,
//                                FlowIndex = transaction.Index,
//                                RequestZone = (ActiveMqQueueName)transaction.RequestZone,
//                                Message = transactionObject.Message,
//                                CreateDateTime = transaction.CreateDateTime,
//                                RequestId = transaction.RequestId,
//                                BaseDateTime = tranObj.InsertDate,
//                                Guid = transactionObject.Guid,
//                                JwtToken = transactionObject.JwtToken,
//                                ProductId = transactionObject.ProductId,
//                                ReceivedDt = transactionObject.ReceivedDt,
//                                ReferenceNo = transactionObject.ReferenceNo,
//                                RsCode = transaction.RsCode,
//                                ErrorCode = transactionObject.ErrorCode,
//                                Sender = transactionObject.Sender,
//                                TraceNo = transactionObject.TraceNo,

//                            });

//                            _logger.LogInformation($@"ReverseBcpTopupTransaction DbModel created TrxId:{transaction.TransactionId}");

//                            result = await _context.SaveChangesAsync() > 0;

//                            if (result)
//                                _logger.LogInformation($@"BcpTopupTransaction Tbl Updated.");
//                            else
//                                throw new DbUpdateException($"BcpTopupTransaction Tbl failed Update {transaction.TransactionId}");
//                        }
//                        else
//                            throw new NullReferenceException($@"BcpTopupTransaction Trx Not Found: {bcpTopupTransaction.TransactionId}");
//                    }
//                    else
//                        throw new NullReferenceException($@"BcpTopupTransaction SubTrx Not Found: {transaction.TransactionId}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, exception.Message);
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }

//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddPinChargePurchaseTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddPinChargeTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}.");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<PinChargePurchaseTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;

//                    var dateTimeNow = DateTime.Now;
//                    if (transactionObject.PinChargeVouchers != null && transactionObject.PinChargeVouchers.Any())
//                        foreach (var detail in transactionObject.PinChargeVouchers)
//                        {
//                            detail.BaseDateTime = transaction.InsertDate;
//                            detail.InsertDate = dateTimeNow;
//                        }

//                    await _context.PinChargePurchaseTransactions.AddAsync(new PinChargePurchaseTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = dateTimeNow,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        ProductId = transactionObject.ProductId,
//                        RsCode = domainTransaction.RsCode,
//                        ErrorCode = transactionObject.ErrorCode,
//                        MobileNumber = transactionObject.MobileNumber,
//                        Count = transactionObject.Count,
//                        EChargeId = transactionObject.EChargeId,
//                        NationalCode = transactionObject.NationalCode,
//                        ReferenceId = transactionObject.ReferenceId,
//                        UserTid = transactionObject.UserTid,
//                        PinChargeVouchers = transactionObject.PinChargeVouchers
//                    });
//                    _logger.LogInformation($@"PinChargePurchaseTrx DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"PinChargePurchaseTrx Tbl Updated.");
//                    else
//                        _logger.LogError($@"PinChargePurchaseTrx Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }

//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddIntegrationInstallmentPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to AddIntegrationInstallmentPaymentTransaction Trx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.InstallmentPaymentTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = DateTime.Now,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.InstallmentPaymentTransactions.AddAsync(new InstallmentPaymentTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        EffectiveDate = transactionObject.EffectiveDate,
//                        FileNumber = transactionObject.FileNumber,
//                        SourceAccount = transactionObject.SourceAccount,
//                        TransactionCode = transactionObject.TransactionCode,
//                        Type = transactionObject.Type,
//                        Amount = transactionObject.Amount,
//                        InsertDate = DateTime.Now,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        RsCode = domainTransaction.RsCode,
//                        ErrorCode = transactionObject.ErrorCode,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate
//                    });
//                    _logger.LogInformation($@"InstallmentPay DbModel created TrxId: {domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"InstallmentPay Tbl Updated.");
//                    else
//                        _logger.LogError($@"InstallmentPay Tbl failed Update TrxId: {domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }

//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddIntegrationInstallmentPaymentReverseTransaction(DomainTransaction transaction, string transactionObjectString)
//        {
//            bool result;
//            try
//            {
//                _logger.LogInformation($@"Try to IntegrationInstallmentPaymentReverse domainTrx: {transaction.ToJson()},trxObj: {transactionObjectString}.");
//                using (_context = new TransactionsContext())
//                {
//                    var installmentPaymentTransaction = await _context.InstallmentPaymentTransactions.AsNoTracking()
//                        .Where(a => a.TransactionId == transaction.TransactionId &&
//                                    a.TransactionType == TransactionKind.IntegrationInstallmentPayment)
//                        .OrderByDescending(o => o.Id)
//                        .FirstOrDefaultAsync();

//                    if (installmentPaymentTransaction != null)
//                    {
//                        var tranObj = await _context.Transactions.FirstOrDefaultAsync(w =>
//                            w.TransactionId == installmentPaymentTransaction.TransactionId);
//                        if (tranObj != null)
//                        {
//                            var transactionObject = transactionObjectString
//                                .JsonDeserializeWithSafeTime<InstallmentPaymentTransaction>();

//                            var serviceCallValidate = _processServiceCall.IsSuccess(_requestId, _options.Job.ReverseJobInfo.IntegrationInstallmentPayment, transaction.RsCode.ToString(), installmentPaymentTransaction.InsertDate, transaction.CreateDateTime);

//                            if (serviceCallValidate.IsSuccess)
//                            {
//                                tranObj.State = TransactionState.Reversed;
//                                tranObj.UpdatedDateTime = DateTime.Now;
//                            }

//                            await _context.InstallmentPaymentTransactions.AddAsync(new InstallmentPaymentTransaction
//                            {
//                                TransactionId = transaction.TransactionId,
//                                InsertDate = DateTime.Now,
//                                IsSuccess = transactionObject.IsSuccess,
//                                Transaction = tranObj,
//                                TransactionType = (TransactionKind)transaction.DataKind,
//                                FlowIndex = transaction.Index,
//                                RequestZone = (ActiveMqQueueName)transaction.RequestZone,
//                                Message = transactionObject.Message,
//                                CreateDateTime = transaction.CreateDateTime,
//                                RequestId = transaction.RequestId,
//                                BaseDateTime = tranObj.InsertDate,
//                                RsCode = transaction.RsCode,
//                                ErrorCode = transactionObject.ErrorCode,
//                                FileNumber = transactionObject.FileNumber
//                            });

//                            _logger.LogInformation($@"IntegrationInstallmentPaymentReverse DbModel created TrxId:{transaction.TransactionId}");

//                            result = await _context.SaveChangesAsync() > 0;

//                            if (result)
//                                _logger.LogInformation($@"InstallmentPayment Tbl Updated.");
//                            else
//                                throw new DbUpdateException($"InstallmentPayment Tbl failed Update {transaction.TransactionId}");
//                        }
//                        else
//                            throw new NullReferenceException($@"InstallmentPayment Trx Not Found: {installmentPaymentTransaction.TransactionId}");
//                    }
//                    else
//                        throw new NullReferenceException($@"IntegrationInstallmentPayment SubTrx Not Found: {transaction.TransactionId}");
//                }
//            }
//            catch (NullReferenceException exception)
//            {
//                _logger.LogWarning(exception, exception.Message);
//                throw;
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }

//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddTransferSatnaRequestB2CTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            var datTimeNow = DateTime.Now;
//            try
//            {
//                _logger.LogInformation($@"Try to AddTransferSatnaRequestB2CTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.SatnaB2CTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = datTimeNow,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.SatnaB2CTransactions.AddAsync(new SatnaB2CTransaction
//                    {

//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = datTimeNow,
//                        RsCode = domainTransaction.RsCode,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        Amount = transactionObject.Amount,
//                        DetailType = transactionObject.DetailType,
//                        SourceAccount = transactionObject.SourceAccount,
//                        RecieverNameOrCompanyType = transactionObject.RecieverNameOrCompanyType,
//                        RecieverFamilyNameOrCompanyName = transactionObject.RecieverFamilyNameOrCompanyName,
//                        DestinationIban = transactionObject.DestinationIban,
//                        InstructionId = transactionObject.InstructionId,
//                        UserReferenceNumber = transactionObject.UserReferenceNumber,
//                        Status = transactionObject.Status,
//                        ReferenceNumber = transactionObject.ReferenceNumber,
//                        TransactionChannel = transactionObject.TransactionChannel,
//                        ErrorCode = transactionObject.ErrorCode,
//                        RecieverNationalCode = transactionObject.RecieverNationalCode,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        TransactionCode = transactionObject.TransactionCode,
//                        Branch = transactionObject.Branch,
//                        TransactionNumber = transactionObject.TransactionNumber
//                    }); _logger.LogInformation($@"SatnaB2C DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"SatnaB2C Tbl Updated.");
//                    else
//                        _logger.LogError($@"SatnaB2C Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddPolPaymentOrderTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            var datTimeNow = DateTime.Now;
//            try
//            {
//                _logger.LogInformation($@"Try to AddPolPaymentOrderTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainPolPaymentTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = datTimeNow,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.PolPaymentOrderTransactions.AddAsync(new PolPaymentOrderTransaction
//                    {

//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = datTimeNow,
//                        RsCode = domainTransaction.RsCode,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        Amount = transactionObject.Amount,
//                        CustomerNumber = transactionObject.CustomerNumber,
//                        Identifier = transactionObject.Identifier,
//                        IdentifierType = transactionObject.IdentifierType,
//                        TerminalType = transactionObject.TerminalType,
//                        DestIBAN = transactionObject.DestIBAN,
//                        Description = transactionObject.Description,
//                        ReferenceNumber = transactionObject.ReferenceNumber,
//                        ErrorCode = transactionObject.ErrorCode,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate
//                    }); _logger.LogInformation($@"PolPaymentOrder DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"PolPaymentOrder Tbl Updated.");
//                    else
//                        _logger.LogError($@"PolPaymentOrder Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddTransferSatnaRequestB2BTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            var datTimeNow = DateTime.Now;
//            try
//            {
//                _logger.LogInformation($@"Try to AddTransferSatnaRequestB2BTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.SatnaB2BTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = datTimeNow,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.SatnaB2BTransactions.AddAsync(new SatnaB2BTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = datTimeNow,
//                        RsCode = domainTransaction.RsCode,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        Amount = transactionObject.Amount,
//                        MoneySourceAccount = transactionObject.MoneySourceAccount,
//                        DestBankCode = transactionObject.DestBankCode,
//                        ReferenceNumber = transactionObject.ReferenceNumber,
//                        TransactionNumber = transactionObject.TransactionNumber,
//                        ErrorCode = transactionObject.ErrorCode,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        Branch = transactionObject.Branch,
//                        TransactionCode = transactionObject.TransactionCode

//                    }); _logger.LogInformation($@"SatnaB2B DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"SatnaB2B Tbl Updated.");
//                    else
//                        _logger.LogError($@"SatnaB2B Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddCommissionTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            var datTimeNow = DateTime.Now;
//            try
//            {
//                _logger.LogInformation($@"Try to AddCommissionTransactionTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<Core.Business.TransactionModels.CommissionTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = datTimeNow,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.CommissionTransactions.AddAsync(new CommissionTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = datTimeNow,
//                        RsCode = domainTransaction.RsCode,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        DocumentitemType = transactionObject.DocumentitemType,
//                        DocumentitemValue = transactionObject.DocumentitemValue,
//                        CommissionCode = transactionObject.CommissionCode,
//                        ReceiveOrReverse = transactionObject.ReceiveOrReverse,
//                        DocumentNumber = transactionObject.DocumentNumber,
//                        ErrorCode = transactionObject.ErrorCode,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        TransactionCode = transactionObject.TransactionCode

//                    });
//                    _logger.LogInformation($@"CommissionTransaction DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"CommissionTransaction Tbl Updated.");
//                    else
//                        _logger.LogError($@"CommissionTransaction Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddChargeTopupPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            var datTimeNow = DateTime.Now;
//            try
//            {
//                _logger.LogInformation($@"Try to Add ChargeTopupPaymentReportTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainChargeTopupPaymentTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = datTimeNow,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.ChargeTopupPaymentTransactions.AddAsync(new ChargeTopupPaymentTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = datTimeNow,
//                        RsCode = domainTransaction.RsCode,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        MaskCardNumber = transactionObject.MaskCardNumber,
//                        HashCardNumber = transactionObject.HashCardNumber,
//                        EncryptCardNumber = transactionObject.EncryptCardNumber,
//                        Email = transactionObject.Email,
//                        ClientIP = transactionObject.ClientIP,
//                        TransactionDate = transactionObject.TransDate,
//                        Terminal = transactionObject.Terminal,
//                        MerchantCode = transactionObject.MerchantCode,
//                        TerminalCode = transactionObject.TerminalCode,
//                        ProductCode = transactionObject.ProductCode,
//                        CardAmount = transactionObject.CardAmount,
//                        Mobile = transactionObject.Mobile,
//                        CardHolderMobileNo = transactionObject.CardHolderMobileNo,
//                        AppName = transactionObject.AppName,
//                        ChargeCompany = transactionObject.ChargeCompany,
//                        VerifyIndex = transactionObject.VerifyIndex,
//                        SeqNumber = transactionObject.SeqNumber,
//                        ReferenceNumber = transactionObject.ReferenceNumber,
//                        TransDate = transactionObject.TransDate,
//                        UnqReferenceNumber = transactionObject.UnqReferenceNumber,

//                    });

//                    _logger.LogInformation($@"ChargeTopupPayment DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"ChargeTopupPayment Tbl Updated.");
//                    else
//                        _logger.LogError($@"ChargeTopupPayment Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }

//        private async Task<bool> AddBillPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            var dateTimeNow = DateTime.Now;
//            try
//            {
//                _logger.LogInformation($@"Try to Add BillPaymentTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainBillPaymentTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = dateTimeNow,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.BillPaymentTransactions.AddAsync(new BillPaymentTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        InsertDate = dateTimeNow,
//                        RsCode = domainTransaction.RsCode,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        Message = transactionObject.Message,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        BaseDateTime = transaction.InsertDate,
//                        MaskCardNumber = transactionObject.MaskCardNumber,
//                        EncryptCardNumber = transactionObject.EncryptCardNumber,
//                        HashCardNumber = transactionObject.HashCardNumber,
//                        Email = transactionObject.Email,
//                        ClientIP = transactionObject.ClientIP,
//                        BillIdentificationArg = transactionObject.BillIdentificationArg,
//                        PaymentIdentificationArg = transactionObject.PaymentIdentificationArg,
//                        DestCommandID = transactionObject.DestCommandID,
//                        Terminal = transactionObject.Terminal,
//                        MerchantCode = transactionObject.MerchantCode,
//                        TerminalCode = transactionObject.TerminalCode,
//                        Mobile = transactionObject.Mobile,
//                        TransactionDate = transactionObject.TransactionDate,
//                        ErrorCode = transactionObject.ErrorCode,
//                        SeqNumber = transactionObject.SeqNumber,
//                        ReferenceNumber = transactionObject.ReferenceNumber,
//                        TransDate = transactionObject.TransDate,
//                    });

//                    _logger.LogInformation($@"BillPayment DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"BillPayment Tbl Updated.");
//                    else
//                        _logger.LogError($@"BillPayment Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }


//        private async Task<bool> AddThirdPartyPaymentTransaction(DomainTransaction domainTransaction, string transactionObjectString)
//        {
//            bool result;
//            var datTimeNow = DateTime.Now;
//            try
//            {
//                _logger.LogInformation($@"Try to Add ThirdPartyPaymentReportTrx domainTrx: {domainTransaction.ToJson()}, trxObj: {transactionObjectString}");
//                var transactionObject = transactionObjectString.JsonDeserializeWithSafeTime<DomainThirdPartyPaymentTransaction>();
//                using (_context = new TransactionsContext())
//                {
//                    var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.TransactionId == domainTransaction.TransactionId);
//                    if (transaction == null)
//                    {
//                        transaction = new Transaction
//                        {
//                            ClientId = domainTransaction.ClientId,
//                            TransactionId = domainTransaction.TransactionId,
//                            UpdatedDateTime = datTimeNow,
//                            SkipFailedReverse = domainTransaction.SkipFailedReverse,
//                            Irreversible = domainTransaction.Irreversible,
//                            RequestId = domainTransaction.RequestId,
//                            State = domainTransaction.RsCode == 1 ? TransactionState.Success : TransactionState.Failed
//                        };
//                    }
//                    else
//                    {
//                        transaction.Irreversible = !transaction.Irreversible ? domainTransaction.Irreversible : transaction.Irreversible;
//                    }

//                    await _context.ThirdPartyPaymentTransactions.AddAsync(new ThirdPartyPaymentTransaction
//                    {
//                        TransactionId = domainTransaction.TransactionId,
//                        TransactionType = (TransactionKind)domainTransaction.DataKind,
//                        RsCode = domainTransaction.RsCode,
//                        CreateDateTime = domainTransaction.CreateDateTime,
//                        RequestId = domainTransaction.RequestId,
//                        FlowIndex = domainTransaction.Index,
//                        RequestZone = (ActiveMqQueueName)domainTransaction.RequestZone,
//                        InsertDate = datTimeNow,
//                        IsSuccess = transactionObject.IsSuccess,
//                        Transaction = transaction,
//                        Message = transactionObject.Message,
//                        BaseDateTime = transaction.InsertDate,
//                        MaskCardNumber = transactionObject.MaskCardNumber,
//                        HashCardNumber = transactionObject.HashCardNumber,
//                        EncryptCardNumber = transactionObject.EncryptCardNumber,
//                        Email = transactionObject.Email,
//                        ClientIP = transactionObject.ClientIP,
//                        TransactionDate = transactionObject.TransactionDate,
//                        Terminal = transactionObject.Terminal,
//                        MerchantCode = transactionObject.MerchantCode,
//                        TerminalCode = transactionObject.TerminalCode,
//                        CardHolderMobileNo = transactionObject.CardHolderMobileNo,
//                        AppName = transactionObject.AppName,
//                        Amount = transactionObject.Amount,
//                        Company = transactionObject.Company,
//                        ErrorCode = transactionObject.ErrorCode,
//                        CompanyName = transactionObject.CompanyName,
//                        ReferenceNumber = transactionObject.ReferenceNumber,
//                        SeqNumber = transactionObject.SeqNumber,
//                        TransDate = transactionObject.TransDate
//                    });

//                    _logger.LogInformation($@"ThirdPartyPayment DbModel created TrxId:{domainTransaction.TransactionId}");

//                    result = await _context.SaveChangesAsync() > 0;

//                    if (result)
//                        _logger.LogInformation($@"ThirdPartyPayment Tbl Updated.");
//                    else
//                        _logger.LogError($@"ThirdPartyPayment Tbl failed Update TrxId:{domainTransaction.TransactionId}");
//                }
//            }
//            catch (Exception exception)
//            {
//                _logger.LogError(exception, exception.Message);
//                throw;
//            }
//            finally
//            {
//                _context.Dispose();
//            }
//            _logger.LogInformation($@"Res: {result}.");
//            return result;
//        }
//        #endregion
//    }
//}
