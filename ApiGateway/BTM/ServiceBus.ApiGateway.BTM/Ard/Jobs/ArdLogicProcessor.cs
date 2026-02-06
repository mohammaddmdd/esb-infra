using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.ArdPayments.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.Ard.Listeners.ArdListeners;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Ard.Jobs
{
    public class ArdLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<ArdJobOptions, ArdLogicProcessor>
    {
        #region properties & constructors

        public ArdLogicProcessor(ILogger<ArdLogicProcessor> logger, TransactionsContext dbContext,
                                 NodeActiveRetainer nodeActiveRetainer, IActiveMqHandler activeMqHandler)
            : base(dbContext, nodeActiveRetainer, logger, activeMqHandler) { }

        #endregion

        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", $"ArdPaymentServiceJob"))
                Logger.LogDebug("ArdManager DoAct func started.");
            try
            {
                var pendingPayments = await DataContext.ArdPaymentInvoices.Where(invoice =>
                            invoice.TransferState == (int)ArdInvoiceTransferState.VerifyPending &&
                            invoice.ExpirationTime.AddHours(_serviceOptions.MaximumCareTime) > DateTime.Now &&
                            invoice.ExpirationTime < DateTime.Now &&
                            (invoice.ExpirationMessageDateTime == null || invoice.ExpirationMessageDateTime < DateTime.Now))
                        .ToListAsync();

                Logger.LogDebug($"ArdVerifyPending RevCount: {pendingPayments.Count}.");


                foreach (var pendingPayment in pendingPayments)
                {
                    var expirationInMilliseconds = _serviceOptions.IntervalCoefficient * _serviceOptions.Interval;

                    var message = BuildMessage(pendingPayment, expirationInMilliseconds);

					var currentItem = DataContext.ArdPaymentInvoices.FirstOrDefault(a => a.InvoiceId == pendingPayment.InvoiceId);
					if (currentItem != null)
						currentItem.ExpirationMessageDateTime = DateTime.Now.AddMilliseconds(expirationInMilliseconds).AddSeconds(_serviceOptions.DatabaseAdditionalDelayTime);
					await DataContext.SaveChangesAsync();

					if (!ActiveMqHandler.SendToQueue(message).Result)
                    {
                        Logger.LogError("SomeThing went wrong in sending message - ArdQueue", $"RId- {pendingPayment.TokenId}");
                        return;
                    }
                    
                    Logger.LogDebug($"reverseArd with reqId :{pendingPayment.TokenId} sent to queue");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, ex.Message);
            }
            Logger.LogDebug("ArdMgr DoAct finished.");
        }

        private SmallQueueMessage BuildMessage(ArdPaymentInvoice pendingPayment, int expiration)
        {
            var ttl = TimeSpan.FromMilliseconds(expiration);

            return new SmallQueueMessage
            {
                RequestId = pendingPayment.TokenId,
                MessageBody = new ReverseArdPaymentMessage() { RequestId = pendingPayment.TokenId }.ToSafeJson(),
                QueueName = QueueExecutorZoneManager.Get(ActiveMqQueueName.Ard).QueueName,
                TimeToLive = ttl,
                TimeOut = ttl
            };
        }
    }
}