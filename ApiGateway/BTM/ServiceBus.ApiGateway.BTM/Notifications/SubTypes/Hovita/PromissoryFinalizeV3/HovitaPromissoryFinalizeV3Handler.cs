using BTM.Domain.Notifications;
using BTM.Domain.ReverseJobInfos;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Helpers;
using BTM.ApplicationService.Temp.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Hovita.PromissoryFinalizeV3
{
    public class HovitaPromissoryFinalizeV3Handler : NotificationHandler<HovitaPromissoryFinalizeV3Message>
    {
        public HovitaPromissoryFinalizeV3Handler(INotifManager notifManager, ILogger<NotificationHandler<HovitaPromissoryFinalizeV3Message>> logger,
            Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var revResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId}- Try to HovitaPromissoryFinalizeV3 Notif Id: {notif.Id}");

                using var dc = new TransactionsContext();
                var body = notif.Body.JsonDeserialize<Core.Business.TransactionModels.NotifTransaction>()?.Body;
                if (!string.IsNullOrWhiteSpace(body))
                {
                    var transaction = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                    var (result, rsCode, Response) = await NotifManager.DoHovitaPromissoryFinalizeV3(notif.RequestId, body, QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone), Options.Esb.HovitaPromissoryFinalizeV3Url);
                    revResult = result;

                    await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, Response));

                    if (!revResult)
                    {
                        if (!Options.Job.Notification.HovitaPromissoryFinalizeV3.RetryRsCodes.Contains(rsCode.ToString()) || notif.RetryCount + 1 >= Options.Job.Notification.HovitaPromissoryFinalizeV3.RetryCount)
                        {
                            logger.LogInformation($"RId-{notif.RequestId} - HovitaPromissoryFinalizeV3 UnSuccess Notif Id: {notif.Id} ");

                            dc.ReverseJobInfos.AddAsync(new ReverseJobInfo
                            {
                                TransactionId = transaction.UserClaim,
                                RequestId = notif.RequestId,
                                CreateDateTime = DateTime.Now,
                                EsbRequestZone = notif.DestinationZone.ToString(),
                                RequestUrl = "TransferPublic/TransferSatna"
                            });

                            logger.LogInformation($"RId-{notif.RequestId} - HovitaPromissoryFinalizeV3 Add ReverseJobInfos TrxId: {transaction.UserClaim} ");

                            var trx = await dc.Transactions.FirstOrDefaultAsync(t => t.TransactionId == transaction.UserClaim);
                            trx.Irreversible = false;
                            trx.State = TransactionState.Reversing;
                            trx.SkipFailedReverse = true;
                            revResult = true;

                            var saftehTrx = await dc.Transactions.FirstOrDefaultAsync(t => t.TransactionId == notif.Id);
                            saftehTrx.State = TransactionState.Failed;
                            logger.LogInformation($"RId-{notif.RequestId} - HovitaPromissoryFinalizeV3 Update To Failed TrxId: {notif.Id} ");
                        }
                    }
                    else
                    {
                        var saftehTrx = await dc.Transactions.FirstOrDefaultAsync(t => t.TransactionId == notif.Id);
                        saftehTrx.State = TransactionState.Success;
                        logger.LogInformation($"RId-{notif.RequestId} - HovitaPromissoryFinalizeV3 Update To Success TrxId: {notif.Id} ");
                    }

                    await dc.SaveChangesAsync();
                }
                else
                    logger.LogWarning($"RId-{notif.RequestId} - body is empty");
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
