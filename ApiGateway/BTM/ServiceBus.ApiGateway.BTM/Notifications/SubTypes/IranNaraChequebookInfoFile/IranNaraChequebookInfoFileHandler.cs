using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using System.Threading.Tasks;
using System;
using BTM.Domain.Notifications;
using Microsoft.Extensions.Logging;
using BTM.ApplicationService.Temp.Business;
using Microsoft.Extensions.Options;
using BTM.ApplicationService.Temp.Helpers;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.IranNaraChequebookInfoFile
{
    public class IranNaraChequebookInfoFileHandler : NotificationHandler<IranNaraChequebookInfoFileMessage>
    {
        public IranNaraChequebookInfoFileHandler(INotifManager notifManager, ILogger<NotificationHandler<IranNaraChequebookInfoFileMessage>> logger,
            Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var revResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId} - Try to IranNaraChequebookInfoFile object: {notif.ToJson()}");
                using (var dc = new TransactionsContext())
                {
                    var body = notif.Body.JsonDeserialize<Core.Business.TransactionModels.NotifTransaction>()?.Body;
                    if (!string.IsNullOrWhiteSpace(body))
                    {
                        var callResponse = await NotifManager.DoChequebookInfoFile(notif.RequestId, body, QueueExecutorZoneManager.Deserialize(notif.RequestZone, notif.DestinationZone),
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
