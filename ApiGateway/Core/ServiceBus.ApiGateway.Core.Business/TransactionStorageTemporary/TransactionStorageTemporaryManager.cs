using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.TransactionStorageTemporary;

public class TransactionStorageTemporaryManager
{
    private readonly ILogger<TransactionStorageTemporaryManager> logger;
    private readonly IInfraCacheService cacheService;
    private string redisPreKey;

    public TransactionStorageTemporaryManager(
        ILogger<TransactionStorageTemporaryManager> logger,
        IInfraCacheService cacheService)
    {
        this.logger = logger;
        this.cacheService = cacheService;
        redisPreKey = $"trx_proc:{Environment.MachineName}";
    }

    public async void InsertTransaction(ContradictionTransactionHeader transactionWithHeader, string transactionId)
    {
        if (SystemSettings.RequestManagerOptions.EnableAutoContradiction &&
            transactionWithHeader is not null &&
            !string.IsNullOrWhiteSpace(transactionWithHeader.TransactionId))
            await cacheService.SetAsync($"{redisPreKey}:{transactionId}", transactionWithHeader, null);
    }

    public async Task RemoveTransaction(string transactionId)
    {
        if (SystemSettings.RequestManagerOptions.EnableAutoContradiction && !string.IsNullOrWhiteSpace(transactionId))
            await cacheService.RemoveAsync($"{redisPreKey}:{transactionId}");
    }

    public async Task<List<string>> GetPendingTransactionIds()
    {
        if (SystemSettings.RequestManagerOptions.EnableAutoContradiction)
            return await cacheService.ExecuteAsync($"{redisPreKey}*");
        else
            return new List<string>();
    }

    public async Task<ContratictionTransactionHeaderDeserializer> GetConrtadictionModel(string redisTrxId, string nodeKey)
    {
        if (SystemSettings.RequestManagerOptions.EnableAutoContradiction)
        {
            try
            {
                var trxRedis = await cacheService.GetAsync<ContratictionTransactionHeaderDeserializer>(redisTrxId);
                if (trxRedis == null) return null;
                if (trxRedis.Transactions == null || !trxRedis.Transactions.Any())
                {
                    trxRedis = trxRedis with
                    {
                        Transactions = new List<RedisContradictionTransaction>()
                        {
                            new RedisContradictionTransaction()
                            {
                                TransactionId=trxRedis.TransactionId,
                                ClientId=trxRedis.ClientId,
                                TransactionObject = null,
                                DataKind = (int)TransactionKind.ReverseInProgressTransaction,
                                DataKindName = TransactionKind.ReverseInProgressTransaction.ToString(),
                                SenderNodeKey = nodeKey
                            }
                        }
                    };

                    logger.LogInformation($"trxId: {trxRedis.TransactionId} {TransactionKind.ReverseInProgressTransaction} added");
                }
                else if (!trxRedis.Transactions.Any(m => m.DataKind == (int)TransactionKind.ReverseInProgressTransaction && m.DataKind == (int)TransactionKind.Reverse))
                {
                    var trx = trxRedis.Transactions.LastOrDefault();
                    var rtrx = new Transaction<ReverseTransactionModel>(trx.TransactionId, trx.ClientId,
                    new ReverseTransactionModel
                    {
                        EsbRequestZone = trxRedis.EsbRequestZone,
                        RequestUrl = trxRedis.RequestUrl,
                        ModuleId = trxRedis.ModuleId,
                        ModuleApiId = trxRedis.RequestModuleApiId,

                    }, TransactionKind.Reverse);

                    trxRedis.Transactions.Add(new RedisContradictionTransaction
                    {
                        TransactionId = rtrx.TransactionId,
                        ClientId = rtrx.ClientId,
                        TransactionObject = rtrx,
                        DataKind = (int)TransactionKind.Reverse,
                        DataKindName = TransactionKind.Reverse.ToString(),
                        SenderNodeKey = nodeKey
                    });

                    logger.LogInformation($"trxId: {trxRedis.TransactionId} {TransactionKind.Reverse} added");
                }

                return trxRedis;
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, $"redis trxId: {redisTrxId} has error");
                return null;
            }
        }
        else
            return null;
    }
}

public record ContradictionTransactionHeader(
    string TransactionId,
    int ClientId,
    QueueExecutorZone EsbRequestZone,
    string RequestUrl,
    int ModuleId,
    int RequestModuleApiId,
    DateTime InsertDateTime,
    string NodeKey,
    List<object> Transactions);

public record ContratictionTransactionHeaderDeserializer
{
    public string TransactionId { get; set; }
    public int ClientId { get; set; }
    public QueueExecutorZone EsbRequestZone { get; set; }
    public string RequestUrl { get; set; }
    public int ModuleId { get; set; }
    public int RequestModuleApiId { get; set; }
    public DateTime InsertDateTime { get; set; }
    public DateTime NodeStartDateTime { get; set; }
    public string NodeKey { get; set; }
    public List<RedisContradictionTransaction> Transactions { get; set; }
}
//public record AshkanTransactionHeader(string EsbRequestZone, string RequestUrl, string ModuleId, string RequestModuleApiId, object Transactions);