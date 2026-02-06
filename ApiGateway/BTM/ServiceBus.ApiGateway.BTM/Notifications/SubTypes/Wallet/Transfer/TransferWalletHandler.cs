using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.Notifications;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Helpers;
using BTM.ApplicationService.Temp.Business;
using ServiceBus.ApiGateway.Core.Business.Models;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;


namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Wallet.Transfer
{
    public class TransferWalletHandler : NotificationHandler<TransferWalletMessage>
    {
        public TransferWalletHandler(INotifManager notifManager, ILogger<NotificationHandler<TransferWalletMessage>> logger,
            Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var revResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId}- Try to TransferWallet Notif Id: {notif.Id}");

                using var dc = new TransactionsContext();
                var body = notif.Body.JsonDeserialize<NotifTransaction>()?.Body;
                if (!string.IsNullOrWhiteSpace(body))
                {
                    var transaction = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                    var callResponse = await NotifManager.DoTransferWallet(notif.RequestId, body, QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone), Options.Esb.TransferWalletUrl);

                    if (!Options.Job.Notification.WalletNotification.RetryRsCodes.Contains(callResponse.rsCode.ToString()))
                    {
                        logger.LogInformation($"RId-{notif.RequestId} - EndRetry:{callResponse.rsCode}");
                        revResult = true;
                    }
                    else if (notif.RetryCount + 1 >= Options.Job.Notification.WalletNotification.RetryCount)
                    {
                        logger.LogInformation($"RId-{notif.RequestId} - Res: {notif.RetryCount}/{Options.Job.Notification.WalletNotification.RetryCount}");
                        revResult = true;
                    }
                    await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));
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
