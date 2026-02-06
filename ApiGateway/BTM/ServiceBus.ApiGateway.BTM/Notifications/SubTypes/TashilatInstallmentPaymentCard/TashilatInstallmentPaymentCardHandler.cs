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
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.BTM.Helpers;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.TashilatInstallmentPaymentCard
{
    public class TashilatInstallmentPaymentCardHandler : NotificationHandler<TashilatInstallmentPaymentCardMessage>
    {
        public TashilatInstallmentPaymentCardHandler(INotifManager notifManager, ILogger<NotificationHandler<TashilatInstallmentPaymentCardMessage>> logger,
            Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var revResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId}- Try to TashilatInstallmentPaymentCard Notif Id: {notif.Id}");
                using (var dc = new TransactionsContext())
                {
                    var body = notif.Body.JsonDeserialize<Core.Business.TransactionModels.NotifTransaction>()?.Body;
                    if (!string.IsNullOrWhiteSpace(body))
                    {
                        var transaction = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                        var callResponse = await NotifManager.DoTashilatInstallmentPaymentCard(notif.RequestId, body, QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone),
                            Options.Core.Url.GetEndPointAddress(notif.EndPointAddress, Options.UseDbHost));
                        revResult = callResponse.result;
                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));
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
