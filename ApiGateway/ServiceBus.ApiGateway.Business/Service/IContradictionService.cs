using AutoMapper;
using BTM.Domain.InstallmentPaymentTransactions;
using BTM.Domain.IssueTransactions;
using BTM.Domain.Notifications;
using BTM.Domain.PayaTransactions;
using BTM.Domain.PodTransferMoneyTransactions;
using BTM.Domain.ReceivePodInstallmentTransactions;
using BTM.Domain.ReverseJobInfos;
using BTM.Domain.SatnaTransactions;
using BTM.Domain.Transactions;
using BTM.Domain.TransferCards;
using Confluent.Kafka;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Namotion.Reflection;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Business.Handlers.Db;
using ServiceBus.ApiGateway.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.Elastic;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.Inquiries;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.IssueDocForPasargadToPod;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer.Helpers;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer.Inputs;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.PodPayaTransfer.Results;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.ReceiveInstallmentPod.Inputs;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.ReceiveInstallmentPod.Results;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.Exceptions;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Security.Policy;
using System.Text;
using static ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.Inquiries.CardTransferFinalTrxState;

using PodTransferMoneyTransaction = BTM.Domain.PodTransferMoneyTransactions.PodTransferMoneyTransaction;

namespace ServiceBus.ApiGateway.Business.Service
{
    public interface IContradictionService
    {
        Task<List<TransactionDto>> GetTransactionsAsync(InputFilterDto input, ContradictionType contradictionType);
        Task<List<TransactionDto>> InquiryUnKownStateTransactionAsync(IEnumerable<string> transactionIds);

        Task<List<TransactionDto>> ResolveContradictionPodPayaTransfer(IEnumerable<string> transactionIds);

        Task<List<TransactionDto>> ResolveContradictionReceiveInstallmentPod(IEnumerable<string> transactionIds);
    }

    public abstract class BaseContradictionService<TContradictionType> : IContradictionService
    {
        private readonly ContradictionOption contradictionOption;
        private readonly TransactionsContext transactionsContext;
        private readonly ILogger<BaseContradictionService<TContradictionType>> logger;
        private readonly IMapper mapper;
        private IConfiguration _configuration { get; }
        private string dbType { get; set; }
        Stopwatch stopwatch = new Stopwatch();

        public BaseContradictionService(
           ContradictionOption contradictionOption,
           TransactionsContext transactionsContext,
           ILogger<BaseContradictionService<TContradictionType>> logger,
           IMapper mapper,
           IConfiguration Configuration)
        {
            this.contradictionOption = contradictionOption;
            this.transactionsContext = transactionsContext;
            this.logger = logger;
            this.mapper = mapper;
            _configuration = Configuration;
            dbType = _configuration.GetSection("ConnectionStrings:DbType").Value?.ToUpper();
        }
        public async Task<List<TransactionDto>> InquiryUnKownStateTransactionAsync(IEnumerable<string> transactionIds)
        {
            logger.LogDebug($@"{typeof(TContradictionType).Name} InquiryTransaction by ids: {JsonConvert.SerializeObject(transactionIds)}");
            List<Transaction> dbTransactions = GetTransactionListWithDetail(transactionIds);

            List<TransactionDto> result = new List<TransactionDto>();
            logger.LogDebug($@"starting transaction iquiry");
            foreach (var item in dbTransactions)
            {
                try
                {
                    if (item.UpdatedDateTime.HasValue && item.UpdatedDateTime.Value.AddMinutes(5) > DateTime.Now)
                    {
                        logger.LogDebug("This Trx should skip for Transaction's UpdatedDateTime");
                        continue;
                    }
                    var toDate = item.InsertDate.AddDays(1);
                    if (toDate.Date > DateTime.Now.Date)
                    {
                        toDate = DateTime.Now.Date.AddDays(1).AddTicks(-1);
                        logger.LogDebug($@"toDate was future and changed to :{toDate}");
                    }

                    var inquiry = await InquiryFromCoreAsync(item.TransactionId, item.InsertDate.AddDays(-1), toDate);
                    logger.LogDebug($@"transactionId: {item.TransactionId} | inquiry result: {JsonConvert.SerializeObject(inquiry)}");
                    await InsertTransactionFromCoreAsync(item, inquiry);
                    logger.LogDebug($@"transactionId: {item.TransactionId} | added to {typeof(TContradictionType).Name} tbl and updated Transactions tbl");
                    await SaveContext();
                    logger.LogInformation($@"transactionId: {item.TransactionId} | saved context");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $@"transactionId: {item.TransactionId} | inquiry result: {JsonConvert.SerializeObject(ex.Message)}");

                    var mappedItem = mapper.Map<TransactionDto>(item);
                    mappedItem.ErrorData = ex.Message;
                    result.Add(mappedItem);
                }
            }
            logger.LogDebug($@"end {typeof(TContradictionType).Name} transaction iquiry");

            return result;
        }

        public async Task<List<TransactionDto>> InquiryUnKownStateTransferCardToCardTransactionAsync(IEnumerable<string> transactionIds)
        {
            logger.LogDebug($@"{typeof(TContradictionType).Name} InquiryUnKownStateTransferCardToCardTransactionAsync by ids: {JsonConvert.SerializeObject(transactionIds)}");
            List<Transaction> dbTransactions = GetTransactionListWithDetail(transactionIds);

            List<TransactionDto> result = new List<TransactionDto>();
            SourceCardInfo cardDetail = new SourceCardInfo();
            logger.LogDebug($@"starting cardTransfer transaction iquiry");
            string transferedBankBin = string.Empty;
            foreach (var item in dbTransactions)
            {
                try
                {
                    if (contradictionOption.CardTransferConfig.Dmz.ModuleApiIds.Contains(item.ModuleApiId.Value) && item.EsbRequestZone.ToLower() == "dmz" ||
                        contradictionOption.CardTransferConfig.Mz.ModuleApiIds.Contains(item.ModuleApiId.Value) && item.EsbRequestZone.ToLower() == "mz")
                    {
                        cardDetail = item.RequestBody.JsonDeserialize<SourceCardInfo>();
                        if (!string.IsNullOrWhiteSpace(cardDetail.SourceCardNumber))
                        {
                            var inputRequestIssuerTransferCard = item.RequestBody.JsonDeserialize<InputRequestIpg>();
                            transferedBankBin = inputRequestIssuerTransferCard.SourceCardNumber.Substring(0, 6);
                            if (contradictionOption.CardTransferConfig.IssuerBins.Any(e => e.Equals(transferedBankBin)))
                            {
                                var responseFromIpg = await InquiryFromIpgAsync(item.TransactionId);
                                logger.LogDebug($@"transactionId: {item.TransactionId} | ipg PayOrder inquiry result: {JsonConvert.SerializeObject(responseFromIpg)}");
                                await InsertCardTransferTransactionFromIpgAsync(item, responseFromIpg, inputRequestIssuerTransferCard);
                            }
                            else
                                logger.LogDebug($@"this transaction shouldnt be here : {item.TransactionId} SourceCardNumber:{cardDetail.SourceCardNumber}, it is not Issuer Bank");
                        }
                        else if (!string.IsNullOrWhiteSpace(cardDetail.SourcePAN))
                        {
                            InputRequestHub inputRequestHub = item.RequestBody.JsonDeserialize<InputRequestHub>();
                            transferedBankBin = inputRequestHub.SourcePAN.Substring(0, 6);
                            if (contradictionOption.CardTransferConfig.IssuerBins.Any(e => e.Equals(transferedBankBin)))
                            {
                                var responseFromIpg = await InquiryFromIpgAsync(item.TransactionId);
                                logger.LogDebug($@"transactionId: {item.TransactionId} | ipg PayOrder inquiry result: {JsonConvert.SerializeObject(responseFromIpg)}");
                                await InsertCardTransferTransactionFromIpgAsync(item, responseFromIpg, inputRequestHub);
                            }
                            else
                                logger.LogDebug($@"this transaction shouldnt be here : {item.TransactionId} SourcePan:{cardDetail.SourcePAN} it is not Issuer Bank");
                        }
                        else if (!string.IsNullOrWhiteSpace(cardDetail.CardId))
                        {
                            InputRequestHub inputRequestHub = item.RequestBody.JsonDeserialize<InputRequestHub>();
                            var responseFromEsbHubShaparak = await InquiryCardTransferFromEsbApiAsync(item.TransactionId, inputRequestHub);
                            await InsertCardTransferTransactionFromEsbHubAsync(item, responseFromEsbHubShaparak, inputRequestHub);
                        }
                        else
                            logger.LogDebug($@"this transaction does not have enough proprty : {item.TransactionId} . SourcePan:{cardDetail.SourcePAN},CardId:{cardDetail.CardId},SourceCardNumber:{cardDetail.SourceCardNumber}");
                    }
                    logger.LogDebug($@"transactionId: {item.TransactionId} | added to {typeof(TContradictionType).Name} tbl and updated Transactions tbl");
                    await SaveContext();
                    logger.LogDebug($@"transactionId: {item.TransactionId} | saved context");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $@"transactionId: {item.TransactionId} | inquiry result: {JsonConvert.SerializeObject(ex.Message)}");

                    var mappedItem = mapper.Map<TransactionDto>(item);
                    mappedItem.ErrorData = ex.Message;
                    result.Add(mappedItem);
                }
            }
            logger.LogDebug($@"end {typeof(TContradictionType).Name} transaction iquiry");

            return result;
        }

        public async Task<List<TransactionDto>> GetTransactionsAsync(InputFilterDto input, ContradictionType contradictionType)
        {
            try
            {
                var res = input.Validate(contradictionOption);
                if (!res)
                    throw new InvalidModelStateException($"input date not valid, max period day is {contradictionOption.MaxPeriodDay}", "ToDate", $"input date not valid, max period day is {contradictionOption.MaxPeriodDay}");

                logger.LogDebug($"input parameters validate-> input: {input.ToSafeJson()} | contradictionType: {contradictionType.ToString()}");

                var dbTransactions = transactionsContext.Transactions.AsNoTracking()
                    .SetValidateCondition(contradictionType).AsQueryable();
                logger.LogDebug("SetValidateCondition is ok");

                var fromDate = new DateTime(input.FromDate.Value.Year, input.FromDate.Value.Month, input.FromDate.Value.Day, 0, 0, 0);

                if (typeof(TContradictionType).Name == nameof(PayaContradictionService))
                {
                    dbTransactions = dbTransactions.SetPayaModuleApiConfig(contradictionOption)
                     .SetDateFilter(fromDate, input.ToDate.Value, contradictionOption.InsertCareDate);

                    logger.LogDebug("ContradictionType is paya and set data filter");
                }
                else if (typeof(TContradictionType).Name == nameof(SatnaContradictionService))
                {
                    dbTransactions = dbTransactions.SetSatnaModuleApiConfig(contradictionOption)
                    .SetDateFilter(fromDate, input.ToDate.Value, contradictionOption.InsertCareDate);

                    logger.LogDebug("ContradictionType is satna and set data filter");
                }
                else if (typeof(TContradictionType).Name == nameof(IssueDocumentContradictionService))
                {
                    dbTransactions = dbTransactions.SetIssueDocumentModuleApiConfig(contradictionOption)
                    .SetDateFilter(fromDate, input.ToDate.Value, contradictionOption.InsertCareDate);

                    logger.LogDebug("ContradictionType is issuedocument and set data filter");
                }
                else if (typeof(TContradictionType).Name == nameof(SiaghContradictionService))
                {
                    dbTransactions = dbTransactions.SetSiaghModuleApiConfig(contradictionOption)
                    .SetDateFilter(fromDate, input.ToDate.Value, contradictionOption.InsertCareDate);

                    logger.LogDebug("ContradictionType is siagh and set data filter");
                }
                else if (typeof(TContradictionType).Name == nameof(CardTransferContradictionService))
                {
                    dbTransactions = dbTransactions.SetCardTransferModuleApiConfig(contradictionOption)
                    .SetDateFilter(fromDate, input.ToDate.Value, contradictionOption.InsertCareDate);

                    logger.LogDebug("ContradictionType is cardtransfer and set data filter");
                }
                else if (typeof(TContradictionType).Name == nameof(PodPayaTransferContradictionService))
                {
                    dbTransactions = dbTransactions.SetPodPayaTransferModuleApiConfig(contradictionOption)
                    .SetDateFilter(fromDate, input.ToDate.Value, contradictionOption.InsertCareDate);

                    logger.LogDebug("ContradictionType is PodPayaTransfer and set data filter");
                }
                else if (typeof(TContradictionType).Name == nameof(ReceiveInstallmentPodContradictionService))
                {
                    dbTransactions = dbTransactions.SetReceiveInstallmentPodModuleApiConfig(contradictionOption)
                    .SetDateFilter(fromDate, input.ToDate.Value, contradictionOption.InsertCareDate);

                    logger.LogDebug("ContradictionType is ReceiveInstallmentPod and set data filter");
                }
                else if (typeof(TContradictionType).Name == nameof(LoanSettlementContradictionService))
                {
                    dbTransactions = dbTransactions.SetLoanSettlementModuleApiConfig(contradictionOption)
                    .SetDateFilter(fromDate, input.ToDate.Value, contradictionOption.InsertCareDate);

                    logger.LogDebug("ContradictionType is LoanSettlement and set data filter");
                }
                else if (typeof(TContradictionType).Name == nameof(IssueDocForPasargadToPodContradictionService))
                {
                    dbTransactions = dbTransactions.SetIssueDocForPasargadToPodApiZoneConfig(contradictionOption)
                    .SetDateFilter(fromDate, input.ToDate.Value, contradictionOption.InsertCareDate);

                    logger.LogInformation("ContradictionType is IssueDocForPasargadToPod and set data filter");
                }
                else
                    throw new Exception($"contradiction type not valid({typeof(TContradictionType).Name})");

                dbTransactions = dbTransactions.OrderByDescending(m => m.InsertDate).Take(contradictionOption.TakeCount);
                logger.LogDebug("query OrderByDescending is ok");
                logger.LogDebug($"ContradictionQueryString: {dbTransactions.ToQueryString()}"); 
                stopwatch.Reset();
                stopwatch.Start();
                var trans = await dbTransactions.ToListWithNoLockAsync(dbType: dbType?.ToUpper() ?? input.DbType?.ToUpper());
                stopwatch.Stop();


                if (typeof(TContradictionType).Name == nameof(PayaContradictionService))
                    trans = trans.AsQueryable().SetPayaApiZoneConfig(contradictionOption).ToList();
                else if (typeof(TContradictionType).Name == nameof(SatnaContradictionService))
                    trans = trans.AsQueryable().SetSatnaApiZoneConfig(contradictionOption).ToList();
                else if (typeof(TContradictionType).Name == nameof(IssueDocumentContradictionService))
                    trans = trans.AsQueryable().SetIssueDocumentApiZoneConfig(contradictionOption).ToList();
                else if (typeof(TContradictionType).Name == nameof(SiaghContradictionService))
                    trans = trans.AsQueryable().SetSiaghApiZoneConfig(contradictionOption).ToList();
                else if (typeof(TContradictionType).Name == nameof(CardTransferContradictionService))
                    trans = trans.AsQueryable().SetCardTransferApiZoneConfig(contradictionOption).ToList();
                else if (typeof(TContradictionType).Name == nameof(PodPayaTransferContradictionService))
                    trans = trans.AsQueryable().SetPodPayaTransferModuleApiZoneConfig(contradictionOption).ToList();
                else if (typeof(TContradictionType).Name == nameof(ReceiveInstallmentPodContradictionService))
                    trans = trans.AsQueryable().SetReceiveInstallmentPodModuleApiZoneConfig(contradictionOption).ToList();
                else if (typeof(TContradictionType).Name == nameof(LoanSettlementContradictionService))
                    trans = trans.AsQueryable().SetLoanSettlementModuleApiZoneConfig(contradictionOption).ToList();
                else if (typeof(TContradictionType).Name == nameof(IssueDocForPasargadToPodContradictionService))
                    trans = trans.AsQueryable().SetIssueDocForPasargadToPodApiZoneConfig(contradictionOption).ToList();

                logger.LogDebug($"query executed and get data from db. count({trans.Count()})");
                logger.LogDebug($"query executed in {stopwatch.ElapsedMilliseconds}ms");

                return mapper.Map<List<TransactionDto>>(trans);
            }
            catch (Exception ex)
            {

                stopwatch.Stop();
                logger.LogDebug($"query executed in {stopwatch.ElapsedMilliseconds}ms");

                logger.LogError(ex, "error in GetTransactionsAsync");
                throw;
            }

        }

        public async Task<List<TransactionDto>> InquiryFromCoreAsync(IEnumerable<string> transactionIds)
        {
            logger.LogDebug($@"{typeof(TContradictionType).Name} InquiryTransaction by ids: {JsonConvert.SerializeObject(transactionIds)}");
            List<Transaction> dbTransactions = GetTransactionListWithDetail(transactionIds);

            List<TransactionDto> result = new List<TransactionDto>();
            logger.LogDebug($@"starting transaction iquiry");
            foreach (var item in dbTransactions)
            {
                try
                {
                    var inquiry = await InquiryFromCoreAsync(item.TransactionId, item.InsertDate.AddDays(-1), item.InsertDate.AddDays(1));
                    logger.LogDebug($@"transactionId: {item.TransactionId} | inquiry result: {JsonConvert.SerializeObject(inquiry)}");
                    await InsertTransactionFromCoreAsync(item, inquiry);
                    logger.LogDebug($@"transactionId: {item.TransactionId} | added to {typeof(TContradictionType).Name} tbl and updated Transactions tbl");
                    await SaveContext();
                    logger.LogInformation($@"transactionId: {item.TransactionId} | saved context");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $@"transactionId: {item.TransactionId} | inquiry result: {JsonConvert.SerializeObject(ex.Message)}");

                    var mappedItem = mapper.Map<TransactionDto>(item);
                    mappedItem.ErrorData = ex.Message;
                    result.Add(mappedItem);
                }
            }
            logger.LogDebug($@"end {typeof(TContradictionType).Name} transaction iquiry");

            return result;
        }

        public async Task<List<TransactionDto>> InquirySuccessTransactionsAsync(IEnumerable<string> transactionIds)
        {
            logger.LogDebug($@"InquirySuccessTransaction {typeof(TContradictionType).Name} by ids: {JsonConvert.SerializeObject(transactionIds)}");
            var dbTransactions = transactionsContext.Transactions.AsNoTracking()
                .Where(m => transactionIds.Contains(m.TransactionId)).ToList();

            List<TransactionDto> result = new List<TransactionDto>();
            logger.LogDebug($@"starting transaction iquiry");
            foreach (var item in dbTransactions)
            {
                try
                {
                    var inquiry = await InquiryFromCoreAsync(item.TransactionId, item.InsertDate.AddDays(-1), item.InsertDate.AddDays(1));
                    logger.LogDebug($@"transactionId: {item.TransactionId} | inquiry result: {JsonConvert.SerializeObject(inquiry)}");
                    await SetNotificationAsync(item, inquiry);
                    logger.LogDebug($@"transactionId: {item.TransactionId} | added to Notification tbl");
                    await SaveContext();
                    logger.LogInformation($@"transactionId: {item.TransactionId} | saved context");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $@"transactionId: {item.TransactionId} | inquiry result: {JsonConvert.SerializeObject(ex.Message)}");

                    var mappedItem = mapper.Map<TransactionDto>(item);
                    mappedItem.ErrorData = ex.Message;
                    result.Add(mappedItem);
                }
            }
            logger.LogDebug($@"end {typeof(TContradictionType).Name} transaction iquiry");

            return result;
        }

        public async Task<List<TransactionDto>> ResolveContradictionPodPayaTransfer(IEnumerable<string> transactionIds)
        {
            logger.LogDebug($@"PodPayaTransferContradiction Inquiry by ids: {transactionIds.ToSafeJson()}");

            List<Transaction> dbTransactions = GetTransactionListWithDetail(transactionIds);

            List<TransactionDto> result = new List<TransactionDto>();
            Transaction transaction = null;
            try
            {
                foreach (var item in dbTransactions)
                {
                    if (item.UpdatedDateTime.HasValue && item.UpdatedDateTime.Value.AddMinutes(contradictionOption.PodPayaTransferConfig.SkipUpdateTimeTransaction) > DateTime.Now)
                    {
                        logger.LogWarning($"PodPayaTransferContradiction TId: {item.TransactionId}, This Trx should skip for UpdatedDateTime");
                        continue;
                    }

                    transaction = item;
                    var inputTransferList = new InputTransferListDto()
                    {
                        TransactionId = item.TransactionId,
                        Size = 10,
                        Offset = 0
                    };

                    var url = contradictionOption.PodPayaTransferConfig.EsbPodTransferListUrl.Trim();
                    var acceptVersion = contradictionOption.PodPayaTransferConfig.AcceptVersion.Trim();
                    var body = inputTransferList.ToSafeJson();

                    logger.LogDebug($@"PodPayaTransferContradiction TId: {item.TransactionId}, starting inquiry");

                    var responseBody = await InquiryFromEsbApiAsync(url, acceptVersion, body);
                    var resultInquiry = responseBody.JsonDeserialize<ResultTransferListDto>();
                    logger.LogDebug($@"PodPayaTransferContradiction TId: {item.TransactionId}, inquiry result: {resultInquiry.ToSafeJson()}");

                    var insertResult = await InsertPodPayaTransferFromEsbAsync(item, resultInquiry);
                    if (insertResult)
                    {
                        await SaveContext();
                        logger.LogInformation($@"PodPayaTransferContradiction TId: {item.TransactionId}, transaction db updated");
                    }
                }

                logger.LogDebug("PodPayaTransferContradiction inquiry end");
            }
            catch (Exception exception)
            {
                logger.LogError(exception, $@"PodPayaTransferContradiction TId: {transaction?.TransactionId.ToSafeString()}, Exception Message: {exception.Message}, InnerException: {exception.InnerException}");

                var mappedItem = mapper.Map<TransactionDto>(transaction);
                mappedItem.ErrorData = exception.Message;
                result.Add(mappedItem);
            }

            return result;
        }

        public async Task<List<TransactionDto>> ResolveContradictionReceiveInstallmentPod(IEnumerable<string> transactionIds)
        {
            logger.LogDebug($@"ReceiveInstallmentPodContradiction Inquiry by ids: {transactionIds.ToSafeJson()}");
            List<Transaction> dbTransactions = GetTransactionListWithDetail(transactionIds);

            List<TransactionDto> result = new List<TransactionDto>();
            Transaction transaction = null;
            try
            {
                foreach (var item in dbTransactions)
                {
                    if (item.UpdatedDateTime.HasValue && item.UpdatedDateTime.Value.AddMinutes(contradictionOption.ReceiveInstallmentPodConfig.SkipUpdateTimeTransaction) > DateTime.Now)
                    {
                        logger.LogWarning($"ReceiveInstallmentPodContradiction TId: {item.TransactionId}, This Trx should skip for UpdatedDateTime");
                        continue;
                    }

                    transaction = item;
                    var input = new InputGetTransactionCodeDto()
                    {
                        TransactionId = item.TransactionId
                    };

                    var url = contradictionOption.ReceiveInstallmentPodConfig.EsbGetTransactionCodeFromTransactionIdUrl.Trim();
                    var acceptVersion = contradictionOption.ReceiveInstallmentPodConfig.AcceptVersion.Trim();
                    var body = input.ToSafeJson();

                    logger.LogDebug($@"ReceiveInstallmentPodContradiction TId: {item.TransactionId}, starting inquiry");

                    var responseBody = await InquiryFromEsbApiAsync(url, acceptVersion, body);
                    var resultInquiry = responseBody.JsonDeserialize<ResultGetTransactionCodeDto>();
                    logger.LogDebug($@"ReceiveInstallmentPodContradiction TId: {item.TransactionId}, inquiry result: {resultInquiry.ToSafeJson()}");

                    var insertResult = await InsertReceiveInstallmentPodFromEsbAsync(item, resultInquiry);
                    if (insertResult)
                    {
                        await SaveContext();
                        logger.LogInformation($@"ReceiveInstallmentPodContradiction TId: {item.TransactionId}, transaction db updated");
                    }
                }

                logger.LogDebug("ReceiveInstallmentPodContradiction inquiry end");
            }
            catch (Exception exception)
            {
                logger.LogError(exception, $@"ReceiveInstallmentPodContradiction TId: {transaction?.TransactionId.ToSafeString()}, Exception Message: {exception.Message}, InnerException: {exception.InnerException}");

                var mappedItem = mapper.Map<TransactionDto>(transaction);
                mappedItem.ErrorData = exception.Message;
                result.Add(mappedItem);
            }

            return result;
        }

        public async Task<List<TransactionDto>> ResolveContradictionIssueDocForPasargadToPod(IEnumerable<string> transactionIds)
        {

            logger.LogInformation($@"ResolveContradictionIssueDocForPasargadToPod : {typeof(TContradictionType).Name} InquiryTransaction by ids: {JsonConvert.SerializeObject(transactionIds)}");

            List<Transaction> dbTransactions = GetTransactionListWithDetail(transactionIds);

            List<TransactionDto> result = new List<TransactionDto>();
            logger.LogInformation($@"starting transaction iquiry");
            Transaction transaction = null;
            foreach (var item in dbTransactions)
            {
                try
                {
                    transaction = item;
                    var acceptVersion = contradictionOption.IssueDocForPasargadToPodConfig.AcceptVersion.Trim();
                    #region Issue Doc
                    var issuDocInput = new InputInquiryLightDocument()
                    {
                        TransactionId = item.TransactionId
                    };
                    var inquiryDocUrl = contradictionOption.IssueDocForPasargadToPodConfig.EsbInquiryLightDocumentUrl.Trim();

                    logger.LogInformation($@"IssueDocForPasargadToPodContradiction : transactionId: {item.TransactionId} 
                                    {Environment.NewLine} | IssueDocbody :{issuDocInput.ToSafeJson()} 
                                     {Environment.NewLine} IssueDocUrl: {inquiryDocUrl}");

                    logger.LogInformation($@"IssueDocForPasargadToPodContradiction TId: {item.TransactionId}, starting CoreResponseInquiry");
                    var coreResponseInquiry = await InquiryFromEsbApiAsync(inquiryDocUrl, acceptVersion, issuDocInput.ToSafeJson());
                    var coreResultInquiry = coreResponseInquiry.JsonDeserialize<ResultInquiryLightDocDto>();

                    logger.LogInformation($@"transactionId: {item.TransactionId} | coreResponseInquiry result: {coreResponseInquiry.ToSafeJson()}");


                    #endregion


                    #region PodTransferMoney

                    if (item.UpdatedDateTime.HasValue && item.UpdatedDateTime.Value.AddMinutes(contradictionOption.IssueDocForPasargadToPodConfig.SkipUpdateTimeTransaction) > DateTime.Now)
                    {
                        logger.LogWarning($"IssueDocForPasargadToPodContradiction TId: {item.TransactionId}, This Trx should skip for UpdatedDateTime");
                        continue;
                    }

                    var tranKindStep = transaction.TransactionKindStep?.SplitString(",");
                    var trxExtraPartStartIndex = transaction.ReusedCount > 0 ? tranKindStep.Length * transaction.ReusedCount : 0;
                    var tempIndex = trxExtraPartStartIndex + 1;
                    var reqTid = $"{transaction.TransactionId}{(tempIndex > 0 ? $"-{tempIndex}" : "")}";
                    var podTransferInput = new InputTransferListDto()
                    {
                        TransactionId = reqTid,
                        Size = 10,
                        Offset = 0
                    };
                    var podTransferUrl = contradictionOption.IssueDocForPasargadToPodConfig.EsbPodTransferListUrl.Trim();


                    var podTransferBody = podTransferInput.ToSafeJson();

                    logger.LogInformation($@"IssueDocForPasargadToPodContradiction TId: {item.TransactionId},
                         {Environment.NewLine}   Podbody: {podTransferBody} 
                         {Environment.NewLine}   ,PodUrl: {podTransferUrl}");

                    logger.LogInformation($@"IssueDocForPasargadToPodContradiction TId: {item.TransactionId}, starting podResponseInquiry");

                    var responseBody = await InquiryFromEsbApiAsync(podTransferUrl, acceptVersion, podTransferBody);
                    var podResultInquiry = responseBody.JsonDeserialize<ResultTransferListDto>();
                    logger.LogInformation($@"IssueDocForPasargadToPodContradiction TId: {item.TransactionId},
                            {Environment.NewLine} PodResponseInquiry result: {podResultInquiry.ToSafeJson()}");

                    logger.LogInformation("IssueDocForPasargadToPodContradiction podResponseInquiry end");



                    #endregion
                    #region check

                    var response = await EvaluateIssueDocForPasargadToPodContradiction(item, coreResultInquiry, podResultInquiry);

                    #endregion

                    if (response)
                    {
                        await SaveContext();
                        logger.LogInformation($@"transactionId: {item.TransactionId} | saved context");
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $@"transactionId: {item.TransactionId} | coreResponseInquiry result: {JsonConvert.SerializeObject(ex.Message)}");

                    var mappedItem = mapper.Map<TransactionDto>(transaction);
                    mappedItem.ErrorData = ex.Message;
                    result.Add(mappedItem);
                }
            }
            logger.LogInformation($@"end {typeof(TContradictionType).Name} transaction iquiry");

            return result;

        }

        #region private methods
        private string GetCoreStandardShamsiDate(DateTime date)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(date)}/{getValidDigit(pc.GetMonth(date))}/{getValidDigit(pc.GetDayOfMonth(date))}";

            string getValidDigit(int value) => value < 10 ? $"0{value}" : value.ToSafeJson();
        }

        private async Task<InquiaryFinalTrxStatus.Response> InquiryFromCoreAsync(string transactionId, DateTime fromDate, DateTime toDate)
        {
            HttpClient _httpClient;

            var acceptVersion = "2";
            var body = new InquiaryFinalTrxStatus.Request
            {
                TransactionId = transactionId,
                FromDate = GetCoreStandardShamsiDate(fromDate),
                ToDate = GetCoreStandardShamsiDate(toDate)
            };


            var bodyBytes = Encoding.UTF8.GetBytes(body.ToJson().Trim());
            var uri = new Uri(contradictionOption.InquiryCoreUrl);

            var headers = new Dictionary<string, string> {
                { "ApiKey", contradictionOption.ApiKey },
                { "Accept-Version", acceptVersion },
            };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 |
                                                   SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            logger.LogDebug($"provided request for sending to core. uri:{contradictionOption.InquiryCoreUrl} headers: {headers.ToSafeJson()} body: {body.ToSafeJson()}");

            using (_httpClient = new HttpClient())
            using (var httpRequest = CreateHttpRequest(headers, uri))
            {
                if (httpRequest.Method != HttpMethod.Get)
                {
                    var fileContents = bodyBytes;
                    var byteArrayContent = new ByteArrayContent(fileContents);
                    byteArrayContent.Headers.Add("Content-Type", "application/json");
                    httpRequest.Content = byteArrayContent;
                }

                var httpResponse = await _httpClient.SendAsync(httpRequest);
                var responseBody = await httpResponse.Content.ReadAsStringAsync();
                if (httpResponse.StatusCode != HttpStatusCode.OK)
                    throw new Exception($"Error in getting data from core. StatusCode: {httpResponse.StatusCode}, responseBody: {responseBody}.");

                var getResult = httpResponse.Headers.TryGetValues("IsFromNewPaya", out var header);
                var response = responseBody.JsonDeserialize<InquiaryFinalTrxStatus.Response>();
                response.IsNewPaya = getResult && header.FirstOrDefault().ToSafeBool();
                return response;
            }
        }
        private async Task<ResponseIpg> InquiryFromIpgAsync(string transactionId)
        {
            HttpClient _httpClient;
            var acceptVersion = "7";
            var body = new Request
            {
                TransactionId = transactionId
            };
            var bodyBytes = Encoding.UTF8.GetBytes(body.ToJson());
            var uri = new Uri(contradictionOption.InquiryCardTransferFromIpgUrl);

            var headers = new Dictionary<string, string> {
                { "ApiKey", contradictionOption.ApiKey },
                { "Accept-Version", acceptVersion },
            };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 |
                                                   SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            logger.LogDebug($"provided request for sending to IPG. uri:{contradictionOption.InquiryCardTransferFromIpgUrl} headers: {headers} body: {body.ToSafeJson()}");
            using (_httpClient = new HttpClient())
            using (var httpRequest = CreateHttpRequest(headers, uri))
            {
                var fileContents = bodyBytes;
                var byteArrayContent = new ByteArrayContent(fileContents);
                byteArrayContent.Headers.Add("Content-Type", "application/json");
                httpRequest.Content = byteArrayContent;

                var httpResponse = await _httpClient.SendAsync(httpRequest);
                var responseBody = await httpResponse.Content.ReadAsStringAsync();
                if (httpResponse.StatusCode != HttpStatusCode.OK)
                    throw new Exception($"Error in getting data from IPG. StatusCode: {httpResponse.StatusCode}, responseBody: {responseBody}.");
                return responseBody.JsonDeserialize<ResponseIpg>();
            }

        }
        public async Task<ResultHub> InquiryCardTransferFromEsbApiAsync(string transactionId, InputRequestHub inputRequest)
        {
            HttpClient _httpClient;
            var acceptVersion = "7";

            string trxId;
            var code = 'C' + contradictionOption.CardTransferConfig.CLientId;
            var guid = Guid.NewGuid().ToString().Replace("-", "");
            trxId = $"{code}-E{guid}-{("E" + code + guid).GetStringCheckSum()}";

            inputRequest.TransactionId = trxId;


            string body = inputRequest.ToJson().Trim();
            var bodyBytes = Encoding.UTF8.GetBytes(body);
            var uri = new Uri(contradictionOption.InquiryCardTransferFromEsbUrl);

            var headers = new Dictionary<string, string> {
                { "ApiKey", contradictionOption.ApiKey },
                { "Accept-Version", acceptVersion },
            };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 |
                                                   SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            logger.LogDebug($"provided request for sending to ESB. uri:{contradictionOption.InquiryCardTransferFromEsbUrl} headers: {headers.ToSafeJson()} body: {body.ToSafeJson()}");
            using (_httpClient = new HttpClient())
            using (var httpRequest = CreateHttpRequest(headers, uri))
            {
                if (httpRequest.Method != HttpMethod.Get)
                {
                    var fileContents = bodyBytes;
                    var byteArrayContent = new ByteArrayContent(fileContents);
                    byteArrayContent.Headers.Add("Content-Type", "application/json");
                    httpRequest.Content = byteArrayContent;
                }

                var httpResponse = await _httpClient.SendAsync(httpRequest);
                var responseBody = await httpResponse.Content.ReadAsStringAsync();
                if (httpResponse.StatusCode != HttpStatusCode.OK)
                    throw new Exception($"Error in getting data from core. StatusCode: {httpResponse.StatusCode}, responseBody: {responseBody}.");
                return responseBody.JsonDeserialize<ResultHub>();
            }
        }

        private static HttpRequestMessage CreateHttpRequest(Dictionary<string, string> headers, Uri uri)
        {
            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = uri
            };

            headers?.ToList().ForEach(a => { httpRequest.Headers.Add(a.Key, a.Value); });

            return httpRequest;
        }

        private async Task InsertTransactionFromCoreAsync(Transaction transaction, InquiaryFinalTrxStatus.Response coreInquiry)
        {
            //InsertTransactionFromCoreAsync
            //InsertTransactionFromThirdPartyAsync
            switch (typeof(TContradictionType).Name)
            {
                case nameof(PayaContradictionService):
                    await InsertPayaTransactionFromCoreAsync(transaction, coreInquiry);
                    break;
                case nameof(SatnaContradictionService):
                    await InsertSatnaTransactionFromCoreAsync(transaction, coreInquiry);
                    break;
                case nameof(IssueDocumentContradictionService):
                    await InsertIssueDocumentTransactionFromCoreAsync(transaction, coreInquiry);
                    break;
                case nameof(SiaghContradictionService):
                    await InsertSiaghTransactionFromCoreAsync(transaction, coreInquiry);
                    break;
                case nameof(LoanSettlementContradictionService):
                    await InsertLoanSettlementTransactionFromCoreAsync(transaction, coreInquiry);
                    break;
                //case nameof(IssueDocForPasargadToPodContradictionService):
                //    await EvaluateIssueDocForPasargadToPodContradiction(transaction, coreInquiry ,);
                //    break;
                default:
                    throw new Exception($"contradiction type not valid({typeof(TContradictionType).Name})");
            }
        }

        private async Task InsertCardTransferTransactionFromIpgAsync(Transaction transaction, ResponseIpg ipgInquiry, InputRequestIpg inputRequest)
        {
            logger.LogDebug($"InsertCardTransferTransactionFromIpgAsync. IPG: {transaction?.TransferCardTransactions?.Count.ToSafeJson()}, ipgInquiry: {ipgInquiry.ToSafeJson()}");

            TransactionKind transactionType = TransactionKind.PayOrder;
            if (contradictionOption.CardTransferConfig.Dmz.ModuleApiGetCardInfo.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "dmz"
                || contradictionOption.CardTransferConfig.Mz.ModuleApiGetCardInfo.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "mz")
                transactionType = TransactionKind.CardInformation;
            else if (contradictionOption.CardTransferConfig.Dmz.ModuleApiPayOrder.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "dmz"
                        || contradictionOption.CardTransferConfig.Mz.ModuleApiPayOrder.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "mz")
                transactionType = TransactionKind.PayOrder;
            else
            {
                logger.LogError($"for this transaction:{transaction.TransactionId} there is no ModuleApiId in ModuleApiPayOrder or ModuleApiGetCardInfo in config");
                throw new Exception($"transaction from ipg:{transaction.TransactionId},ModuleApiId:{transaction.ModuleApiId},no ModuleApiPayOrder or ModuleApiGetCardInfo in config");
            }

            var createdResponseBody = new
            {
                ipgInquiry.RsCode,
                ipgInquiry.Message,
                ResultData = ipgInquiry.ResultData?.FirstOrDefault().DestCardName.ToSafeString(),
                RefNumber = ipgInquiry.ResultData?.FirstOrDefault().ReferenceNumber.ToSafeString(),
                TransDate = ipgInquiry.ResultData?.FirstOrDefault().TransactionDate.ToSafeString(),
                SeqNumber = ipgInquiry.ResultData?.FirstOrDefault().SeqCounter.ToSafeString(),
                ipgInquiry.IsSuccess,
            };
            transaction.ResponseBody = createdResponseBody.ToJson();
            transaction.TransactionKindStep = transactionType.ToSafeString();
            //string privateKey = CardTransferContradictionHelper.GetPrivateKey("ESBPrivateKey", logger);
            var privateKey = contradictionOption.CardTransferConfig.PrivateKey;
            var cardInformationTransaction = new TransferCardTransaction
            {
                BaseDateTime = DateTime.Now,
                TransactionId = inputRequest.TransactionId,
                MerchantId = inputRequest.MerchantCode.ToString(),
                Amount = inputRequest.Amount,
                TerminalType = inputRequest.Terminal.ToString(),
                TermId = inputRequest.TerminalCode.ToString(),
                IsShaparak = false,
                TransactionType = transactionType,
                SpecialNumber = string.Empty,
                ClientIp = inputRequest.ClientIP,
                EncryptSourcePAN = CardTransferContradictionHelper.EncryptData(inputRequest.SourceCardNumber, privateKey, logger),
                EncryptDestinationPAN = CardTransferContradictionHelper.EncryptData(inputRequest.DestinationCardNumber, privateKey, logger),
                HashDestinationPAN = CardTransferContradictionHelper.HashSha256(inputRequest.DestinationCardNumber, logger),
                HashSourcePAN = CardTransferContradictionHelper.HashSha256(inputRequest.SourceCardNumber, logger),
                MaskDestinationPAN = CardTransferContradictionHelper.MaskData(inputRequest.DestinationCardNumber),
                MaskSourcePAN = CardTransferContradictionHelper.MaskData(inputRequest.SourceCardNumber),
                RegistrationDate = DateTime.Now,
                ApprovalCode = ipgInquiry.ResultData.FirstOrDefault().DestCardName.ToSafeString(),
                CardHolderName = ipgInquiry.ResultData.FirstOrDefault().ReferenceNumber.ToSafeString(),
                ReferenceNumber = ipgInquiry.ResultData.FirstOrDefault().ReferenceNumber.ToSafeString(),
                SeqNumber = ipgInquiry.ResultData.FirstOrDefault().SeqCounter,
                TransactionDate = DateTime.Parse(ipgInquiry.ResultData.FirstOrDefault().TransactionDate),
                AdditionalResponseData = "",
                SourceBin = inputRequest.SourceCardNumber.Substring(0, 6),
                RequestId = transaction.RequestId,
                EndPointAddress = contradictionOption.InquiryCardTransferFromIpgUrl
            };
            if (ipgInquiry.IsSuccess && ipgInquiry.ResultData.FirstOrDefault().State == IpgTransactionState.Success)
            {
                transaction.State = TransactionState.Success;
                cardInformationTransaction.IsSuccess = true;
                cardInformationTransaction.RsCode = 1;
                cardInformationTransaction.Message = "عمليات با موفقيت انجام شد";
                transactionsContext.TransferCardTransactions.Add(cardInformationTransaction);
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                await SaveContext();
            }
            else if (ipgInquiry.IsSuccess && ipgInquiry.ResultData.FirstOrDefault().State == IpgTransactionState.Unsuccess)
            {
                transaction.State = TransactionState.Failed;
                cardInformationTransaction.IsSuccess = false;
                cardInformationTransaction.RsCode = 0;
                cardInformationTransaction.Message = "ثبت خطا از طریق مغایرت گیری.";
                transactionsContext.TransferCardTransactions.Add(cardInformationTransaction);
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                await SaveContext();
            }

            else if (ipgInquiry.IsSuccess && ipgInquiry.ResultData.FirstOrDefault().State == IpgTransactionState.Reversed)
            {
                transaction.State = TransactionState.Reversed;
                cardInformationTransaction.IsSuccess = false;
                cardInformationTransaction.RsCode = 804;
                cardInformationTransaction.Message = string.Empty;
                transactionsContext.TransferCardTransactions.Add(cardInformationTransaction);
                await SaveContext();
                var reversedCardInformationTransaction = new TransferCardTransaction
                {
                    TransactionId = inputRequest.TransactionId,
                    MerchantId = inputRequest.MerchantCode.ToString(),
                    Amount = inputRequest.Amount,
                    TerminalType = inputRequest.Terminal.ToString(),
                    TermId = inputRequest.TerminalCode.ToString(),
                    IsShaparak = false,
                    TransactionType = transactionType,
                    SpecialNumber = string.Empty,
                    ClientIp = inputRequest.ClientIP,
                    EncryptSourcePAN = CardTransferContradictionHelper.EncryptData(inputRequest.SourceCardNumber, privateKey, logger),
                    EncryptDestinationPAN = CardTransferContradictionHelper.EncryptData(inputRequest.DestinationCardNumber, privateKey, logger),
                    HashDestinationPAN = CardTransferContradictionHelper.HashSha256(inputRequest.DestinationCardNumber, logger),
                    HashSourcePAN = CardTransferContradictionHelper.HashSha256(inputRequest.SourceCardNumber, logger),
                    MaskDestinationPAN = CardTransferContradictionHelper.MaskData(inputRequest.DestinationCardNumber),
                    MaskSourcePAN = CardTransferContradictionHelper.MaskData(inputRequest.SourceCardNumber),
                    RegistrationDate = DateTime.Now,
                    ApprovalCode = ipgInquiry.ResultData.FirstOrDefault().DestCardName.ToSafeString(),
                    CardHolderName = ipgInquiry.ResultData.FirstOrDefault().ReferenceNumber.ToSafeString(),
                    ReferenceNumber = ipgInquiry.ResultData.FirstOrDefault().ReferenceNumber.ToSafeString(),
                    SeqNumber = ipgInquiry.ResultData.FirstOrDefault().SeqCounter,
                    TransactionDate = DateTime.Parse(ipgInquiry.ResultData.FirstOrDefault().TransactionDate),
                    AdditionalResponseData = "",
                    Message = "عمليات با موفقيت انجام شد",
                    SourceBin = inputRequest.SourceCardNumber.Substring(0, 6),
                    RequestId = transaction.RequestId,
                    EndPointAddress = contradictionOption.InquiryCardTransferFromIpgUrl
                };
                reversedCardInformationTransaction.IsSuccess = true;
                transactionsContext.TransferCardTransactions.Add(reversedCardInformationTransaction);
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                await SaveContext();
            }
        }

        private async Task InsertCardTransferTransactionFromIpgAsync(Transaction transaction, ResponseIpg ipgInquiry, InputRequestHub inputRequest)
        {
            logger.LogDebug($"InsertCardTransferTransactionFromIpgAsync. IPG: {transaction?.TransferCardTransactions?.Count.ToSafeJson()}, ipgInquiry: {ipgInquiry.ToSafeJson()}");
            TransactionKind transactionType = TransactionKind.PayOrder;
            if (contradictionOption.CardTransferConfig.Dmz.ModuleApiGetCardInfo.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "dmz"
                || contradictionOption.CardTransferConfig.Mz.ModuleApiGetCardInfo.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "mz")
                transactionType = TransactionKind.CardInformation;
            else if (contradictionOption.CardTransferConfig.Dmz.ModuleApiPayOrder.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "dmz"
                        || contradictionOption.CardTransferConfig.Mz.ModuleApiPayOrder.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "mz")
                transactionType = TransactionKind.PayOrder;
            else
            {
                logger.LogError($"for this transaction:{transaction.TransactionId},ModuleApiId:{transaction.ModuleApiId} there is no ModuleApiId in ModuleApiPayOrder or ModuleApiGetCardInfo in config");
                throw new Exception($"transaction from ipg:{transaction.TransactionId},ModuleApiId:{transaction.ModuleApiId},no ModuleApiPayOrder or ModuleApiGetCardInfo in config");
            }

            var createdResponseBody = new
            {
                ipgInquiry.RsCode,
                ipgInquiry.Message,
                ResultData = ipgInquiry.ResultData?.FirstOrDefault().DestCardName.ToSafeString(),
                RefNumber = ipgInquiry.ResultData?.FirstOrDefault().ReferenceNumber.ToSafeString(),
                TransDate = ipgInquiry.ResultData?.FirstOrDefault().TransactionDate.ToSafeString(),
                SeqNumber = ipgInquiry.ResultData?.FirstOrDefault().SeqCounter.ToSafeString(),
                ipgInquiry.IsSuccess,
            };
            transaction.ResponseBody = createdResponseBody.ToJson();
            transaction.TransactionKindStep = transactionType.ToSafeString();
            //string privateKey = CardTransferContradictionHelper.GetPrivateKey("ESBPrivateKey", logger);
            var privateKey = contradictionOption.CardTransferConfig.PrivateKey;

            TransferCardTransaction cardInformationTransaction = new TransferCardTransaction();

            cardInformationTransaction = new TransferCardTransaction
            {
                BaseDateTime = DateTime.Now,
                TransactionId = inputRequest.TransactionId,
                MerchantId = inputRequest.AcceptorCode.ToString(),
                Amount = inputRequest.Amount,
                TerminalType = inputRequest.TerminalType.ToString(),
                TermId = inputRequest.TerminalNumber.ToString(),
                IsShaparak = false,
                TransactionType = transactionType,
                SpecialNumber = string.Empty,
                ClientIp = inputRequest.SourceAddress.ToSafeString(),
                EncryptSourcePAN = CardTransferContradictionHelper.EncryptData(inputRequest.SourcePAN, privateKey, logger),
                EncryptDestinationPAN = CardTransferContradictionHelper.EncryptData(inputRequest.DestinationPAN, privateKey, logger),
                HashDestinationPAN = CardTransferContradictionHelper.HashSha256(inputRequest.DestinationPAN, logger),
                HashSourcePAN = CardTransferContradictionHelper.HashSha256(inputRequest.SourcePAN, logger),
                MaskDestinationPAN = CardTransferContradictionHelper.MaskData(inputRequest.DestinationPAN),
                MaskSourcePAN = CardTransferContradictionHelper.MaskData(inputRequest.SourcePAN),
                RegistrationDate = DateTime.Now,
                ApprovalCode = ipgInquiry.ResultData?.FirstOrDefault().DestCardName.ToSafeString(),
                CardHolderName = ipgInquiry.ResultData?.FirstOrDefault().ReferenceNumber.ToSafeString(),
                ReferenceNumber = ipgInquiry.ResultData?.FirstOrDefault().ReferenceNumber.ToSafeString(),
                SeqNumber = ipgInquiry.ResultData == null ? 0 : ipgInquiry.ResultData.FirstOrDefault().SeqCounter,
                TransactionDate = ipgInquiry.ResultData == null ? DateTime.MinValue : DateTime.Parse(ipgInquiry.ResultData.FirstOrDefault().TransactionDate),
                AdditionalResponseData = "",
                SourceBin = inputRequest.SourcePAN.Substring(0, 6),
                RequestId = transaction.RequestId,
                EndPointAddress = contradictionOption.InquiryCardTransferFromIpgUrl
            };

            if (ipgInquiry.IsSuccess && ipgInquiry.ResultData.FirstOrDefault().State == IpgTransactionState.Success)
            {
                transaction.State = TransactionState.Success;
                cardInformationTransaction.IsSuccess = true;
                cardInformationTransaction.RsCode = 1;
                cardInformationTransaction.Message = "عمليات با موفقيت انجام شد";
                transactionsContext.TransferCardTransactions.Add(cardInformationTransaction);
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                await SaveContext();
            }
            else if (ipgInquiry.IsSuccess && ipgInquiry.ResultData.FirstOrDefault().State == IpgTransactionState.Unsuccess)
            {
                transaction.State = TransactionState.Failed;
                cardInformationTransaction.IsSuccess = false;
                cardInformationTransaction.RsCode = 0;
                cardInformationTransaction.Message = "ثبت خطا از طریق مغایرت گیری.";
                transactionsContext.TransferCardTransactions.Add(cardInformationTransaction);
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                await SaveContext();
            }

            else if (ipgInquiry.IsSuccess && ipgInquiry.ResultData.FirstOrDefault().State == IpgTransactionState.Reversed)
            {
                transaction.State = TransactionState.Reversed;
                cardInformationTransaction.IsSuccess = false;
                cardInformationTransaction.RsCode = 804;
                cardInformationTransaction.Message = string.Empty;
                transactionsContext.TransferCardTransactions.Add(cardInformationTransaction);
                await SaveContext();
                var reversedCardInformationTransaction = new TransferCardTransaction
                {
                    TransactionId = inputRequest.TransactionId,
                    MerchantId = inputRequest.AcceptorCode.ToString(),
                    Amount = inputRequest.Amount,
                    TerminalType = inputRequest.TerminalType.ToString(),
                    TermId = inputRequest.TerminalNumber.ToString(),
                    IsShaparak = false,
                    TransactionType = ipgInquiry.ResultData.FirstOrDefault().TransKind == "CardInformation" ? TransactionKind.CardInformationReverse : TransactionKind.PayOrderReverse,
                    SpecialNumber = string.Empty,
                    ClientIp = "",
                    EncryptSourcePAN = CardTransferContradictionHelper.EncryptData(inputRequest.SourcePAN, privateKey, logger),
                    EncryptDestinationPAN = CardTransferContradictionHelper.EncryptData(inputRequest.DestinationPAN, privateKey, logger),
                    HashDestinationPAN = CardTransferContradictionHelper.HashSha256(inputRequest.DestinationPAN, logger),
                    HashSourcePAN = CardTransferContradictionHelper.HashSha256(inputRequest.SourcePAN, logger),
                    MaskDestinationPAN = CardTransferContradictionHelper.MaskData(inputRequest.DestinationPAN),
                    MaskSourcePAN = CardTransferContradictionHelper.MaskData(inputRequest.SourcePAN),
                    RegistrationDate = DateTime.Now, //dispatcherMessage.RequestResponse.RequestDateTime ???
                    ApprovalCode = ipgInquiry.ResultData.FirstOrDefault().DestCardName.ToSafeString(),
                    CardHolderName = ipgInquiry.ResultData.FirstOrDefault().ReferenceNumber.ToSafeString(),
                    ReferenceNumber = ipgInquiry.ResultData.FirstOrDefault().ReferenceNumber.ToSafeString(),
                    SeqNumber = ipgInquiry.ResultData.FirstOrDefault().SeqCounter,
                    TransactionDate = DateTime.Parse(ipgInquiry.ResultData.FirstOrDefault().TransactionDate),
                    AdditionalResponseData = "",
                    Message = "عمليات با موفقيت انجام شد",
                    SourceBin = inputRequest.SourcePAN.Substring(0, 6),
                    RequestId = transaction.RequestId,
                    EndPointAddress = contradictionOption.InquiryCardTransferFromIpgUrl
                };
                reversedCardInformationTransaction.IsSuccess = true;
                transactionsContext.TransferCardTransactions.Add(reversedCardInformationTransaction);
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                await SaveContext();
            }
            else
            {
                transaction.State = TransactionState.Failed;
                cardInformationTransaction.IsSuccess = false;
                cardInformationTransaction.RsCode = 0;
                cardInformationTransaction.Message = "ثبت خطا از طریق مغایرت گیری در  IPG   موردی یافت نشد.";
                transactionsContext.TransferCardTransactions.Add(cardInformationTransaction);
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                await SaveContext();
            }
        }

        private async Task InsertCardTransferTransactionFromEsbHubAsync(Transaction transaction, ResultHub esbHubInquiry, InputRequestHub inputRequest)
        {
            logger.LogDebug($"InsertCardTransferTransactionFromEsbHubAsync. ESBHUB: {transaction?.TransferCardTransactions?.Count.ToSafeJson()}, ipgInquiry: {esbHubInquiry.ToSafeJson()}");
            var createdResponseBody = new
            {
                esbHubInquiry.RsCode,
                esbHubInquiry.Message,
                ResultData = esbHubInquiry.ToJson(),
                RefNumber = esbHubInquiry.ResultData?.ReferenceNumber.ToSafeString(),
                TransDate = transaction.InsertDate,
                esbHubInquiry.ResultData?.SeqNumber,
                esbHubInquiry.IsSuccess,
            };
            transaction.ResponseBody = createdResponseBody.ToJson();

            TransactionKind transactionType = TransactionKind.PayOrder;


            if (contradictionOption.CardTransferConfig.Dmz.ModuleApiGetCardInfo.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "dmz"
                || contradictionOption.CardTransferConfig.Mz.ModuleApiGetCardInfo.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "mz")
                transactionType = TransactionKind.CardInformation;
            else if (contradictionOption.CardTransferConfig.Dmz.ModuleApiPayOrder.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "dmz"
                || contradictionOption.CardTransferConfig.Mz.ModuleApiPayOrder.Contains(transaction.ModuleApiId.GetValueOrDefault(0)) && transaction.EsbRequestZone.ToLower() == "mz")
                transactionType = TransactionKind.PayOrder;
            else
            {
                logger.LogError($"for this transaction:{transaction.TransactionId} there is no ModuleApiId in ModuleApiPayOrder or ModuleApiGetCardInfo in config");
                throw new Exception($"transaction from Hub :{transaction.TransactionId},,ModuleApiId:{transaction.ModuleApiId} no ModuleApiPayOrder or ModuleApiGetCardInfo in config");
            }

            //string privateKey = CardTransferContradictionHelper.GetPrivateKey("ESBPrivateKey", logger);
            var privateKey = contradictionOption.CardTransferConfig.PrivateKey;

            var cardInformationTransaction = new TransferCardTransaction
            {
                BaseDateTime = DateTime.Now,
                TransactionId = transaction.TransactionId,
                MerchantId = inputRequest.AcceptorCode.ToString(),
                Amount = inputRequest.Amount,
                TerminalType = inputRequest.TerminalType.ToString(),
                TermId = inputRequest.TerminalNumber.ToString(),
                IsShaparak = true,
                TransactionType = transactionType,
                SpecialNumber = inputRequest.SpecialNumber,
                ClientIp = inputRequest.SourceAddress,

                EncryptDestinationPAN = CardTransferContradictionHelper.EncryptData(inputRequest.DestinationPAN, privateKey, logger),
                HashDestinationPAN = CardTransferContradictionHelper.HashSha256(inputRequest.DestinationPAN, logger),

                MaskDestinationPAN = CardTransferContradictionHelper.MaskData(inputRequest.DestinationPAN.ToSafeString()),

                RegistrationDate = DateTime.Now,
                ApprovalCode = esbHubInquiry.ResultData?.ApprovalCode,
                CardHolderName = esbHubInquiry.ResultData?.CardHolderName,
                ReferenceNumber = esbHubInquiry.ResultData?.ReferenceNumber,
                SeqNumber = (esbHubInquiry.ResultData?.SeqNumber).ToSafeInt(),
                TransactionDate = transaction.InsertDate,

                AdditionalResponseData = "",
                SourceBin = string.Empty,
                RequestId = transaction.RequestId,
                EndPointAddress = contradictionOption.InquiryCardTransferFromIpgUrl
            };
            transactionsContext.Entry(transaction).State = EntityState.Modified;
            transaction.State = TransactionState.Failed;
            cardInformationTransaction.IsSuccess = false;
            cardInformationTransaction.RsCode = esbHubInquiry.RsCode;
            cardInformationTransaction.Message = esbHubInquiry.Message;
            transactionsContext.TransferCardTransactions.Add(cardInformationTransaction);
            await SaveContext();
        }

        private async Task InsertPayaTransactionFromCoreAsync(Transaction transaction, InquiaryFinalTrxStatus.Response coreInquiry)
        {
            logger.LogDebug($"InsertPayaTransactionFromCoreAsync. PayaCount: {transaction?.PayaTransactions?.Count.ToSafeJson()}, coreInquiry: {coreInquiry.ToSafeJson()}");
            if (!coreInquiry.IsSuccess || coreInquiry?.ResultData?.Result == null)
                throw new Exception($"Provided paya data from inquiry not valid for doing db operations. TransactionId: {transaction.TransactionId}.");

            if (coreInquiry?.ResultData?.Result?.RsCode == 1122 && transaction.UpdatedDateTime.HasValue && transaction.UpdatedDateTime < DateTime.Now.AddMinutes(-contradictionOption.PayaConfig.SkipNotFoundTrx))
            {
                logger.LogDebug("Set trx to failed. RsCode: 1122");
                transaction.State = TransactionState.Failed;
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                transaction.ResponseBody = new
                {
                    IsSuccess = false,
                    Message = "خطا در پردازش تراکنش در سیستم بانکی",
                    RsCode = 0,
                }.ToJson();

                var payaObject = transaction.PayaTransactions.FirstOrDefault();

                string codeMelli = string.Empty;

                if (payaObject == null)
                {
                    logger.LogDebug($"paya transaction not inserted yet");

                    codeMelli = GetNationalCodeFromTransactionRequestBody(transaction.RequestBody);
                    logger.LogDebug($"national code from main trans is: {codeMelli}");

                    for (var i = 0; i < 96; i++)
                    {
                        var payas = transactionsContext.PayaTransactions
                            .Include(a => a.Transaction)
                            .Where(a => a.IsSuccess == true &&
                        a.InsertDate < DateTime.Now.AddHours(-i)
                        && a.InsertDate > DateTime.Now.AddHours(-(i + 1)))
                            .ToList();

                        var tempPaya = payas.OrderByDescending(a => a.InsertDate)
                            .FirstOrDefault(a => a.Transaction.ClientId == transaction.ClientId &&
                            transaction.EsbRequestZone == a.Transaction.EsbRequestZone);

                        if (tempPaya != null)
                        {
                            payaObject = tempPaya;
                            if (payaObject.MetaData != null)
                                break;
                        }
                    }

                    if (payaObject == null)
                        throw new Exception("latest paya transaction not found");
                }
                else
                    codeMelli = payaObject.NationalCode;
                bool? autoVerifi = GetAutoVerifyFromTransactionRequestBody(transaction.RequestBody);
                var payaTransactionObject = new PayaTransaction
                {
                    TransactionId = transaction.TransactionId,
                    RsCode = 805,
                    InsertDate = DateTime.Now,
                    BaseDateTime = transaction.InsertDate,
                    CreateDateTime = DateTime.Now,
                    MetaData = payaObject.MetaData,

                    Status = 1,
                    ActivationDateTime = null,
                    Description = string.Empty,
                    Error = "مغایرت گیری توسط داشبورد پایا جدید",
                    ErrorCode = string.Empty,
                    IsAutoVerify = autoVerifi == null ? true : autoVerifi.ToSafeBool(),
                    IsDirectVerify = false,
                    Message = "مغایرت گیری توسط داشبورد پایا جدید",
                    ShaparakTrackingNumber = null,

                    FlowIndex = payaObject.FlowIndex,
                    RequestZone = null,
                    DestinationZone = payaObject.DestinationZone,

                    RequestId = transaction.RequestId,
                    IsSuccess = false,
                    TransferMoneyBillNumber = null,
                    NationalCode = codeMelli,
                    AccountType = null,
                    CustomerNumber = null,
                    TransactionType = TransactionKind.Paya,
                    DestAccount = string.Empty,
                    DepositIBAN = string.Empty,
                    SpecialNumber = null,

                    EndToEndId = string.Empty,
                    ShaparakReferenceNumber = null,
                    Amount = string.Empty,
                    SourceDepositNumber = string.Empty,
                    DestinationIBAN = string.Empty,
                    TransactionCode = string.Empty,
                    FullName = string.Empty,
                    Branch = string.Empty,
                    EndPointAddress = payaObject.EndPointAddress,
                    IsNewPaya = true
                };

                logger.LogDebug($"provided paya transaction is: {payaTransactionObject.ToSafeJson()}");

                transactionsContext.PayaTransactions.Add(payaTransactionObject);

                return;
            }
            else if (coreInquiry?.ResultData?.Result?.RsCode == 1122 && (transaction.UpdatedDateTime == null || transaction.UpdatedDateTime >= DateTime.Now.AddMinutes(-contradictionOption.PayaConfig.SkipNotFoundTrx)))
            {
                logger.LogWarning($"SkipNotFoundTrx time not passed or  UpdatedDateTime is null:{transaction.UpdatedDateTime.ToSafeString()}");
                return;
            }

            logger.LogDebug($"transaction find in Core or ach.IsNewPaya:{coreInquiry.IsNewPaya.ToSafeBool()}");

            var paya = transaction.PayaTransactions.FirstOrDefault();

            string nationalCode = string.Empty;
            if (paya == null)
            {
                logger.LogDebug($"paya transaction not inserted yet");

                nationalCode = GetNationalCodeFromTransactionRequestBody(transaction.RequestBody);
                logger.LogDebug($"national code from main trans is: {nationalCode}");

                for (var i = 0; i < 96; i++)
                {
                    var payas = transactionsContext.PayaTransactions
                        .Include(a => a.Transaction)
                        .Where(a => a.IsSuccess == true &&
                    a.InsertDate < DateTime.Now.AddHours(-i)
                    && a.InsertDate > DateTime.Now.AddHours(-(i + 1)))
                        .ToList();

                    var tempPaya = payas.OrderByDescending(a => a.InsertDate)
                        .FirstOrDefault(a => a.Transaction.ClientId == transaction.ClientId &&
                        transaction.EsbRequestZone == a.Transaction.EsbRequestZone);

                    if (tempPaya != null)
                    {
                        paya = tempPaya;
                        if (paya.MetaData != null)
                            break;
                    }
                }

                if (paya == null)
                    throw new Exception("latest paya transaction not found");
            }
            else
                nationalCode = paya.NationalCode;

            bool? autoVerify = GetAutoVerifyFromTransactionRequestBody(transaction.RequestBody);
            var payaTransaction = new PayaTransaction
            {
                TransactionId = transaction.TransactionId,
                RsCode = 1,
                InsertDate = DateTime.Now,
                BaseDateTime = transaction.InsertDate,
                CreateDateTime = coreInquiry.ResultData.TransactionDate == null ? DateTime.Now : DateTime.Parse(coreInquiry.ResultData.TransactionDate),
                MetaData = paya.MetaData,

                Status = 1,
                ActivationDateTime = null,
                Description = coreInquiry.ResultData.Result.PayaResult.SourceComment,
                Error = coreInquiry.IsNewPaya.ToSafeBool() ? $"مغایرت گیری توسط داشبورد پایا جدید" : $"مغایرت گیری توسط داشبورد",
                ErrorCode = coreInquiry.IsNewPaya.ToSafeBool() ? "1" : "ACH_01",
                IsAutoVerify = autoVerify == null ? true : autoVerify.ToSafeBool(),
                IsDirectVerify = false,
                Message = coreInquiry.ToJson(),
                ShaparakTrackingNumber = null,

                FlowIndex = paya.FlowIndex,
                RequestZone = null,
                DestinationZone = paya.DestinationZone,

                RequestId = transaction.RequestId,
                IsSuccess = true,
                TransferMoneyBillNumber = null,
                NationalCode = nationalCode,
                AccountType = null,
                CustomerNumber = null,
                TransactionType = TransactionKind.Paya,
                DestAccount = coreInquiry.ResultData.Result.PayaResult.DestinationIban,
                DepositIBAN = coreInquiry.ResultData.Result.PayaResult.SourceDepositNumber,
                SpecialNumber = null,

                EndToEndId = coreInquiry.ResultData.Result.PayaResult.RefrenceNumber,
                ShaparakReferenceNumber = null,
                Amount = coreInquiry.ResultData.Result.PayaResult.Amount,
                SourceDepositNumber = coreInquiry.ResultData.Result.PayaResult.SourceDepositNumber,
                DestinationIBAN = coreInquiry.ResultData.Result.PayaResult.DestinationIban,
                TransactionCode = coreInquiry.ResultData.Result.PayaResult.TransactionNumber,
                FullName = coreInquiry.ResultData.Result.PayaResult.AccountName,
                Branch = coreInquiry.ResultData.Result.PayaResult.BranchCode,
                EndPointAddress = paya.EndPointAddress,
                IsNewPaya = coreInquiry.IsNewPaya
            };

            logger.LogDebug($"provided paya transaction is: {payaTransaction.ToSafeJson()}");

            transactionsContext.PayaTransactions.Add(payaTransaction);


            if (coreInquiry?.ResultData?.Result?.PayaResult?.State?.ToLower() == "registered")
            {
                transaction.State = TransactionState.Success;
                if (payaTransaction.IsAutoVerify)
                {
                    await SetNotificationAsync(transaction, coreInquiry);
                    logger.LogDebug($"NotifInserted in InsertPayaTransactionFromCoreAsync. state: {coreInquiry?.ResultData?.Result?.PayaResult?.State?.ToLower()}");

                }
                else
                    logger.LogDebug($"NotifNotInserted.IsAutoVerify value is :{autoVerify}");

            }
            else
                transaction.State = TransactionState.Verified;

            transaction.ResponseBody = new
            {
                IsSuccess = true,
                Message = "عمليات با موفقيت انجام شد",
                RsCode = 1,
                payaTransaction.Amount,
                RecieverFullNam = payaTransaction.FullName,
                DestinationIban = payaTransaction.DestinationIBAN,
                payaTransaction.Description,
                TransactionDate = coreInquiry.ResultData.Result.PayaResult.TransactionDateTime,
                transaction.TransactionId,
                payaTransaction.EndToEndId,
                payaTransaction.TransactionCode
            }.ToJson();
            transactionsContext.Entry(transaction).State = EntityState.Modified;

        }

        private async Task InsertSatnaTransactionFromCoreAsync(Transaction transaction, InquiaryFinalTrxStatus.Response coreInquiry)
        {
            logger.LogDebug($"InsertSatnaTransactionFromCoreAsync. SatnaCount: {transaction?.SatnaTransactions?.Count.ToSafeJson()}, coreInquiry: {coreInquiry.ToSafeJson()}");
            if (!coreInquiry.IsSuccess || coreInquiry?.ResultData?.Result == null)
                throw new Exception($"Provided satna data from inquiry not valid for doing db operations. TransactionId: {transaction.TransactionId}.");

            if (coreInquiry?.ResultData?.Result?.RsCode == 1122)
            {
                logger.LogDebug("Set trx to failed. RsCode: 1122");
                transaction.State = TransactionState.Failed;
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                transaction.ResponseBody = new
                {
                    IsSuccess = false,
                    Message = "خطا در پردازش تراکنش در سیستم بانکی",
                    RsCode = 0,
                }.ToJson();
                return;
            }

            logger.LogDebug($"transaction find in Core");

            var satna = transaction.SatnaTransactions.FirstOrDefault();

            string nationalCode = string.Empty;
            if (satna == null)
            {
                logger.LogDebug($"satna transaction not inserted yet");

                nationalCode = GetNationalCodeFromTransactionRequestBody(transaction.RequestBody);
                logger.LogDebug($"national code from main trans is:{nationalCode}");


                for (var i = 0; i < 96; i++)
                {
                    var satnas = transactionsContext.SatnaTransactions
                        .Include(a => a.Transaction)
                        .Where(a => a.IsSuccess == true &&
                    a.InsertDate < DateTime.Now.AddHours(-i)
                    && a.InsertDate > DateTime.Now.AddHours(-(i + 1)))
                        .ToList();

                    var tempSatna = satnas.OrderByDescending(a => a.InsertDate)
                        .FirstOrDefault(a => a.Transaction.ClientId == transaction.ClientId &&
                        transaction.EsbRequestZone == a.Transaction.EsbRequestZone);

                    if (tempSatna != null)
                    {
                        satna = tempSatna;
                        if (satna.MetaData != null)
                            break;
                    }
                }

                if (satna == null)
                    throw new Exception("latest paya verified transaction not found");
            }
            else
                nationalCode = satna.NationalCode;

            var satnaTransaction = new SatnaTransaction
            {
                TransactionId = transaction.TransactionId,
                RsCode = coreInquiry.RsCode,
                InsertDate = DateTime.Now,
                BaseDateTime = transaction.InsertDate,
                CreateDateTime = coreInquiry.ResultData.TransactionDate == null ? DateTime.Now : DateTime.Parse(coreInquiry.ResultData.TransactionDate),
                MetaData = satna.MetaData,
                Date = null,

                ErrorCode = "SATNA_01",
                IsAutoVerify = true,
                IsDirectVerify = false,
                Message = coreInquiry.ResultData?.Result?.SatnaResult?.ToSafeJson(),
                ActivationDateTime = null,
                UserReferenceNumber = coreInquiry.ResultData.Result.SatnaResult.UserReferenceNumber,

                IsSuccess = true,
                NationalCode = nationalCode,
                AccountType = null,
                CustomerNumber = null,
                TransactionType = TransactionKind.Satna,
                FlowIndex = satna.FlowIndex,
                RequestId = transaction.RequestId,
                RequestZone = null,
                DestinationZone = satna.DestinationZone,
                DepositIBAN = null,
                SpecialNumber = null,
                Branch = satna.Branch,

                Amount = coreInquiry.ResultData.Result.SatnaResult.Amount,
                SourceDepositNumber = coreInquiry.ResultData.Result.SatnaResult.SourceIban,
                DestAccount = coreInquiry.ResultData.Result.SatnaResult.RecieverDepositNumber,
                DestinationIBAN = coreInquiry.ResultData.Result.SatnaResult.RecieverDepositNumber,
                TransactionCode = coreInquiry.ResultData.Result.SatnaResult.TransactionNumber,
                FullName = $"{coreInquiry.ResultData.Result.SatnaResult.RecieverName} {coreInquiry.ResultData.Result.SatnaResult.RecieverLastName}",
                EndPointAddress = satna.EndPointAddress,

            };

            logger.LogDebug($"provided stana transaction is: {satnaTransaction.ToSafeJson()}");

            transactionsContext.SatnaTransactions.Add(satnaTransaction);
            if (coreInquiry?.ResultData?.Result?.SatnaResult?.StatusCode?.ToLower() == "registered_in_branch")
            {
                transaction.State = TransactionState.Success;
                await SetNotificationAsync(transaction, coreInquiry);
                logger.LogDebug($"NotifInserted in InsertSatnaTransactionFromCoreAsync. state: {coreInquiry?.ResultData?.Result?.SatnaResult?.StatusCode?.ToLower()}");
            }
            else
                transaction.State = TransactionState.Verified;

            transaction.ResponseBody = new
            {
                IsSuccess = true,
                Message = "عمليات با موفقيت انجام شد",
                RsCode = 1,
                satnaTransaction.Amount,
                RecieverName = satnaTransaction.FullName,
                RecieverLastName = satnaTransaction.FullName,
                DestinationDepNum = satnaTransaction.DestAccount,
                satnaTransaction.UserReferenceNumber,
                TransactionDate = (string.IsNullOrEmpty(coreInquiry.ResultData.Result.SatnaResult.CreationDate) || string.IsNullOrEmpty(coreInquiry.ResultData.Result.SatnaResult.CreationTime)) ? PersianDateTimeHelper.Now.ToString("yyyy/MM/dd HH:mm:ss") : (coreInquiry.ResultData.Result.SatnaResult.CreationDate + " " + coreInquiry.ResultData.Result.SatnaResult.CreationTime),
                transaction.TransactionId,
                satnaTransaction.TransactionCode
            }.ToJson();

            transactionsContext.Entry(transaction).State = EntityState.Modified;
        }

        private async Task<string> InquiryFromEsbApiAsync(string url, string acceptVersion, string body)
        {
            HttpClient httpClient;
            string responseBody = string.Empty;

            try
            {
                var bodyBytes = Encoding.UTF8.GetBytes(body);
                var uri = new Uri(url);

                var headers = new Dictionary<string, string>
                {
                    { "ApiKey", contradictionOption.ApiKey },
                    { "Accept-Version", acceptVersion }
                };

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                logger.LogDebug($"provided request for sending to ESB. uri:{url} headers: {headers.ToSafeJson()} body: {body}");

                using (httpClient = new HttpClient())
                using (var httpRequest = CreateHttpRequest(headers, uri))
                {
                    var fileContents = bodyBytes;
                    var byteArrayContent = new ByteArrayContent(fileContents);
                    byteArrayContent.Headers.Add("Content-Type", "application/json");
                    httpRequest.Content = byteArrayContent;

                    var httpResponse = await httpClient.SendAsync(httpRequest);
                    responseBody = await httpResponse.Content.ReadAsStringAsync();

                    if (httpResponse.StatusCode != HttpStatusCode.OK)
                        logger.LogDebug($"Response statusCode is {httpResponse.StatusCode}, Esb {url}");
                }
            }
            catch (Exception exception)
            {
                logger.LogError($"Exception response Esb {url}. ExceptionMessage: {exception.Message}, InnerException: {exception.InnerException}");
            }

            return responseBody;
        }

        private async Task<bool> EvaluateIssueDocForPasargadToPodContradiction(Transaction transaction, ResultInquiryLightDocDto coreInquiry, ResultTransferListDto podInquiry)
        {
            logger.LogInformation($"EvaluateIssueDocForPasargadToPodContradiction => transaction: {transaction?.IssueTransactions?.Count.ToSafeJson()} count | coreInquiry:{coreInquiry.ToSafeJson()} | podInquiry: {podInquiry.ToSafeJson()}");

            if (transaction == null)
                throw new Exception($"EvaluateIssueDocForPasargadToPodContradiction => transaction is null , Can't Continue!");

            if (coreInquiry == null || !coreInquiry.IsSuccess || coreInquiry?.ResultData == null)
            {
                logger.LogInformation($"EvaluateIssueDocForPasargadToPodContradiction => Response Of Issue data from coreResponseInquiry is null or not valid for doing db operations.Can't Continue this Tr." +
                    $"{Environment.NewLine} TransactionId: {transaction.TransactionId} {Environment.NewLine} coreInquiry: {coreInquiry.ToSafeJson().ToSafeString()}");

                throw new Exception($"EvaluateIssueDocForPasargadToPodContradiction => Response Of Issue data from coreResponseInquiry is null or not valid for doing db operations.Can't Continue this Tr." +
                    $"{Environment.NewLine} TransactionId: {transaction.TransactionId} {Environment.NewLine} coreInquiry: {coreInquiry.ToSafeJson().ToSafeString()}");
            }

            if (podInquiry.ResultData == null)//.TransferTransaction?.FirstOrDefault()
            {
                logger.LogInformation($"EvaluateIssueDocForPasargadToPodContradiction => Response Of Pod data from esbResultInquiry is null and not valid for doing db operation.Can't Continue this Tr." +
                    $"{Environment.NewLine} TransactionId: {transaction.TransactionId}  {Environment.NewLine}  podInquiry : {podInquiry.ToSafeJson()}");

                throw new Exception($"EvaluateIssueDocForPasargadToPodContradiction => Response Of Pod data from esbResultInquiry is null and not valid for doing db operation.Can't Continue this Tr." +
                    $"{Environment.NewLine} TransactionId: {transaction.TransactionId}  {Environment.NewLine}  podInquiry : {podInquiry.ToSafeJson()}");
            }


            var isInserted = false;
            var resultTransferTransaction = podInquiry.ResultData?.TransferTransaction?.FirstOrDefault();


            var issueDocModel = new InquiaryFinalTrxStatus.Response()
            {
                IsSuccess = coreInquiry.IsSuccess,
                Message = coreInquiry.Message,
                RsCode = coreInquiry.RsCode,
                ResultData = new InquiaryFinalTrxStatus.ResultData()
            };
            issueDocModel.ResultData.TransactionCode = coreInquiry.ResultData.Result[0].TransactionCode;
            issueDocModel.ResultData.ErrorMessege = coreInquiry.ToSafeJson();
            issueDocModel.ResultData.Result = new InquiaryFinalTrxStatus.Result
            {
                RsCode = coreInquiry.RsCode
            };


            var certainIssueDoc = await CertainEvaluateIssueDoc(coreInquiry);
            var certainPodTransferMoney = await CertainEvaluatePodTransferMoney(podInquiry, resultTransferTransaction);


            if (certainIssueDoc == null || certainPodTransferMoney == null)
            {
                logger.LogInformation($"EvaluateIssueDocForPasargadToPodContradiction: PAY ATTENTION !!: CertainIssueDocAnswer: {certainIssueDoc} ,CertainPodTransferMoneyAnswer: {certainPodTransferMoney}");
                isInserted = false;
            }

            if (certainIssueDoc == false && certainPodTransferMoney == false)
            {

                logger.LogInformation("EvaluateIssueDocForPasargadToPodContradiction :IssueDoc is false and PodTransfer is false ");
                var issueRes = InsertIssueDocumentTransactionFromCoreAsync(transaction, issueDocModel, true);
                var trRes = await UpdateToUnSuccessTransaction(transaction);

                if (issueRes.IsCompletedSuccessfully && trRes)
                    isInserted = true;

            }

            if (certainIssueDoc == false && certainPodTransferMoney == true)
            {
                logger.LogError("EvaluateIssueDocForPasargadToPodContradiction : It is a horrer bug when step 1(IssueDoc) was UnSuccess and Then step2(PodTransferMoney) was Success!! ");
                isInserted = false;

            }

            if (certainIssueDoc == true && certainPodTransferMoney == true)
            {

                logger.LogInformation("EvaluateIssueDocForPasargadToPodContradiction: IssueDoc = Ok , PodTransferMoney= Ok");

                var issueRes = InsertIssueDocumentTransactionFromCoreAsync(transaction, issueDocModel, true);
                var podRes = await InsertPodPayaTransferFromEsbAsync(transaction, podInquiry, true);
                var trRes = await UpdateToSuccessTransaction(transaction, coreInquiry.ResultData.Result[0].TransactionCode);
                if (issueRes.IsCompletedSuccessfully && trRes && podRes)
                    isInserted = true;

            }

            if (certainIssueDoc == true && certainPodTransferMoney == false)
            {
                logger.LogInformation("EvaluateIssueDocForPasargadToPodContradiction: IssueDoc = Ok , PodTransferMoney= Not Ok");

                var podRes = await InsertPodPayaTransferFromEsbAsync(transaction, podInquiry, true);//ناموفق
                                                                                                    //ریورس IssueDoc
                var trRes = await UpdateToReverseTransaction(transaction, coreInquiry.ResultData.Result[0].TransactionCode);

                var revJobInfoRes = await InsertReverseJobInfos(transaction);

                if (podRes && trRes && revJobInfoRes)
                    isInserted = true;
            }


            return isInserted;
        }

        private async Task<bool?> CertainEvaluatePodTransferMoney(ResultTransferListDto resultTransferList, ResultTransferListTransactionDto resultTransferTransaction)
        {
            bool? isCertainSuccess = null;
            logger.LogInformation($"CertainEvaluatePodTransferMoney Start:ResultTransferListDto=> {resultTransferList.ToSafeJson()} ");

            if (contradictionOption.IssueDocForPasargadToPodConfig.PodTransferMoneySuccessCode.Contains(resultTransferList.RsCode) && resultTransferTransaction?.Status.ToUpper() == contradictionOption.IssueDocForPasargadToPodConfig.TransferListDoneStatus)
                isCertainSuccess = true;
            else if (contradictionOption.IssueDocForPasargadToPodConfig.PodTransferMoneyUnSuccessCode.Contains(resultTransferList.RsCode))
                isCertainSuccess = false;
            else if (contradictionOption.IssueDocForPasargadToPodConfig.PodTransferMoneySuccessCode.Contains(resultTransferList.RsCode) && resultTransferTransaction?.Status.ToUpper() == contradictionOption.IssueDocForPasargadToPodConfig.TransferListReverseStatus)
                isCertainSuccess = false;
            else
                isCertainSuccess = null;


            return isCertainSuccess;
        }

        private async Task<bool?> CertainEvaluateIssueDoc(ResultInquiryLightDocDto coreInquiry)
        {
            bool? isCertainSuccess = null;
            logger.LogInformation($"CertainEvaluateIssueDoc:ResultInquiryLightDocDto=> {coreInquiry.ToSafeJson()} ");

            if (contradictionOption.IssueDocForPasargadToPodConfig.IssueDocumnetUnSuccessCode.Contains(coreInquiry.RsCode))
                isCertainSuccess = false;
            else if (contradictionOption.IssueDocForPasargadToPodConfig.IssueDocumentSuccessCode.Contains(coreInquiry.RsCode))
                isCertainSuccess = true;
            else
                isCertainSuccess = null;

            return isCertainSuccess;
        }

        private async Task<bool> UpdateToUnSuccessTransaction(Transaction transaction, ResultTransferListDto result = null)
        {
            logger.LogInformation($"UpdateToUnSuccessTransaction -> transaction: {transaction?.ToSafeJson()} ");

            if (transaction == null)
                throw new Exception($"UpdateToUnSuccessTransaction transaction is null");

            var isInSerted = false;
            try
            {
                transaction.State = TransactionState.Failed;
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                if (result == null)
                    transaction.ResponseBody = new
                    {
                        IsSuccess = false,
                        Message = "خطا در پردازش تراکنش در سیستم بانکی",
                        RsCode = 0,
                    }.ToJson();
                else
                    transaction.ResponseBody = result.ToSafeJson();


                isInSerted = true;

            }
            catch (Exception ex)
            {
                isInSerted = false;
                logger.LogError($"UpdateToUnSuccessTransaction Exception. ExceptionMessage: {ex.Message}, InnerException: {ex.InnerException}");
            }

            return isInSerted;


        }

        private async Task<bool> UpdateToSuccessTransaction(Transaction transaction, string transactionCode)
        {
            logger.LogInformation($"UpdateToSuccessTransaction -> transaction: {transaction?.ToSafeJson()} ");

            if (transaction == null)
                throw new Exception($"UpdateToSuccessTransaction transaction is null");

            var isInSerted = false;
            try
            {

                transaction.ResponseBody = new
                {
                    IsSuccess = true,
                    Message = "عملیات با موفقیت انجام شد",
                    RsCode = 1,
                    Transactiondate = DateTime.Now.GetShamsiDateString().AddSlashToDateString() + " - " + DateTime.Now.ToString("hh:mm:ss"),
                    TransactionId = transaction.TransactionId,
                    TransactionCode = transactionCode
                }.ToJson();

                transaction.State = TransactionState.Success;
                transactionsContext.Entry(transaction).State = EntityState.Modified;

                isInSerted = true;

            }
            catch (Exception ex)
            {
                isInSerted = false;
                logger.LogError($"UpdateToSuccessTransaction Exception. ExceptionMessage: {ex.Message}, InnerException: {ex.InnerException}");
            }

            return isInSerted;


        }

        private async Task<bool> UpdateToReverseTransaction(Transaction transaction, string transactionCode)
        {
            logger.LogInformation($"UpdateToReverseTransaction -> transaction: {transaction?.ToSafeJson()} ");

            if (transaction == null)
                throw new Exception($"UpdateToReverseTransaction transaction is null");

            var isInSerted = false;
            try
            {

                transaction.State = TransactionState.Reversing;
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                transaction.ResponseBody = new
                {
                    IsSuccess = false,
                    Message = "خطا در پردازش تراکنش در سیستم بانکی",
                    RsCode = 0,
                }.ToJson();


                isInSerted = true;

            }
            catch (Exception ex)
            {
                isInSerted = false;
                logger.LogError($"UpdateToReverseTransaction Exception. ExceptionMessage: {ex.Message}, InnerException: {ex.InnerException}");
            }

            return isInSerted;


        }

        //@ashkan compelete
        private async Task InsertIssueDocumentTransactionFromCoreAsync(Transaction transaction, InquiaryFinalTrxStatus.Response coreInquiry, bool? isTwoSteps = false)
        {
            try
            {
                logger.LogDebug($"InsertIssueDocumentTransactionFromCoreAsync -> transaction: {transaction?.IssueTransactions?.Count.ToSafeJson()} count | coreInquiry:{coreInquiry.ToSafeJson()}");
                if (!coreInquiry.IsSuccess || coreInquiry?.ResultData == null)
                    throw new Exception($"Provided Issue data from inquiry not valid for doing db operations. TransactionId: {transaction.TransactionId}.");

                if ((coreInquiry?.ResultData?.Result == null
                    || coreInquiry?.ResultData?.Result?.RsCode == 1122
                    || coreInquiry?.ResultData?.Result?.RsCode == 5441) && isTwoSteps == false)
                {
                    logger.LogDebug("Set trx to failed. RsCode: 1122");
                    transaction.State = TransactionState.Failed;
                    transactionsContext.Entry(transaction).State = EntityState.Modified;
                    transaction.ResponseBody = new
                    {
                        IsSuccess = false,
                        Message = "خطا در پردازش تراکنش در سیستم بانکی",
                        RsCode = 0,
                    }.ToJson();

                    return;
                }
                else if (coreInquiry?.ResultData?.Result?.RsCode != 1)
                {
                    throw new Exception($"InqiuryResultIsNotSuccess.RsCode:{coreInquiry?.ResultData?.Result?.RsCode}.TransactionId: {transaction.TransactionId}");
                }


                logger.LogDebug($"transaction find in Core");

                var issueDoc = transaction.IssueTransactions.FirstOrDefault();
                if (issueDoc == null)
                {
                    logger.LogDebug($"issue transaction not inserted yet");



                    for (var i = 0; i < 96; i++)
                    {
                        var issues = transactionsContext.IssueTransaction
                            .Include(a => a.Transaction)
                            .Where(a => a.IsSuccess == true &&
                        a.InsertDate < DateTime.Now.AddHours(-i)
                        && a.InsertDate > DateTime.Now.AddHours(-(i + 1)))
                            .ToList();

                        var tempIssue = issues.OrderByDescending(a => a.InsertDate)
                            .FirstOrDefault(a => a.Transaction.ClientId == transaction.ClientId &&
                            transaction.EsbRequestZone == a.Transaction.EsbRequestZone);

                        if (tempIssue != null)
                        {
                            issueDoc = tempIssue;
                            if (issueDoc.MetaData != null)
                                break;
                        }
                    }

                    if (issueDoc == null)
                        throw new Exception("latest issue success transaction not found");
                }
                // bool issuDocumentDeserialize = true;
                IssuDocumentRequestBodyModel request = null;

                //try
                //{
                //    request = transaction.RequestBody.JsonDeserialize<IssuDocumentRequestBodyModel>();
                //}
                //catch (Exception)
                //{
                //    logger.LogWarning("issudocument not deserialized");
                //    issuDocumentDeserialize = false;
                //}

                if (transaction.RequestBody.EndsWith("...") && contradictionOption.Elastic.Enable)
                    request = await CallElastic(transaction, request);
                else if (transaction.RequestBody.EndsWith("...") && !contradictionOption.Elastic.Enable)
                {
                    request = new IssuDocumentRequestBodyModel()
                    {
                        SourceAmount = 1,
                        TransferBillNumber = string.Empty,
                        SourceAccount = string.Empty,

                    };
                }
                else
                    request = transaction.RequestBody.JsonDeserialize<IssuDocumentRequestBodyModel>();

                long totalAmount = 0;
                if (request.DocumentItem != null && request.DocumentItem.Any())
                {

                    foreach (var documentItem in request.DocumentItem)
                    {
                        if (documentItem.IsDebtor == null && documentItem.IsDeptor == null)
                        {
                            documentItem.IsDeptor = false;
                        }
                        if (documentItem.IsDebtor != null && documentItem.IsDeptor == null)
                        {
                            documentItem.IsDeptor = documentItem.IsDebtor.Value;
                        }
                    }
                    totalAmount = request.DocumentItem.Where(x => x.IsDeptor.ToSafeBool()).Sum(d => d.Amount);
                }
                else
                    totalAmount = request.SourceAmount ?? default;



                var issueTransaction = new IssueTransaction
                {
                    TransactionId = transaction.TransactionId,
                    RsCode = coreInquiry.RsCode,
                    InsertDate = DateTime.Now,

                    BaseDateTime = transaction.InsertDate,
                    CreateDateTime = transaction.InsertDate,
                    MetaData = issueDoc.MetaData,
                    TransactionCode = coreInquiry.ResultData.TransactionCode,
                    ErrorCode = "DE_01",
                    Message = isTwoSteps.GetValueOrDefault(false) ? coreInquiry.ToJson() : coreInquiry.ResultData.ErrorMessege,
                    IsSuccess = true,
                    TransactionType = TransactionKind.IssueDocument,
                    FlowIndex = issueDoc.FlowIndex,
                    RequestId = transaction.RequestId,
                    RequestZone = null,
                    DestinationZone = issueDoc.DestinationZone,
                    Branch = issueDoc.Branch,
                    EndPointAddress = issueDoc.EndPointAddress,
                    BillSerialNumber = request.TransferBillNumber,
                    IssueTransactionDetails = (request.DocumentItem != null && request.DocumentItem.Any()) ? request.DocumentItem.Select(i => new IssueTransactionDetail() { AccountNumber = i.AccountNumber, Amount = i.Amount, IsDeptor = i.IsDeptor.ToSafeBool(), BranchCode = i.BranchCode, DocumentItemType = i.DocumentItemType, BillNumber = i.BillNumber, Comment = i.Comment, BaseDateTime = issueDoc.InsertDate }).ToList() : null,
                    TotalAmount = totalAmount,
                    DestinationTransferInfoList = request.Creditors.ToSafeJson(),
                    SourceAccountNumber = request.SourceAccount,
                    DocNumber = coreInquiry.ResultData?.Result?.DocumentNumber
                };


                logger.LogInformation($"provided issue transaction is: {issueTransaction.ToSafeJson()}");
                transactionsContext.IssueTransaction.Add(issueTransaction);
                if (isTwoSteps == false)
                {
                    transaction.ResponseBody = new
                    {
                        IsSuccess = true,
                        Message = "عملیات با موفقیت انجام شد",
                        RsCode = 1,
                        Transactiondate = DateTime.Now.GetShamsiDateString().AddSlashToDateString() + " - " + DateTime.Now.ToString("hh:mm:ss"),
                        TransactionId = transaction.TransactionId,
                        TransactionCode = coreInquiry.ResultData.TransactionCode
                    }.ToJson();

                    transaction.State = TransactionState.Success;
                    transactionsContext.Entry(transaction).State = EntityState.Modified;
                }

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "InsertIssueDocumentContradictionExc");
            }
        }

        private async Task<IssuDocumentRequestBodyModel> CallElastic(Transaction transaction, IssuDocumentRequestBodyModel request)
        {
            var body = $@"
                                 {{
                                    ""from"": 0,
                                    ""size"": 1,
                                    ""query"" : {{
                                               ""bool"" : {{
                                                             ""must"": [{{
                                                                  ""match_phrase"": {{ 
                                                                        ""msg.requestid"": ""{transaction.RequestId}"" 
                                                                  }}}},
                                                                  {{
                                                                   ""match_phrase"": {{
                                                                        ""inf.EventName"": ""IncomingHttpRequestBody""   
                                                                     
                                                                   }}}},
                                                                  {{
                                                                   ""match_phrase"": {{
                                                                        ""msg.timestamp"": ""{transaction.InsertDate.ToString("yyyy-MM-dd")}""   
                                                                     
                                                                   }}}}
                                                                   
                                                                  ]
                                                         }}
                                    }}
                                 }}";
            var uri = new Uri($"http://{contradictionOption.Elastic.Uri}/api/console/proxy?path=/{contradictionOption.Elastic.IndexName}/_search&method=GET");
            using (var httpRequest = new HttpRequestMessage())
            {
                httpRequest.Method = new HttpMethod("POST");
                httpRequest.RequestUri = uri;
                httpRequest.Content = new StringContent(body, Encoding.UTF8, "application/json");
                httpRequest.Headers.Add("kbn-xsrf", "true");
                httpRequest.Headers.Add("ConnectionClose", "true");
                httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Basic",
                       Convert.ToBase64String(Encoding.ASCII.GetBytes($"{contradictionOption.Elastic.Username}:{contradictionOption.Elastic.Password}")));

                using (HttpClient _httpClient = new HttpClient())
                {
                    var httpResponse = await _httpClient.SendAsync(httpRequest);
                    var responseBody = await httpResponse.Content.ReadAsStringAsync();
                    if (httpResponse.StatusCode != HttpStatusCode.OK)
                        throw new Exception($"Error in getting data. StatusCode: {httpResponse.StatusCode}, responseBody: {responseBody}.");
                    else
                    {
                        logger.LogDebug($" StatusCode: {httpResponse.StatusCode}, responseBody: {responseBody}");
                        try
                        {
                            var elasticResponseModel = responseBody.JsonDeserialize<ElasticResponseModel>();
                            foreach (var item in elasticResponseModel.hits.hits)
                            {
                                var elasticResponseModelForInsert = item._source.inf.RequestBody.ToString().Replace(@"\", "").Replace("\\", "").Replace(@"\n", "");
                                request = elasticResponseModelForInsert.JsonDeserialize<IssuDocumentRequestBodyModel>();
                            }
                        }
                        catch (MediatorException)
                        {
                            throw new Exception($"Error in getting data. StatusCode: {httpResponse.StatusCode}, responseBody: {responseBody}.");
                        }
                    }
                }
            }
            return request;
        }

        private async Task InsertSiaghTransactionFromCoreAsync(Transaction transaction, InquiaryFinalTrxStatus.Response coreInquiry)
        {
            throw new NotImplementedException();
        }

        private async Task<bool> InsertPodPayaTransferFromEsbAsync(Transaction transaction, ResultTransferListDto resultTransferList, bool? isTwoSteps = false)
        {
            var result = false;
            if (transaction == null || resultTransferList == null)
            {
                logger.LogError($"PodPayaTransferContradiction TId: {transaction?.TransactionId.ToSafeString()}, transaction or inquiry result in null");
                return result;
            }

            bool? isCertainSuccess = null;
            long? errorCode = null;
            try
            {


                var resultTransferTransaction = resultTransferList.ResultData?.TransferTransaction?.FirstOrDefault();
                if (!isTwoSteps.GetValueOrDefault(false))
                {
                    if (resultTransferList.RsCode == (int)RsCodeTypes.SuccessResult && resultTransferTransaction?.Status.ToUpper() == contradictionOption.PodPayaTransferConfig.TransferListDoneStatus)
                    {
                        errorCode = contradictionOption.PodPayaTransferConfig.TransferListSuccessErrorCode;
                        isCertainSuccess = true;
                    }
                    else if (resultTransferList.RsCode == (int)RsCodeTypes.RecordNotFoundGeneral)
                    {
                        errorCode = contradictionOption.PodPayaTransferConfig.TransferListNotFoundErrorCode;
                        isCertainSuccess = false;
                    }
                    else if (resultTransferList.RsCode == (int)RsCodeTypes.SuccessResult && resultTransferTransaction?.Status.ToUpper() == contradictionOption.PodPayaTransferConfig.TransferListReverseStatus)
                    {
                        errorCode = contradictionOption.PodPayaTransferConfig.TransferListReverseErrorCode;
                        isCertainSuccess = false;
                    }
                    else if (resultTransferList.RsCode == (int)RsCodeTypes.SuccessResult && resultTransferTransaction?.Status.ToUpper() == contradictionOption.PodPayaTransferConfig.TransferListRejectedStatus)
                    {
                        errorCode = contradictionOption.PodPayaTransferConfig.TransferListRejectedErrorCode;
                        isCertainSuccess = false;
                    }

                    if (!isCertainSuccess.HasValue)
                    {
                        logger.LogWarning($"PodPayaTransferContradiction TId: {transaction.TransactionId}, with inquiry result: {resultTransferList.ToSafeJson()}, is not valid for contradiction");
                        return result;
                    }
                }
                var podTransferMoney = transaction.PodTransferMoneyTransactions?.FirstOrDefault();
                if (podTransferMoney == null)
                {
                    for (var i = 0; i < contradictionOption.PodPayaTransferConfig.LatestTransactionDuration; i++)
                    {
                        var transfers = transactionsContext.PodTransferMoneyTransactions.Include(x => x.Transaction)
                                                        .Where(a => a.IsSuccess == true &&
                                                                    a.InsertDate < DateTime.Now.AddHours(-i) &&
                                                                    a.InsertDate > DateTime.Now.AddHours(-(i + 1))).ToList();

                        var tempTransfer = transfers.OrderByDescending(a => a.InsertDate)
                        .FirstOrDefault(a => a.Transaction.ClientId == transaction.ClientId &&
                                             a.Transaction.EsbRequestZone == transaction.EsbRequestZone);

                        if (tempTransfer != null)
                        {
                            podTransferMoney = tempTransfer;
                            break;
                        }
                    }

                    if (podTransferMoney == null)
                    {
                        logger.LogWarning($"PodPayaTransferContradiction TId: {transaction.TransactionId}, latest match transaction {transaction.ToSafeJson()} not found");
                        return result;
                    }
                }

                var inputTransfer = new InputPodPayaTransferDto();
                if (isTwoSteps.GetValueOrDefault(false))
                {
                    inputTransfer.TransactionId = transaction.TransactionId;
                    inputTransfer.ToolCode = "From Contradiction";
                    inputTransfer.Description = "From Contradiction";
                    // inputTransfer.Amount = "00000000";
                }
                else
                    inputTransfer = transaction.RequestBody?.JsonDeserialize<InputPodPayaTransferDto>();


                var dateTimeNow = DateTime.Now;

                var newPodTransferMoney = new PodTransferMoneyTransaction();
                newPodTransferMoney.InsertDate = dateTimeNow;
                newPodTransferMoney.TransactionType = TransactionKind.PodTransferMoney;
                newPodTransferMoney.ErrorCode = errorCode;

                newPodTransferMoney.DestinationZone = transaction.EsbRequestZone;
                newPodTransferMoney.BaseDateTime = transaction.InsertDate;
                newPodTransferMoney.CreateDateTime = transaction.InsertDate;
                newPodTransferMoney.RequestId = transaction.RequestId;
                newPodTransferMoney.TransactionId = transaction.TransactionId;

                newPodTransferMoney.EndPointAddress = podTransferMoney.EndPointAddress;
                newPodTransferMoney.FlowIndex = podTransferMoney.FlowIndex;

                newPodTransferMoney.Description = inputTransfer.Description;
                newPodTransferMoney.DetailType = inputTransfer.DetailType;
                newPodTransferMoney.PaymentId = inputTransfer.PaymentId;
                newPodTransferMoney.SrcDepositNumber = inputTransfer.SrcDepositNumber;
                newPodTransferMoney.SrcToolCode = inputTransfer.SrcToolCode;
                newPodTransferMoney.SrcToolId = inputTransfer.SrcToolId;
                newPodTransferMoney.SrcUserId = inputTransfer.SrcUserId;
                newPodTransferMoney.ToolCode = inputTransfer.ToolCode;
                newPodTransferMoney.ToolId = inputTransfer.ToolId;
                newPodTransferMoney.ToolCodeType = (int)inputTransfer.ToolCode.CalculateToolCodeType(logger);
                newPodTransferMoney.Amount = decimal.TryParse(inputTransfer.Amount, out var amount) ? amount : null;

                newPodTransferMoney.IsSuccess = resultTransferList.IsSuccess;
                newPodTransferMoney.Message = resultTransferList.Message;
                newPodTransferMoney.RsCode = resultTransferList.RsCode;
                newPodTransferMoney.ReferenceNumber = resultTransferList.ResultData?.ReferenceNumber;

                newPodTransferMoney.PodDescription = resultTransferTransaction?.Description;
                newPodTransferMoney.Status = resultTransferTransaction?.Status;
                newPodTransferMoney.Type = resultTransferTransaction?.Type;
                newPodTransferMoney.UniqueId = resultTransferTransaction?.TransactionId;
                newPodTransferMoney.TransferTransactionId = resultTransferTransaction?.Id;
                newPodTransferMoney.UserId = resultTransferTransaction?.DestUser?.Id;
                newPodTransferMoney.ProfileUserId = resultTransferTransaction?.CustomerProfile?.UserId;
                newPodTransferMoney.RequestDate = resultTransferTransaction?.RequestDate.ConvertPersianToGregorianDate("yyyy/MM/dd", logger);
                newPodTransferMoney.CancelDate = resultTransferTransaction?.CancelDate.ConvertPersianToGregorianDate("yyyy/MM/dd", logger);
                newPodTransferMoney.TransferDate = resultTransferTransaction?.TransferDate.ConvertPersianToGregorianDate("yyyy/MM/dd", logger);

                if (!isTwoSteps.GetValueOrDefault(false))
                {
                    var inputExtraInfo = inputTransfer.ExtraInfo;

                    var extraInfo = new PodTransferMoneyTransactionExtraInfo();
                    extraInfo.InsertDate = dateTimeNow;
                    extraInfo.BaseDateTime = transaction.InsertDate;
                    extraInfo.TransactionId = transaction.TransactionId;
                    extraInfo.DestinationIban = inputExtraInfo?.DestinationIban;
                    extraInfo.DetailType = inputExtraInfo?.DetailType;
                    extraInfo.DetailTypeId = inputExtraInfo?.DetailTypeId;
                    extraInfo.DocumentItemRelateBranchCode = inputExtraInfo?.DocumentItemRelateBranchCode;
                    extraInfo.DocumentItemRelateBranchName = inputExtraInfo?.DocumentItemRelateBranchName;
                    extraInfo.FirstName = inputExtraInfo?.FirstName;
                    extraInfo.IsCash = inputExtraInfo?.IsCash;
                    extraInfo.LastName = inputExtraInfo?.LastName;
                    extraInfo.PaymentBillNumber = inputExtraInfo?.PaymentBillNumber;
                    extraInfo.ReceiverFullName = inputExtraInfo?.ReceiverFullName;
                    extraInfo.ReferenceNumber = inputExtraInfo?.ReferenceNumber;
                    extraInfo.SenderFirstName = inputExtraInfo?.SenderFirstName;
                    extraInfo.SenderLastName = inputExtraInfo?.SenderLastName;
                    extraInfo.RequestNationalCode = inputExtraInfo?.RequestNationalCode;
                    extraInfo.SenderFullName = inputExtraInfo?.SenderFullName;
                    extraInfo.SourceIban = inputExtraInfo?.SourceIban;
                    extraInfo.TransactionType = inputExtraInfo?.TransactionType;


                    newPodTransferMoney.PodTransferMoneyExtraInfoTransactions = extraInfo;
                }





                logger.LogDebug($"PodPayaTransferContradiction TId: {transaction.TransactionId}, provided PodTransferMoneyTransaction is: {newPodTransferMoney.ToSafeJson()}");

                transactionsContext.PodTransferMoneyTransactions.Add(newPodTransferMoney);
                if (isTwoSteps == false)
                {
                    transaction.ResponseBody = resultTransferList.ToSafeJson();
                    transaction.State = isCertainSuccess.Value ? TransactionState.Success : TransactionState.Failed;
                    transaction.UpdatedDateTime = dateTimeNow;
                    transactionsContext.Entry(transaction).State = EntityState.Modified;
                }
                result = true;

            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"PodPayaTransferContradiction TId: {transaction.TransactionId}, InnerException: {ex.InnerException}");
            }

            return result;
        }

        private async Task<bool> InsertReceiveInstallmentPodFromEsbAsync(Transaction transaction, ResultGetTransactionCodeDto resultDto)
        {
            var result = false;
            if (transaction == null || resultDto == null)
            {
                logger.LogError($"ReceiveInstallmentPodContradiction TId: {transaction?.TransactionId.ToSafeString()}, transaction or inquiry result in null");
                return result;
            }

            bool? isCertainSuccess = null;
            string errorCode = null;
            try
            {
                if (resultDto.RsCode == (int)RsCodeTypes.SuccessResult)
                {
                    errorCode = "MA_01";
                    isCertainSuccess = true;
                }
                else if (contradictionOption.ReceiveInstallmentPodConfig.FailedRsCodes.Contains(resultDto.RsCode))
                {
                    errorCode = "MA_04";
                    isCertainSuccess = false;
                }
                else
                {
                    logger.LogWarning($"ReceiveInstallmentPodContradiction TId: {transaction.TransactionId}, with inquiry result: {resultDto.ToSafeJson()}, is not valid for contradiction");
                    return result;
                }

                var receivePodInstallment = transaction.ReceivePodInstallmentTransactions?.OrderByDescending(e => e.InsertDate).FirstOrDefault();
                if (receivePodInstallment == null)
                {
                    for (var i = 0; i < contradictionOption.ReceiveInstallmentPodConfig.LatestTransactionDuration; i++)
                    {
                        var transfers = transactionsContext.ReceivePodInstallmentTransactions.Include(x => x.Transaction)
                                                        .Where(a => a.IsSuccess == true &&
                                                                    a.InsertDate < DateTime.Now.AddHours(-i) &&
                                                                    a.InsertDate > DateTime.Now.AddHours(-(i + 1))).ToList();

                        var tempTransaction = transfers?.OrderByDescending(a => a.InsertDate)
                        .FirstOrDefault(a => a.Transaction.ClientId == transaction.ClientId &&
                                             a.Transaction.EsbRequestZone == transaction.EsbRequestZone);

                        if (tempTransaction != null)
                        {
                            receivePodInstallment = tempTransaction;
                            if (receivePodInstallment.MetaData != null)
                                break;
                        }
                    }

                    if (receivePodInstallment == null)
                    {
                        logger.LogWarning($"ReceiveInstallmentPodContradiction TId: {transaction.TransactionId}, latest match transaction {transaction.ToSafeJson()} not found");
                        return result;
                    }
                }

                var input = transaction.RequestBody?.JsonDeserialize<InputReceiveInstallmentPodDto>();

                var dateTimeNow = DateTime.Now;

                var newReceivePodInstallment = new ReceivePodInstallmentTransaction();
                newReceivePodInstallment.InsertDate = dateTimeNow;
                newReceivePodInstallment.TransactionType = TransactionKind.ReceiveInstallmentPod;
                newReceivePodInstallment.ErrorCode = errorCode;

                newReceivePodInstallment.DestinationZone = transaction.EsbRequestZone;
                newReceivePodInstallment.BaseDateTime = transaction.InsertDate;
                newReceivePodInstallment.CreateDateTime = transaction.InsertDate;
                newReceivePodInstallment.RequestId = transaction.RequestId;
                newReceivePodInstallment.TransactionId = transaction.TransactionId;

                newReceivePodInstallment.EndPointAddress = receivePodInstallment.EndPointAddress;
                newReceivePodInstallment.FlowIndex = receivePodInstallment.FlowIndex;

                newReceivePodInstallment.FileNumber = input.FileNumber;
                newReceivePodInstallment.Type = input.Type;
                newReceivePodInstallment.Amount = input.Amount;
                newReceivePodInstallment.EffectiveDate = input.EffectiveDate;
                newReceivePodInstallment.Location = input.Location;
                newReceivePodInstallment.UsedCosts = input.DeltaUsedCost.ToSafeJson();
                newReceivePodInstallment.AssuranceSerials = input.AssuranceSerial.ToSafeJson();
                newReceivePodInstallment.SourceAccount = input.GlEntity;
                newReceivePodInstallment.MetaData = newReceivePodInstallment.MetaData;

                newReceivePodInstallment.IsSuccess = resultDto.IsSuccess;
                newReceivePodInstallment.Message = resultDto.Message;
                newReceivePodInstallment.RsCode = resultDto.RsCode;
                newReceivePodInstallment.TransactionCode = resultDto.TransactionCode;

                transaction.ResponseBody = resultDto.ToSafeJson();
                transaction.State = isCertainSuccess.Value ? TransactionState.Success : TransactionState.Failed;
                transaction.UpdatedDateTime = dateTimeNow;

                logger.LogDebug($"ReceiveInstallmentPodContradiction TId: {transaction.TransactionId}, provided ReceivePodInstallmentTransaction is: {newReceivePodInstallment.ToSafeJson()}");

                transactionsContext.ReceivePodInstallmentTransactions.Add(newReceivePodInstallment);
                transactionsContext.Entry(transaction).State = EntityState.Modified;
                result = true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ReceiveInstallmentPodContradiction TId: {transaction.TransactionId}, Insert ExceptionMessage: {ex.Message}, InnerException: {ex.InnerException}");
            }

            return result;
        }

        private async Task SetNotificationAsync(Transaction transaction, InquiaryFinalTrxStatus.Response coreInquiry)
        {
            if (coreInquiry.ResultData == null || coreInquiry.ResultData.Result == null)
                throw new Exception($"TransactionId: {transaction.TransactionId} | provided paya data from inquiry not valid for doing db operations.");

            string coreInquiryState = string.Empty;
            NotificationKind notificationKind;

            if (transaction.TransactionKindStep.ToLower() == "paya")
                if (coreInquiry.ResultData.Result.PayaResult == null)
                    throw new Exception($"TransactionId: {transaction.TransactionId} | provided paya data from inquiry not valid for doing db operations.");
                else
                {
                    notificationKind = NotificationKind.Paya;
                    coreInquiryState = coreInquiry.ResultData.Result.PayaResult.NewFormatState;
                }
            else if (transaction.TransactionKindStep.ToLower() == "satna")
                if (coreInquiry.ResultData.Result.SatnaResult == null)
                    throw new Exception($"TransactionId: {transaction.TransactionId} | provided satna data from inquiry not valid for doing db operations.");
                else
                {
                    notificationKind = NotificationKind.satna;
                    coreInquiryState = coreInquiry.ResultData.Result.SatnaResult.StatusCode;
                }
            else
                throw new Exception($"transaction kind not valid({transaction.TransactionKindStep})");

            #region ignore state
            //var validSatnaStateForNotif = new List<string>() { "INTERNAL_SATNA_REGISTERED_IN_BRANCH_AND_PAYED" };// kodoom state ha?
            //var validPayaStateForNotif = new List<string>() { "ACH_CT_REGISTER_AND_PAID_STATE" };// kodoom state ha?

            ////state bala check nashe, baraye hame bokhore

            //bool isSuccess = false;
            //if (notificationKind == NotificationKind.Paya)
            //    isSuccess = validPayaStateForNotif.Any(m => coreInquiryState.StartsWith(m));
            //else if (notificationKind == NotificationKind.satna)
            //    isSuccess = validSatnaStateForNotif.Any(m => coreInquiryState.StartsWith(m));

            //if (!isSuccess)
            //{
            //    logger.LogDebug($"TransactionId: {transaction.TransactionId} not valid state for issue notification");
            //    return;
            //}
            #endregion

            var notif = await transactionsContext.Notifications.FirstOrDefaultAsync(m => m.Id == transaction.TransactionId && m.NotifKind == notificationKind);
            if (notif == null)
            {
                logger.LogDebug($"TransactionId: {transaction.TransactionId} not found any notification record in tbl");
                DateTime dt = DateTime.Now;

                var notifObject = new Notification
                {
                    Id = transaction.TransactionId,
                    NotifKind = notificationKind,
                    Body = "",
                    RetryCount = 0,
                    InsertDate = dt,
                    RequestZone = null,
                    DestinationZone = transaction.EsbRequestZone,
                    CreateDateTime = transaction.InsertDate,
                    ActivationDateTime = null,
                    RequestId = transaction.RequestId,
                    BaseDateTime = transaction.InsertDate
                };

                await transactionsContext.Notifications.AddAsync(notifObject);
            }
            else
            {
                notif.RetryCount = 0;
                notif.ActivationDateTime = null;
            }

        }

        private List<Transaction> GetTransactionListWithDetail(IEnumerable<string> transactionIds)
        {
            switch (typeof(TContradictionType).Name)
            {
                case nameof(PayaContradictionService):
                    return transactionsContext.Transactions.Include(m => m.PayaTransactions).AsNoTracking()
                        .Where(m => transactionIds.Contains(m.TransactionId)).ToList();
                case nameof(SatnaContradictionService):
                    return transactionsContext.Transactions.Include(m => m.SatnaTransactions).AsNoTracking()
                    .Where(m => transactionIds.Contains(m.TransactionId)).ToList();
                case nameof(IssueDocumentContradictionService):
                    return transactionsContext.Transactions.Include(m => m.IssueTransactions).AsNoTracking()
                    .Where(m => transactionIds.Contains(m.TransactionId)).ToList();
                case nameof(SiaghContradictionService):
                    return transactionsContext.Transactions.Include(m => m.DepositStateChangesTransactions).AsNoTracking()
                    .Where(m => transactionIds.Contains(m.TransactionId)).ToList();
                case nameof(CardTransferContradictionService):
                    return transactionsContext.Transactions.Include(m => m.TransferCardTransactions).AsNoTracking()
                    .Where(m => transactionIds.Contains(m.TransactionId)).ToList();

                case nameof(PodPayaTransferContradictionService):
                    return transactionsContext.Transactions.Include(m => m.PodTransferMoneyTransactions).AsNoTracking()
                    .Where(m => transactionIds.Contains(m.TransactionId)).ToList();

                case nameof(ReceiveInstallmentPodContradictionService):
                    return transactionsContext.Transactions.Include(m => m.ReceivePodInstallmentTransactions).AsNoTracking()
                    .Where(m => transactionIds.Contains(m.TransactionId)).ToList();
                case nameof(LoanSettlementContradictionService):
                    return transactionsContext.Transactions.Include(m => m.InstallmentPaymentTransactions).AsNoTracking()
                    .Where(m => transactionIds.Contains(m.TransactionId)).ToList();
                case nameof(IssueDocForPasargadToPodContradictionService):
                    return transactionsContext.Transactions.Include(m => m.IssueTransactions).Include(e => e.PodTransferMoneyTransactions).AsNoTracking()
                    .Where(m => transactionIds.Contains(m.TransactionId)).ToList();
                default:
                    throw new Exception($"contradiction type not valid({typeof(TContradictionType).Name})");
            }
        }

        private async Task InsertLoanSettlementTransactionFromCoreAsync(Transaction transaction, InquiaryFinalTrxStatus.Response coreInquiry)
        {
            try
            {
                logger.LogDebug($"InsertLoanSettlementTransactionFromCoreAsync -> transaction: {transaction?.InstallmentPaymentTransactions?.Count.ToSafeJson()} count | coreInquiry:{coreInquiry.ToSafeJson()}");
                if (!coreInquiry.IsSuccess || coreInquiry?.ResultData == null || coreInquiry?.ResultData?.Result == null
                    || (coreInquiry?.ResultData?.Result?.RsCode != 1 && coreInquiry?.ResultData?.Result?.RsCode != 1122))
                    throw new Exception($"Provided Issue data from inquiry not valid for doing db operations. TransactionId: {transaction.TransactionId}.");

                if (coreInquiry?.ResultData?.Result?.RsCode == 1122)
                {
                    logger.LogDebug("Set trx to failed. RsCode: 1122");
                    transaction.State = TransactionState.Failed;
                    transactionsContext.Entry(transaction).State = EntityState.Modified;
                    transaction.ResponseBody = new
                    {
                        IsSuccess = false,
                        Message = "خطا در پردازش تراکنش در سیستم بانکی",
                        RsCode = 0,
                    }.ToJson();
                    return;
                }

                logger.LogDebug($"transaction find in Core");

                var installment = transaction.InstallmentPaymentTransactions.FirstOrDefault();
                if (installment == null)
                {
                    logger.LogDebug($"LoanSettlement transaction not inserted yet");



                    for (var i = 0; i < 96; i++)
                    {
                        var transactions = transactionsContext.InstallmentPaymentTransactions
                            .Include(a => a.Transaction)
                            .Where(a => a.IsSuccess == true &&
                        a.InsertDate < DateTime.Now.AddHours(-i)
                        && a.InsertDate > DateTime.Now.AddHours(-(i + 1)))
                            .ToList();

                        var tempInstallment = transactions.OrderByDescending(a => a.InsertDate)
                            .FirstOrDefault(a => a.Transaction.ClientId == transaction.ClientId &&
                            transaction.EsbRequestZone == a.Transaction.EsbRequestZone);

                        if (tempInstallment != null)
                        {
                            installment = tempInstallment;
                            if (installment.MetaData != null)
                                break;
                        }
                    }

                    if (installment == null)
                        throw new Exception("latest loansettlement success transaction not found");
                }

                var request = transaction.RequestBody.JsonDeserialize<LoanSettlementRequestBodyModel>();





                var issueTransaction = new InstallmentPaymentTransaction
                {
                    TransactionId = transaction.TransactionId,
                    RsCode = coreInquiry.RsCode,
                    InsertDate = DateTime.Now,

                    BaseDateTime = transaction.InsertDate,
                    CreateDateTime = transaction.InsertDate,
                    MetaData = installment.MetaData,
                    TransactionCode = coreInquiry.ResultData.TransactionCode,
                    ErrorCode = "DE_01",
                    Message = coreInquiry.ToJson(),
                    IsSuccess = true,
                    TransactionType = TransactionKind.LoanSettlement,
                    FlowIndex = installment.FlowIndex,
                    RequestId = transaction.RequestId,
                    RequestZone = null,
                    DestinationZone = installment.DestinationZone,
                    EndPointAddress = installment.EndPointAddress,
                    Amount = request.Amount.ToSafeLong(),
                    EffectiveDate = request.EffectiveDate,
                    FileNumber = request.FileNumber,
                    Location = request.Location,
                    Type = request.Type,
                };

                transaction.ResponseBody = new
                {
                    IsSuccess = true,
                    Message = "عملیات با موفقیت انجام شد",
                    RsCode = 1,
                    Transactiondate = DateTime.Now.GetShamsiDateString().AddSlashToDateString() + " - " + DateTime.Now.ToString("hh:mm:ss"),
                    TransactionCode = coreInquiry.ResultData.TransactionCode
                }.ToJson();

                logger.LogDebug($"provided installmentPayment transaction is: {issueTransaction.ToSafeJson()}");
                transactionsContext.InstallmentPaymentTransactions.Add(issueTransaction);
                transaction.State = TransactionState.Success;
                transactionsContext.Entry(transaction).State = EntityState.Modified;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "InsertIssueDocumentContradictionExc");
            }
        }

        private string GetNationalCodeFromTransactionRequestBody(string requestBody)
        {
            try
            {
                var requestBodyModel = JsonConvert.DeserializeObject<TransactionRequestBodySummary>(requestBody);
                return requestBodyModel.NationalCode;
            }
            catch { return ""; }
        }

        private bool? GetAutoVerifyFromTransactionRequestBody(string requestBody)
        {
            try
            {
                var requestBodyModel = JsonConvert.DeserializeObject<TransactionRequestBodySummary>(requestBody);
                return requestBodyModel.IsAutoVerify;
            }
            catch { return false; }
        }

        private async Task SaveContext()
        {
            await transactionsContext.SaveChangesAsync();
        }

        private async Task<bool> InsertReverseJobInfos(Transaction transaction)
        {
            var isInserted = false;
            try
            {

                var reverseJobInfoModel = new ReverseJobInfo
                {
                    TransactionId = transaction.TransactionId,
                    RequestId = transaction.RequestId,
                    CreateDateTime = DateTime.Now,
                    EsbRequestZone = transaction.EsbRequestZone,
                    RequestUrl = transaction.RequestUrl,

                };
                transactionsContext.Add(reverseJobInfoModel);
                logger.LogInformation($"InsertReverseJobInfos => {transaction.TransactionId} , ReverseJobInfoModel => {reverseJobInfoModel.ToJson()}");

                isInserted = true;
            }
            catch (Exception ex)
            {
                isInserted = false;
                logger.LogError(ex, $"InsertReverseJobInfos TId: {transaction.TransactionId}, Insert ExceptionMessage: {ex.Message}, InnerException: {ex.InnerException}");
            }


            return isInserted;
        }

        public string MaskData(string data)
        {
            return $"{data.Substring(0, 4)}-{data.Substring(4, 2)}**-****-{data.Substring(data.Length - 4, 4)}";
        }

        #endregion
    }
}