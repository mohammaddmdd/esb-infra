using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using BTM.ApplicationService.Temp.Business;
using BTM.Domain.Notifications;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using System;
using System.Linq;
using BTM.ApplicationService.Temp.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using BTM.Domain.ReverseJobInfos;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Helpers;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.FinalizePromissory
{
    public class FinalizePromissoryHandler : NotificationHandler<FinalizePromissoryMessage>
    {
        public FinalizePromissoryHandler(INotifManager notifManager, ILogger<NotificationHandler<FinalizePromissoryMessage>> logger,
            Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var revResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId}- Try to FinalizePromissory Notif Id: {notif.Id}");
                using (var dc = new TransactionsContext())
                {
                    var body = notif.Body.JsonDeserialize<Core.Business.TransactionModels.NotifTransaction>()?.Body;
                    if (!string.IsNullOrWhiteSpace(body))
                    {
                        var transaction = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                        var callResponse = await NotifManager.DoFinalizePromissory(notif.RequestId, body, QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone),
                            Options.Core.Url.GetEndPointAddress(notif.EndPointAddress, Options.UseDbHost));
                        revResult = callResponse.result;

                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));

                        if (!revResult)
                        {
                            if (!Options.Job.Notification.FinalizePromissory.RetryRsCodes.Contains(callResponse.rsCode.ToString()) || notif.RetryCount + 1 >= Options.Job.Notification.FinalizePromissory.RetryCount)
                            {
                                dc.ReverseJobInfos.AddAsync(new ReverseJobInfo
                                {
                                    TransactionId = notif.Id,
                                    RequestId = notif.RequestId,
                                    CreateDateTime = DateTime.Now,
                                    EsbRequestZone = notif.RequestZone.ToString(),
                                    RequestUrl = "ExSafteh/FinalizePromissoryWithPayment"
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
