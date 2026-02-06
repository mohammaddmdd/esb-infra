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

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.HubTransferVerifyAcquirer
{
    public class HubTransferVerifyAcquirerHandler : NotificationHandler<HubTransferVerifyAcquirerMessage>
    {
        public HubTransferVerifyAcquirerHandler(INotifManager notifManager, ILogger<NotificationHandler<HubTransferVerifyAcquirerMessage>> logger,
            Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var revResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId} - Try to HubTranVerifyAcq");
                using (var dc = new TransactionsContext())
                {
                    if (!string.IsNullOrWhiteSpace(notif.Body))
                    {
                        var transaction = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                        var callResponse = await NotifManager.DoHubTransferVerifyAcquirer(notif.RequestId, notif.Body, QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone),
                            Options.Core.Url.GetEndPointAddress(notif.EndPointAddress, Options.UseDbHost));
                        revResult = callResponse.result;
                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));

                        if (revResult)
                        {
                            var tran = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                            if (tran != null)
                                tran.State = TransactionState.Verified;
                            else
                                logger.LogWarning($"RId-{notif.RequestId} -Notif Trx NotFound trxId:{notif.Id}");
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

        //todo: check *****LOG**** separately for each type
    }


}
