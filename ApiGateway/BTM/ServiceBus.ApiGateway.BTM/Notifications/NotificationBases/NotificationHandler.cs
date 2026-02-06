using System;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.Business;
using BTM.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.NotificationBases
{
    public abstract class NotificationHandler<T> : JobMessageHandler<T> where T : SendNotificationMessage
    {
        #region properties & constructors
        protected readonly INotifManager NotifManager;
        protected readonly ILogger<NotificationHandler<T>> logger;
        protected readonly Configs.Options Options;

        public NotificationHandler(INotifManager notifManager, ILogger<NotificationHandler<T>> logger,
           Configs.Options options) : base(logger)
        {
            NotifManager = notifManager;
            this.logger = logger;
            Options = options;
        }
        #endregion

        protected override async Task Handle(T notificationMessage)
        {
            if (string.IsNullOrWhiteSpace(notificationMessage?.RequestId))
            {
                logger.LogError("notificationMessage with no requestId");
                return;
            }

            logger.LogInformation($"proccessing notif message begins - RId- {notificationMessage.RequestId}");
            try
            {
                await SendNotificationMessage(notificationMessage);
            }
            catch (DbUpdateConcurrencyException)
            {
                logger.LogError($"concurrency issue: RId- {notificationMessage.RequestId}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"notif - reqId : {notificationMessage.RequestId}");
                //await SendToExceptionQueue(notificationMessage);
            }
        }

        private async Task SendNotificationMessage(SendNotificationMessage notificationMessage)
        {
            using (var transactionsContext = new TransactionsContext())
            {
                var notifJobInfo = await transactionsContext.Notifications.FirstOrDefaultAsync(a => a.RequestId == notificationMessage.RequestId);

                if (notifJobInfo == null)
                {
                    logger.LogInformation($"No notif was found with- RId- {notificationMessage.RequestId}");
                    return;
                }

                logger.LogInformation($"start processing notif with transactionId {notifJobInfo.Id}- RId- {notificationMessage.RequestId}");

                if (ReachedToMaxAllowedTry(notifJobInfo))
                {
                    logger.LogInformation($"notif message  RId- {notificationMessage.RequestId} reached to max allowed try count");
                    //await SetAsPoisionedPill(notificationMessage);
                    return;
                }

                bool succeed = await Process(notifJobInfo);

                if (succeed)
                {
                    transactionsContext.Notifications.Remove(notifJobInfo);
                    await transactionsContext.SaveChangesAsync();
                    logger.LogInformation($"proccessing notif message succeed with kind: {notifJobInfo.NotifKind.ToString()}. RId- {notificationMessage.RequestId} ");

                }
                else
                {
                    notifJobInfo.RetryCount++;
                    await transactionsContext.SaveChangesAsync();
                    //await SendToExceptionQueue(notificationMessage);
                    logger.LogInformation($"proccessing notif message failed with kind: {notifJobInfo.NotifKind.ToString()}. RId- {notificationMessage.RequestId} ");
                }
            }
            logger.LogInformation($"proccessing notif message finished - RId- {notificationMessage.RequestId}");
        }

        private bool ReachedToMaxAllowedTry(Notification notifJobInfo)
        {
            return notifJobInfo.RetryCount >= Options.Job.Notification.MaxTryCount;
        }

        protected abstract Task<bool> Process(Notification notif);

        protected NotificationStory GetNotifStoryDbModel(Notification notif, string callResponse)
        {
            if (notif == null)
                return null;
            return new NotificationStory
            {
                TransactionId = notif.Id,
                NotifKind = notif.NotifKind,
                RequestBody = notif.Body,
                ResponseBody = callResponse,
                RetryCount = notif.RetryCount,
                RequestZone = notif.RequestZone,
                DestinationZone = notif.DestinationZone,
                RequestId = notif.RequestId,
                ActivationDateTime = notif.ActivationDateTime,
                BaseDateTime = notif.BaseDateTime,
                CreateDateTime = notif.CreateDateTime
            };
        }

        protected async Task<bool> CreateNotificationTransaction(string InputRequestModel, string transactionId, NotificationKind notificationKind, string requestId)
        {

            bool result = false;
            try
            {
                logger.LogInformation($"RId-{requestId}- Try to create notification");

                using (var dc = new TransactionsContext())
                {
                    if (!await dc.Notifications.AsNoTracking().AnyAsync(a => a.Id == transactionId && a.NotifKind == notificationKind))
                    {
                        var transaction = await dc.Transactions.AsNoTracking().FirstOrDefaultAsync(f => f.TransactionId == transactionId);

                        if (transaction == null)
                            throw new Exception("Trx not Found");

                        await dc.Notifications.AddAsync(new Notification
                        {
                            Id = transactionId,
                            NotifKind = notificationKind,
                            Body = InputRequestModel,
                            RetryCount = 0,
                            InsertDate = DateTime.Now,
                            RequestZone = null,
                            DestinationZone = transaction.EsbRequestZone,
                            CreateDateTime = DateTime.Now,
                            RequestId = requestId,
                            BaseDateTime = DateTime.Now
                        });

                        logger.LogInformation($@"Notify DbModel created TrxId: {transactionId}");

                        result = await dc.SaveChangesAsync() > 0;

                        if (result)
                            logger.LogInformation($@"Notify Tbl Updated.");
                        else
                            logger.LogError($@"Notify Tbl failed Update TrxId: {transactionId}");
                    }
                    else
                        logger.LogInformation($@"Notify Trx is Repetitious TrxId: {transactionId}");

                }
            }
            catch (Exception exception)
            {
                logger.LogError(exception, exception.Message);
                throw;
            }

            logger.LogInformation($@"Res: {result}.");
            return result;
        }


    }
}
