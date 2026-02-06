using BTM.ApplicationService.Temp.Business;
using BTM.ApplicationService.Temp.Helpers;
using BTM.Domain.Notifications;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Satna
{
    public class SatnaNotificationHandler : NotificationHandler<SatnaNotificationMessage>
    {
        public SatnaNotificationHandler(INotifManager notifManager, ILogger<NotificationHandler<SatnaNotificationMessage>> logger,
            Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var notifResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId} - Try to SatnaNotif.");
                using (var dc = new TransactionsContext())
                {
                    var satnaTransaction = dc.SatnaTransactions.FirstOrDefault(w => w.TransactionId == notif.Id && w.IsSuccess && w.TransactionType == TransactionKind.Satna);
                    var userRefNum = satnaTransaction?.UserReferenceNumber;
                    var branch = satnaTransaction?.Branch;

                    var metadata = satnaTransaction?.MetaData.ToSafeString().DecryptText(Options.Esb.SymmetricKey)?.JsonDeserialize<MetaData>();

                    logger.LogInformation($"RId-{notif.Id} - SatnaNotif UserRefNum: {userRefNum}");

                    if (!string.IsNullOrWhiteSpace(userRefNum) && (satnaTransaction.IsNewSatna.HasValue && satnaTransaction.IsNewSatna.ToSafeBool()))
                    {
                        var callResponse = await NotifManager.DoNewSatnaSendNotif(notif.RequestId, satnaTransaction.TransactionId, QueueExecutorZoneManager.Deserialize(notif.RequestZone, notif.DestinationZone),
                            Options.Core.Url.GetEndPointAddress(notif.EndPointAddress, Options.UseDbHost), "C2C", branch, metadata);
                        notifResult = callResponse.result;
                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));
                    }
                    else if (!string.IsNullOrWhiteSpace(userRefNum) && !(satnaTransaction.IsNewSatna.HasValue && satnaTransaction.IsNewSatna.ToSafeBool()))
                    {
                        var callResponse = await NotifManager.DoSatnaSendNotif(notif.RequestId, userRefNum, QueueExecutorZoneManager.Deserialize(notif.RequestZone, notif.DestinationZone),
                                    Options.Core.Url.GetEndPointAddress(notif.EndPointAddress, Options.UseDbHost), branch, metadata);
                        notifResult = callResponse.result;
                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));

                    }
                    else
                        logger.LogWarning($"RId-{notif.RequestId} - UserRefNum is empty");


                    if (notifResult)
                    {
                        var tran = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                        if (tran != null)
                            tran.State = TransactionState.Verified;
                        else
                            logger.LogWarning($"RId-{notif.RequestId} -Notif Trx NotFound trxId:{notif.Id}");
                    }

                    await dc.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
            }
            logger.LogInformation($"RId-{notif.RequestId} - Res: {notifResult}.");
            return notifResult;
        }

    }
}
