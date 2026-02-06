using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.Notifications;
using BTM.Domain.ReverseJobInfos;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Helpers;
using BTM.ApplicationService.Temp.Helpers;
using BTM.ApplicationService.Temp.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PromissoryFinalizeV3
{
    public class PromissoryFinalizeHandler : NotificationHandler<PromissoryFinalizeMessage>
    {
        public PromissoryFinalizeHandler(INotifManager notifManager, ILogger<NotificationHandler<PromissoryFinalizeMessage>> logger,
            Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var revResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId}- Try to PromissoryFinalize Notif Id: {notif.Id}");

                using var dc = new TransactionsContext();
                var body = notif.Body.JsonDeserialize<Core.Business.TransactionModels.NotifTransaction>()?.Body;
                if (!string.IsNullOrWhiteSpace(body))
                {
                    var transaction = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                    var (result, rsCode, Response) = await NotifManager.DoPromissoryFinalizeV3(notif.RequestId, body, QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone), Options.Esb.PromissoryFinalizeV3Url);
                    revResult = result;

                    await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, Response));

                    if (!revResult)
                    {
                        if (!Options.Job.Notification.PromissoryFinalizeV3.RetryRsCodes.Contains(rsCode.ToString()) || notif.RetryCount + 1 >= Options.Job.Notification.PromissoryFinalizeV3.RetryCount)
                        {
                            dc.ReverseJobInfos.AddAsync(new ReverseJobInfo
                            {
                                TransactionId = notif.Id,
                                RequestId = notif.RequestId,
                                CreateDateTime = DateTime.Now,
                                EsbRequestZone = notif.RequestZone.ToString(),
                                RequestUrl = "ExSaftehV3/PromissoryFinalize"
                            });

                            var trx = await dc.Transactions.FirstOrDefaultAsync(t => t.TransactionId == notif.Id);
                            trx.Irreversible = false;
                            trx.State = TransactionState.Reversing;
                            trx.SkipFailedReverse = true;
                            revResult = true;
                        }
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
