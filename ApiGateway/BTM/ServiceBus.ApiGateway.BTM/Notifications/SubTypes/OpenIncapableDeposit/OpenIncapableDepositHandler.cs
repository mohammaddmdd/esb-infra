using BTM.ApplicationService.Temp.Business;
using BTM.ApplicationService.Temp.Helpers;
using BTM.Domain.Notifications;
using BTM.Domain.ReverseJobInfos;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Text.Json.Nodes;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.OpenIncapableDeposit
{
    public class OpenIncapableDepositHandler : NotificationHandler<OpenIncapableDepositMessage>
    {
        public OpenIncapableDepositHandler(INotifManager notifManager, ILogger<NotificationHandler<OpenIncapableDepositMessage>> logger, Options options) : base(notifManager, logger, options)
        {
        }

        protected override async Task<bool> Process(Notification notif)
        {
            var revResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId}- Try to OpenIncapableDeposit Notif Id: {notif.Id}");
                using var dc = new TransactionsContext();
                var transaction = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                var body = notif.Body.JsonDeserialize<Core.Business.TransactionModels.NotifTransaction>()?.Body;

                var openingLongTermDepositTransaction = await dc.OpeningLongTermDepositTransactions.FirstOrDefaultAsync(t => t.TransactionId == notif.Id);
                if (openingLongTermDepositTransaction == null)
                {
                    throw new Exception("OpeningLongTermDeposit TRX not Found");
                }
                if (string.IsNullOrEmpty(openingLongTermDepositTransaction.PayaTransactionId))
                {
                    logger.LogWarning($"RId-{notif.RequestId} - PayaTransactionId is empty.");
                }

                var jsonNode = JsonNode.Parse(body);
                jsonNode["TransactionId"] = openingLongTermDepositTransaction.PayaTransactionId;
                body = jsonNode.ToJsonString();

                var (result, rsCode, Response) = await NotifManager.DoOpenIncapableDeposit(notif.RequestId, body,
                    QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone), Options.Esb.PayaUrl);
                revResult = result;

                await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, Response));

                if (!revResult)
                {
                    if (Options.Job.Notification.OpenIncapableDepositNotification.FailedRsCodes.Contains(rsCode.ToString()) ||
                        notif.RetryCount + 1 >= Options.Job.Notification.OpenIncapableDepositNotification.RetryCount ||
                        (Options.Job.Notification.OpenIncapableDepositNotification.RetryTime != 0 && notif.InsertDate < DateTime.Now.AddMinutes(-Options.Job.Notification.OpenIncapableDepositNotification.RetryTime)))
                    {
                        dc.ReverseJobInfos.AddAsync(new ReverseJobInfo
                        {
                            TransactionId = notif.Id,
                            RequestId = notif.RequestId,
                            CreateDateTime = DateTime.Now,
                            EsbRequestZone = notif.RequestZone.ToString(),
                            RequestUrl = "CoreApi/OpeningLongTermDeposit"
                        });

                        var trx = await dc.Transactions.FirstOrDefaultAsync(t => t.TransactionId == notif.Id);
                        trx.Irreversible = false;
                        trx.State = TransactionState.Reversing;
                        trx.SkipFailedReverse = true;
                        revResult = true;
                    }
                }
                else
                {
                    logger.LogWarning($"RId-{notif.RequestId} - body is empty");
                }
                await dc.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
            }

            logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
            return revResult;
        }
    }
}
