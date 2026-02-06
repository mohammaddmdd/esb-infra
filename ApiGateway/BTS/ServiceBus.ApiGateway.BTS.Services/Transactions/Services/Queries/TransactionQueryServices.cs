using System;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.Transactions;
using BTM.Domain.Transactions.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Domain;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Helpers;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Filters;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Services
{
    public class TransactionQueryServices : ITransactionQueryServices
    {
        #region properties & constructors

        private ILogger _logger { get; }
        private readonly Options _options;

        private readonly ITransactionQueryReposity _transactionReposity;
        private readonly ArchiveSqlContext archiveSqlContext;
        private readonly IConfiguration configuration;

        public TransactionQueryServices(ITransactionQueryReposity transactionReposity, ArchiveSqlContext archiveSqlContext,
            ILogger<TransactionCommandServices> logger,
            IConfiguration configuration,
            Options options)
        {
            _transactionReposity = transactionReposity;
            this.archiveSqlContext = archiveSqlContext;
            _logger = logger;
            this.configuration = configuration;
            _options = options;
        }

        #endregion
        public async Task<ApiResult<bool>> InquiryTransactionStatusAsync(TransactionIdFilter filter)
        {
            _logger.LogInformation($"RId-{filter.TransactionId}- Inquiry Trx Status");

            ApiResult<bool> result = null;
            try
            {
                var transaction = await _transactionReposity.GetByTransactionIdAsync(filter.TransactionId, filter.BypassTrxDate);
                if (transaction == null && configuration.GetSection("IsCheckArchiveContext").Get<bool>())
                    transaction = archiveSqlContext.Transactions.FirstOrDefault(m => m.TransactionId == filter.TransactionId);

                if (transaction == null)
                    result = await ApiResultFailed<bool>.Create();
                else
                {
                    //todo: @TM => need refactor : refactor lazy loads
                    if (transaction.PayaTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.Paya) &&
                        !transaction.PayaTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.PayaReverse)
                        ||
                        transaction.SatnaTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.Satna) &&
                         !transaction.SatnaTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.SatnaReverse)
                        ||
                        transaction.IssueTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.IssueDocument) &&
                         !transaction.IssueTransactions.Any(a => a.IsSuccess && a.TransactionType == TransactionKind.IssueDocumentReverse))
                        result = await ApiResultSuccess<bool>.Create(true);
                    else
                        result = await ApiResultFailed<bool>.Create();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId- {filter.TransactionId}- " + ex.Message);
                result = await ApiResultFailed<bool>.Create(ex.Message);
            }
            _logger.LogInformation($"RId-{filter.TransactionId}- Res: {result?.ResultData}.");

            return result;
        }

        public async Task<ApiResult<GetOrInserResultDTO>> CheckExistsByTransactionId(TransactionExistenceFilter model)
        {
            _logger.LogInformation($"RId-{model.RequestId}- Check Exists TrxId {model.TransactionId}");

            ApiResult<GetOrInserResultDTO> result;
            GetOrInserResultDTO resultModel;
            try
            {
                var transaction = await _transactionReposity.GetByTransactionIdAsync(model.TransactionId, model.BypassTrxDate);
                if (transaction != null)
                {
                    var persianDate = _options.Btm.UseTransactionStoryRsCodeFromDate;
                    resultModel = GetOrInserResultDTOExtractor.Extract(persianDate, transaction, 0, null);
                }
                else
                {
                    resultModel = new GetOrInserResultDTO(new Transaction()
                    {
                        TransactionId = model.TransactionId,
                        RequestId = model.RequestId,
                        ClientId = model.ClientId,
                        EsbResponseRsCode = 1055
                    });
                }

                result = await ApiResultSuccess<GetOrInserResultDTO>.Create(resultModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{model.RequestId}- TrxId {model.TransactionId}" + ex.Message);
                result = await ApiResultFailed<GetOrInserResultDTO>.Create();
            }
            _logger.LogInformation($"RId-{model.RequestId} - TrxId {model.TransactionId} - RsCode: {result?.ResultData?.RsCode}");

            return result;
        }

        public async Task<ApiResult<GetRequestTransactionIdDTO>> GetRequestTransactionId(TransactionSmallFilter model)
        {
            _logger.LogInformation($"RId-{model.RequestId}- Get RequestTransactionId {model.TransactionId}");
            bool IsCheckArchiveContext = configuration.GetSection("IsCheckArchiveContext").Get<bool>();
            ApiResult<GetRequestTransactionIdDTO> result;
            GetRequestTransactionIdDTO resultModel = new GetRequestTransactionIdDTO();
            int rsCode = 0;
            try
            {
                var transaction = await _transactionReposity.GetByTransactionIdAsync(model.TransactionId, model.BypassTrxDate);

                transaction = transaction ?? (IsCheckArchiveContext ? await archiveSqlContext.Transactions.FirstOrDefaultAsync(a => a.TransactionId == model.TransactionId) : null);


                if (transaction != null)
                {
                    var tranKindStep = transaction.TransactionKindStep?.SplitString(",").ToList();
                    if (tranKindStep == null || !tranKindStep.Any())
                    {
                        rsCode = 1641;
                    }
                    else
                    {
                        var trxExtraPartStartIndex = transaction.ReusedCount > 0 ? tranKindStep.Count * transaction.ReusedCount : 0;
                        var trxIndex = tranKindStep.IndexOf(model.TransactionKind);
                        if (trxIndex != -1)
                        {
                            var tempIndex = trxExtraPartStartIndex + trxIndex;
                            var reqTid = $"{transaction.TransactionId}{(tempIndex > 0 ? $"-{tempIndex}" : "")}";

                            resultModel.RequestTransactionId = reqTid;
                            rsCode = 1;
                            _logger.LogInformation($"RId-{model.RequestId} - TrxId {model.TransactionId} - RsCode: {rsCode}");
                            return await ApiResultSuccess<GetRequestTransactionIdDTO>.Create(resultModel);
                        }
                        else
                            rsCode = 2114;
                    }
                }
                else
                {
                    rsCode = 1108;
                }

                result = await ApiResultFailed<GetRequestTransactionIdDTO>.Create("", rsCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{model.RequestId}- TrxId {model.TransactionId}" + ex.Message);
                result = await ApiResultFailed<GetRequestTransactionIdDTO>.Create();
            }
            _logger.LogInformation($"RId-{model.RequestId} - TrxId {model.TransactionId} - RsCode: {rsCode}");

            return result;
        }
    }
}
