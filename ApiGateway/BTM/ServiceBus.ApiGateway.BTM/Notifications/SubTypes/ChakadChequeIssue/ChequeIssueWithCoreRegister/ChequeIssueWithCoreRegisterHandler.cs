using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.Notifications;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Helpers;
using BTM.ApplicationService.Temp.Helpers;
using BTM.ApplicationService.Temp.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using BTM.ApplicationService.Temp.Models.InputRequestModels;
using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue.ChequeIssueWithCoreRegister
{
    public class ChequeIssueWithCoreRegisterHandler : NotificationHandler<ChequeIssueWithCoreRegisterMessage>
    {
        public ChequeIssueWithCoreRegisterHandler(INotifManager notifManager, ILogger<NotificationHandler<ChequeIssueWithCoreRegisterMessage>> logger,
         Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var notifResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId}- Try to ChequeIssueWithCoreRegister Notif Id: {notif.Id}");

                using var dc = new TransactionsContext();
                var body = notif.Body.JsonDeserialize<NotifTransaction>()?.Body;
                if (!string.IsNullOrWhiteSpace(body))
                {
                    var transaction = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                    var (result, Response) = await NotifManager.DoChequeIssueWithCoreRegister(notif.RequestId, body, QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone), Options.Core.Url.GetEndPointAddress(notif.EndPointAddress, Options.UseDbHost));

                    notifResult = result;
                    await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, Response));

                    if (notifResult)
                    {
                        var tran = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);

                        
                        if (tran != null)
                        {
                            var inputRequest = body.JsonDeserialize<InputRequestModel>();

                            if (inputRequest?.NotifKind != "1" && inputRequest?.NotifKind != "2")
                                tran.State = TransactionState.Verified;

                            if (inputRequest?.NotifKind == "1")
                            {
                                dc.Notifications.Add(new Notification
                                {
                                    Id = notif.Id,
                                    Body = notif.Body,
                                    NotifKind = NotificationKind.ChakadChequeIssuePod,
                                    RetryCount = 0,
                                    CreateDateTime = DateTime.Now,
                                    DestinationZone = "Dmz",
                                    BaseDateTime = DateTime.Now,
                                    RequestId = transaction?.RequestId
                                });
                            }
                            else if(inputRequest?.NotifKind == "2")
                            {
                                dc.Notifications.Add(new Notification
                                {
                                    Id = notif.Id,
                                    Body = notif.Body,
                                    NotifKind = NotificationKind.ChakadChequeIssueCgw,
                                    RetryCount = 0,
                                    CreateDateTime = DateTime.Now,
                                    DestinationZone = "Dmz",
                                    BaseDateTime = DateTime.Now,
                                    RequestId = transaction?.RequestId
                                });
                            }
                        }
                        else
                            logger.LogWarning($"RId-{notif.RequestId} - Notif Trx NotFound trxId: {notif.Id}");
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

            logger.LogInformation($"RId-{notif.RequestId} - Res: {notifResult}.");

            return notifResult;
        }
    }
}
