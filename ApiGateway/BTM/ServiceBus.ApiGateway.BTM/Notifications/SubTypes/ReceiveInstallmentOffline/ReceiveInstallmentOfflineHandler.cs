using BTM.ApplicationService.Temp.Business;
using BTM.Domain.Notifications;
using BTM.Domain.ReverseJobInfos;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PromissoryFinalizeV3;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MBSModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ReceiveInstallmentOffline
{
    public class ReceiveInstallmentOfflineHandler : NotificationHandler<ReceiveInstallmentOfflineMessage>
    {
        public ReceiveInstallmentOfflineHandler(INotifManager notifManager,
            ILogger<NotificationHandler<ReceiveInstallmentOfflineMessage>> logger, Options options) : base(notifManager, logger, options)
        {
        }

        protected override async Task<bool> Process(Notification notif)
        {

            var revResult = false;

            try
            {
                logger.LogInformation($"RId-{notif.RequestId}- Try to ReceiveInstallmentOffline Notif Id: {notif.Id}");
                using var dc = new TransactionsContext();
                var transaction = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                var payfacilityTransaction = dc.PayFacilityTransactions.FirstOrDefault(p => p.TransactionId == notif.Id && p.TransactionType == TransactionKind.PayFacility);
                var (result, rsCode, Response) = await NotifManager.DoReceiveInstallmentOffline(notif.RequestId, QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone), Options.Core.Url
                    , notif.Id + "InstallmentOffline", payfacilityTransaction.CoreAccountNumber, payfacilityTransaction.CoreAccountType,
                    payfacilityTransaction.Amount.ToSafeString(), payfacilityTransaction.FileNumber, payfacilityTransaction.EffectiveDate, payfacilityTransaction.Location);
                revResult = result;

                await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, Response));

                if (!revResult)
                {
                    if (Options.Job.Notification.ReceiveInstallmentOfflineNotification.FailedRsCodes.Contains(rsCode.ToString()) 
                        || notif.RetryCount + 1 >= Options.Job.Notification.ReceiveInstallmentOfflineNotification.RetryCount
                        ||(Options.Job.Notification.ReceiveInstallmentOfflineNotification.RetryTime !=0 && notif.InsertDate < DateTime.Now.AddMinutes(-Options.Job.Notification.ReceiveInstallmentOfflineNotification.RetryTime))) 
                    {
                        dc.ReverseJobInfos.AddAsync(new ReverseJobInfo
                        {
                            TransactionId = notif.Id,
                            RequestId = notif.RequestId,
                            CreateDateTime = DateTime.Now,
                            EsbRequestZone = notif.RequestZone.ToString(),
                            RequestUrl = "PodDgt/PayFacility"
                        });

                        var trx = await dc.Transactions.FirstOrDefaultAsync(t => t.TransactionId == notif.Id);
                        trx.Irreversible = false;
                        trx.State = TransactionState.Reversing;
                        trx.SkipFailedReverse = true;
                        revResult = true;
                    }

                }

                else
                    logger.LogWarning($"RId-{notif.RequestId} - body is empty");
                
                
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
