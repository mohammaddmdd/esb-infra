using Apache.NMS;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.TransactionStorageTemporary;
using ServiceBus.QueueProvider.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ServiceBus.ApiGateway.Business.RequestHandler;

public class TransactionStorageTemporaryRunner
{
    private readonly ILogger<TransactionStorageTemporaryRunner> logger;
    private readonly TransactionStorageTemporaryManager transactionStorageTemporaryManager;
    private readonly IRequestManager requestManager;
    private readonly IServiceProvider serviceProvider;
    private readonly DateTime startAppDateTime = DateTime.Now;

    public TransactionStorageTemporaryRunner(
        ILogger<TransactionStorageTemporaryRunner> logger,
        TransactionStorageTemporaryManager transactionStorageTemporaryManager,
        IRequestManager requestManager,
        IServiceProvider serviceProvider)
    {
        this.logger = logger;
        this.transactionStorageTemporaryManager = transactionStorageTemporaryManager;
        this.requestManager = requestManager;
        this.serviceProvider = serviceProvider;
    }

    public async void Run(string currentNodeKey)
    {
        if (SystemSettings.RequestManagerOptions.EnableAutoContradiction)
        {
            try
            {
                var reqId = Guid.NewGuid();
                using (LogContext.PushProperty("ReqId", $"{reqId}"))
                {
                    logger.LogInformation("TransactionStorageTemporaryRunner start working");

                    var trxIds = await transactionStorageTemporaryManager.GetPendingTransactionIds();
                    logger.LogInformation($"TransactionStorageTemporaryRunner trx ids: {trxIds.ToSafeJson()}");

                    foreach (var item in trxIds)
                    {
                        var trx = await transactionStorageTemporaryManager.GetConrtadictionModel(item, currentNodeKey);
                        if (trx != null)
                        {
                            trx.NodeStartDateTime = startAppDateTime;
                            if (trx.NodeKey == currentNodeKey && trx.InsertDateTime < startAppDateTime)
                            {
                                var qMessage = ActiveMqSendTrxMessageRange.Create(ActiveMqTrxMessage.Set(trx), QueueExecutorZoneManager.Get(ActiveMqQueueName.Transactions));
                                (bool result, var batchTransaction) = await requestManager.SendingRangeTrxToQueueWithBatchTransactionReturnModelAsync(qMessage);
                                if (result)
                                    await transactionStorageTemporaryManager.RemoveTransaction(trx.TransactionId);
                            }
                            else
                                logger.LogWarning($"current node key [{currentNodeKey}] and trx node [{trx.NodeKey}] OR start datetime [{startAppDateTime}] and insert dt [{trx.InsertDateTime}] not valid.");
                        }
                        else
                        {
                            logger.LogWarning($"redis value null for key: {item}");
                            await transactionStorageTemporaryManager.RemoveTransaction(trx.TransactionId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"error in TransactionStorageTemporaryRunner");
            }
        }
    }
}
