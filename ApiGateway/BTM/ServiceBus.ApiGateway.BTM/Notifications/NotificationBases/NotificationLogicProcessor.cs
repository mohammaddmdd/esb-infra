//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using BTM.ApplicationService.Temp.Business;
//using BTM.ApplicationService.Temp.Helpers;
//using BTM.Domain.Notifications;
//using Microsoft.Extensions.Logging;
//using ServiceBus.ApiGateway.BTM.Helpers;
//using ServiceBus.ApiGateway.BTM.Notifications.Jobs;
//using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
//using ServiceBus.ApiGateway.BTM.Services.ServiceManagerBases.LogicProcessors;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.ApiGateway.Core.Business.Helper;

//namespace ServiceBus.ApiGateway.BTM.Notifications.Listeners.Notifications
//{
//    public class NotificationLogicProcessor : IServiceLogicProcessor<NotificationOptions>
//    {
//        private NotificationOptions _options;
//        private readonly ILogger<NotificationLogicProcessor> _logger;
//        private readonly INotifManager _notifManager;

//        public NotificationLogicProcessor(ILogger<NotificationLogicProcessor> logger, INotifManager notifManager)
//        {
//            _logger = logger;
//            _notifManager = notifManager;
//        }

//        public void SetOptionData(NotificationOptions options)
//        {
//            _options = options ?? throw new NotSupportedException();
//        }

//        public NotificationOptions GetOptions()
//        {
//            return _options;
//        }

//        public async Task Process(object state)
//        {
//            string reqId = string.Empty;
//            _logger.LogInformation("NotifySrv DoAct func started");
//            var dateTimeNow = DateTime.Now;
//            try
//            {
//                using (var dc = new TransactionsContext())
//                {
//                    var notifJobs = dc.Notifications
//                        .Where(a => a.RetryCount < _options.MaxTryCount)
//                        .Where(a => a.ActivationDateTime == null || a.ActivationDateTime <= dateTimeNow)
//                        .OrderBy(o => o.RetryCount)
//                        .Take(_options.MaxNotifPerRunningJob)
//                        .ToList();

//                    _logger.LogInformation($"notif count :{notifJobs.Count}");

//                    foreach (var notifJobInfo in notifJobs)
//                    {
//                        reqId = notifJobInfo.RequestId;
//                        _logger.LogInformation($"RId- {reqId} - Try to notify - content: {notifJobInfo.ToJson()}");

//                        var notifResult = true;
//                        switch (notifJobInfo.NotifKind)
//                        {
//                            case NotificationKind.Paya:
//                                {
//                                    notifResult = await PayaNotif(notifJobInfo);
//                                    break;
//                                }
//                            case NotificationKind.satna:
//                                {
//                                    notifResult = await SatnaNotif(notifJobInfo);
//                                    break;
//                                }
//                            case NotificationKind.IranNaraChequebookInfoFile:
//                                {
//                                    notifResult = await IranNaraChequebookInfoFile(notifJobInfo);
//                                    break;
//                                }
//                            case NotificationKind.TashilatInstallmentPaymentCard:
//                                {
//                                    notifResult = await TashilatInstallmentPaymentCard(notifJobInfo);
//                                    break;
//                                }
//                            case NotificationKind.HubTransferVerifyAcquirer:
//                                {
//                                    notifResult = await HubTransferAcquirerNotif(notifJobInfo);
//                                    break;
//                                }
//                            case NotificationKind.AsyncRequest:
//                                {
//                                    notifResult = await AsyncReqNotif(notifJobInfo);

//                                    break;
//                                }
//                            case NotificationKind.KowsarInstallmentPayment:
//                                {
//                                    notifResult = await KowsarInstallmentPayment(notifJobInfo);
//                                    break;
//                                }
//                            case NotificationKind.GhavaminInstallmentPayment:
//                                {
//                                    notifResult = await GhavaminInstallmentPayment(notifJobInfo);
//                                    break;
//                                }
//                        }
//                        if (notifResult)
//                            dc.Notifications.Remove(notifJobInfo);
//                        else
//                            notifJobInfo.RetryCount++;
//                    }
//                    await dc.SaveChangesAsync();
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RId- {reqId} - {ex.Message}");
//            }
//            _logger.LogInformation("NotifySrv DoAct finished.");
//        }


//        private async Task<bool> PayaNotif(Notification notif)
//        {
//            var revResult = false;
//            try
//            {
//                _logger.LogInformation($"RId-{notif.RequestId} - Try to PayaNotif");
//                using (var dc = new TransactionsContext())
//                {
//                    var payaTransaction = dc.PayaTransactions.FirstOrDefault(w => w.TransactionId == notif.Id && w.IsSuccess);
//                    var metadata = payaTransaction?.MetaData.ToSafeString().DecryptText(_options.SymmetricKey)?.JsonDeserialize<MetaData>();
//                    var endToEndId = payaTransaction?.EndToEndId;
//                    var branch = payaTransaction?.Branch;
//                    if (!string.IsNullOrWhiteSpace(endToEndId))
//                    {
//                        _logger.LogInformation($"RId-{notif.RequestId} - PayaNotif EndToEndId: {endToEndId}");

//                        var callResponse = await _notifManager.DoPayaSendNotif(notif.RequestId, endToEndId, notif.RequestZone, branch, metadata);
//                        revResult = callResponse.result;
//                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));

//                        if (revResult)
//                        {
//                            var tran = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
//                            if (tran != null)
//                                tran.State = TransactionState.Verified;
//                            else
//                                _logger.LogWarning($"RId-{notif.RequestId} -Notif Trx NotFound trxId:{notif.Id}");
//                        }

//                        await dc.SaveChangesAsync();
//                    }
//                    else
//                        _logger.LogWarning($"RId-{notif.RequestId} - EndToEndId is empty");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
//            }

//            _logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
//            return revResult;
//        }

//        private async Task<bool> SatnaNotif(Notification notif)
//        {
//            var notifResult = false;
//            try
//            {
//                _logger.LogInformation($"RId-{notif.RequestId} - Try to SatnaNotif.");
//                using (var dc = new TransactionsContext())
//                {
//                    var satnaTransaction = dc.SatnaTransactions.FirstOrDefault(w => w.TransactionId == notif.Id && w.IsSuccess);
//                    var userRefNum = satnaTransaction?.UserReferenceNumber;
//                    var branch = satnaTransaction?.Branch;

//                    var metadata = satnaTransaction?.MetaData.ToSafeString().DecryptText(_options.SymmetricKey)?.JsonDeserialize<MetaData>();

//                    _logger.LogInformation($"RId-{notif.Id} - SatnaNotif UserRefNum: {userRefNum}");

//                    if (!string.IsNullOrWhiteSpace(userRefNum))
//                    {
//                        var callResponse = await _notifManager.DoSatnaSendNotif(notif.RequestId, userRefNum, notif.RequestZone, branch, metadata);
//                        notifResult = callResponse.result;
//                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));

//                        if (notifResult)
//                        {
//                            var tran = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
//                            if (tran != null)
//                                tran.State = TransactionState.Verified;
//                            else
//                                _logger.LogWarning($"RId-{notif.RequestId} -Notif Trx NotFound trxId:{notif.Id}");
//                        }

//                        await dc.SaveChangesAsync();
//                    }
//                    else
//                        _logger.LogWarning($"RId-{notif.RequestId} - UserRefNum is empty");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
//            }
//            _logger.LogInformation($"RId-{notif.RequestId} - Res: {notifResult}.");
//            return notifResult;
//        }

//        private async Task<bool> IranNaraChequebookInfoFile(Notification notif)
//        {
//            var revResult = false;
//            try
//            {
//                _logger.LogInformation($"RId-{notif.RequestId} - Try to IranNaraChequebookInfoFile object: {notif.ToJson()}");
//                using (var dc = new TransactionsContext())
//                {
//                    var body = notif.Body.JsonDeserialize<Core.Business.TransactionModels.NotifTransaction>()?.Body;
//                    if (!string.IsNullOrWhiteSpace(body))
//                    {
//                        var callResponse = await _notifManager.DoChequebookInfoFile(notif.RequestId, body, notif.RequestZone);
//                        revResult = callResponse.result;
//                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));
//                        await dc.SaveChangesAsync();
//                    }
//                    else
//                        _logger.LogWarning($"RId-{notif.RequestId} - body is empty");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
//            }
//            _logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
//            return revResult;
//        }

//        private async Task<bool> TashilatInstallmentPaymentCard(Notification notif)
//        {
//            var revResult = false;
//            try
//            {
//                _logger.LogInformation($"RId-{notif.RequestId}- Try to TashilatInstallmentPaymentCard Notif Id: {notif.Id}");
//                using (var dc = new TransactionsContext())
//                {
//                    if (!string.IsNullOrWhiteSpace(notif.Body))
//                    {
//                        var callResponse = await _notifManager.DoTashilatInstallmentPaymentCard(notif.RequestId, notif.Body, notif.RequestZone);
//                        revResult = callResponse.result;
//                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));
//                        await dc.SaveChangesAsync();
//                    }
//                    else
//                        _logger.LogWarning($"RId-{notif.RequestId} - body is empty");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
//            }
//            _logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
//            return revResult;
//        }

//        private async Task<bool> HubTransferAcquirerNotif(Notification notif)
//        {
//            var revResult = false;
//            try
//            {
//                _logger.LogInformation($"RId-{notif.RequestId} - Try to HubTranVerifyAcq");
//                using (var dc = new TransactionsContext())
//                {
//                    if (!string.IsNullOrWhiteSpace(notif.Body))
//                    {
//                        var callResponse = await _notifManager.DoHubTransferVerifyAcquirer(notif.RequestId, notif.Body, notif.RequestZone);
//                        revResult = callResponse.result;
//                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));

//                        if (revResult)
//                        {
//                            var tran = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
//                            if (tran != null)
//                                tran.State = TransactionState.Verified;
//                            else
//                                _logger.LogWarning($"RId-{notif.RequestId} -Notif Trx NotFound trxId:{notif.Id}");
//                        }

//                        await dc.SaveChangesAsync();
//                    }
//                    else
//                        _logger.LogWarning($"RId-{notif.RequestId} - body is empty");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
//            }
//            _logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
//            return revResult;
//        }

//        private async Task<bool> AsyncReqNotif(Notification notif)
//        {
//            var notifResult = false;
//            try
//            {
//                _logger.LogInformation($"RId-{notif.RequestId} - Try to AsyncReqNotif");
//                using (var dc = new TransactionsContext())
//                {
//                    if (!string.IsNullOrWhiteSpace(notif.Body))
//                    {
//                        var (result, response) = await _notifManager.DoAsyncReqNotif(notif.RequestId, notif.Body, notif.RequestZone);
//                        notifResult = result;
//                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, response));

//                        await dc.SaveChangesAsync();
//                    }
//                    else
//                        _logger.LogWarning($"RId-{notif.RequestId} - body is empty");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
//            }
//            _logger.LogInformation($"RId-{notif.RequestId} - Res: {notifResult}.");
//            return notifResult;
//        }

//        private NotificationStory GetNotifStoryDbModel(Notification notif, string callResponse)
//        {
//            if (notif == null)
//                return null;
//            return new NotificationStory
//            {
//                TransactionId = notif.Id,
//                NotifKind = notif.NotifKind,
//                RequestBody = notif.Body,
//                ResponseBody = callResponse,
//                RetryCount = notif.RetryCount,
//                RequestZone = notif.RequestZone,
//                RequestId = notif.RequestId,
//                ActivationDateTime = notif.ActivationDateTime,
//                BaseDateTime = notif.BaseDateTime,
//                CreateDateTime = notif.CreateDateTime
//            };
//        }

//        private async Task<bool> KowsarInstallmentPayment(Notification notif)
//        {
//            var revResult = false;
//            try
//            {
//                _logger.LogInformation($"RId-{notif.RequestId}- Try to KowsarInstallmentPayment Notif Id: {notif.Id}");
//                using (var dc = new TransactionsContext())
//                {
//                    if (!string.IsNullOrWhiteSpace(notif.Body))
//                    {
//                        var callResponse = await _notifManager.DoKowsarInstallmentPayment(notif.RequestId, notif.Body, notif.RequestZone);
//                        revResult = callResponse.result;
//                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));
//                        await dc.SaveChangesAsync();
//                    }
//                    else
//                        _logger.LogWarning($"RId-{notif.RequestId} - body is empty");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
//            }
//            _logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
//            return revResult;
//        }

//        private async Task<bool> GhavaminInstallmentPayment(Notification notif)
//        {
//            var revResult = false;
//            try
//            {
//                _logger.LogInformation($"RId-{notif.RequestId}- Try to GhavaminInstallmentPayment Notif Id: {notif.Id}");
//                using (var dc = new TransactionsContext())
//                {
//                    if (!string.IsNullOrWhiteSpace(notif.Body))
//                    {
//                        var callResponse = await _notifManager.DoGhavaminInstallmentPayment(notif.RequestId, notif.Body, notif.RequestZone);
//                        revResult = callResponse.result;
//                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));
//                        await dc.SaveChangesAsync();
//                    }
//                    else
//                        _logger.LogWarning($"RId-{notif.RequestId} - body is empty");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
//            }
//            _logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
//            return revResult;
//        }

//    }
//}
