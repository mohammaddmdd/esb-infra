using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Serilog.Context;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;

namespace ServiceBus.ApiGateway.BTM.Notifications.Jobs
{
    public class AsyncReqLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<AsyncReqOptions, AsyncReqLogicProcessor>
    {
        public IServiceProvider Services { get; }
        public AsyncReqLogicProcessor(ILogger<AsyncReqLogicProcessor> logger,
            TransactionsContext dbContext,
            NodeActiveRetainer nodeActiveRetainer,
            IActiveMqHandler activeMqHandler,
            IServiceProvider services
            )
            : base(dbContext, nodeActiveRetainer, logger, activeMqHandler)
        {
            Services = services;
        }

        private async Task SetRetryInprogresses()
        {
            try
            {
                var asyncRequests = await DataContext.AsyncRequests
                                .Where(a => a.State == 3 &&
                                            a.RegistrationDate >= DateTime.Now.AddDays(-_serviceOptions.AsyncCareDate) &&
                                            a.LastTryTime < DateTime.Now.AddSeconds(-_serviceOptions.CareTime) &&
                                            a.LastTryTime.AddSeconds(_serviceOptions.AsyncInprogressRetrySecond) < DateTime.Now &&
                                            a.RegistrationDate.AddSeconds(a.MaxTryTime) > a.LastTryTime)
                                .ToListAsync();

                if (!asyncRequests.Any())
                    return;

                Logger.LogDebug($"Try to set retry for asyncsTrackers: {asyncRequests.Select(a => a.TrackerId).Aggregate((a, b) => a + ',' + b)}");

                asyncRequests.ForEach(a => a.State = 2);
                await DataContext.SaveChangesAsync();

                Logger.LogDebug($"SetRetryInprogresses finished");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, ex.Message);
            }
        }

        private async Task ForceCompeleteInprogresses()
        {
            try
            {
                var asyncRequests = await DataContext.AsyncRequests
                                .Where(a => a.State != 1 &&
                                            a.RegistrationDate >= DateTime.Now.AddDays(-_serviceOptions.AsyncCareDate) &&
                                            a.LastTryTime < DateTime.Now.AddSeconds(-_serviceOptions.CareTime) &&
                                            a.RegistrationDate.AddSeconds(a.MaxTryTime).AddSeconds(_serviceOptions.AsyncInprogressRetrySecond) < DateTime.Now)
                                .ToListAsync();

                if (!asyncRequests.Any())
                    return;

                Logger.LogInformation($"Try to set Compelete for asyncsTrackers: {asyncRequests.Select(a => a.TrackerId).Aggregate((a, b) => a + ',' + b)}");

                asyncRequests.ForEach(a => a.State = 1);
                await DataContext.SaveChangesAsync();

                Logger.LogInformation($"ForceCompeleteInprogresses finished");
            }
            catch (Exception ex)
            {
                DataContext.ChangeTracker.Clear();
                Logger.LogError(ex, ex.Message);
            }
        }

        private async Task CorrectingStates()
        {
            await SetRetryInprogresses();
            await ForceCompeleteInprogresses();
        }

        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", $"AsyncJob"))
            {
                Logger.LogDebug("AsyncReqSrv DoAct func started");
                try
                {
                    await CorrectingStates();
                    var asyncRequests = DataContext.AsyncRequests
                          .Where(a => a.State == 2 && a.RegistrationDate >= DateTime.Now.AddDays(-_serviceOptions.AsyncCareDate))
                          .Where(r => r.LastTryTime < DateTime.Now.AddSeconds(-_serviceOptions.CareTime));

                    var toBeprocessedRequests = await asyncRequests
                        .OrderBy(t => t.RetryCount)
                        .ThenBy(r => r.RegistrationDate)
                        .Take(_serviceOptions.MaxTransactionsPerJob)
                        .AsNoTracking()
                        .ToListAsync();

                    var tasks = new List<Task>();
                    foreach (var request in toBeprocessedRequests)
                        tasks.Add(HandleAsyncRequest(request.TrackerId, request.RequestId));

                    Parallel.ForEach(tasks, new ParallelOptions { MaxDegreeOfParallelism = _serviceOptions.MaxDegreeOfParallelism }, async (t) => await t);
                }
                catch (Exception ex)
                {
                    DataContext.ChangeTracker.Clear();
                    Logger.LogError(ex, ex.Message);
                }
                Logger.LogDebug("AsyncReqSrv DoAct finished.");
            }
        }

        private async Task HandleAsyncRequest(string trackerId, string reqId)
        {
            using (LogContext.PushProperty("JobId", $"AsyncJob_{reqId}"))
            {
                using (var scope = Services.CreateScope())
                {
                    try
                    {
                        var trxContext = scope.ServiceProvider.GetService<TransactionsContext>();

                        var asyncReq = trxContext.AsyncRequests.First(a => a.TrackerId == trackerId);
                        Logger.LogDebug($"Try to HandleAsyncRequest. Id: {asyncReq.TrackerId}, TIds: {asyncReq.TransactionIds}.");
                        var trxIds = asyncReq.TransactionIds.SplitString(",").ToList();

                        var transactions = await trxContext.Transactions
                            .Where(a => trxIds.Any(b => b == a.TransactionId) && a.InsertDate >= DateTime.Now.AddDays(-_serviceOptions.CareDate) && a.InsertDate <= DateTime.Now.AddSeconds(-1))
                            .ToListAsync();

                        var acceptableRsCodes = asyncReq.AcceptableRsCodes.SplitString(",").ToList();
                        if (acceptableRsCodes.Count == 0)
                            acceptableRsCodes = new List<string> { "1" };

                        if (trxIds.Count == 0)
                            Logger.LogWarning("Tids are empty");

                        string newBody = "";

                        var inProgressTrxs = transactions.Where(a => a.State == TransactionState.InProgress || a.State == TransactionState.Reversing || a.State == TransactionState.Initial);

                        if (asyncReq.RequestBody.StartsWith("["))
                        {
                            var newBodyArray = new List<object>();

                            var compeletedTrxs = transactions
                                .Where(a => acceptableRsCodes.Contains(a.EsbResponseRsCode.ToSafeInt().ToString()));

                            var reqBodies = asyncReq.RequestBody.JsonDeserialize<List<JObject>>();

                            foreach (var reqBody in reqBodies)
                                if (!compeletedTrxs.Any(a => reqBody.ToJson().Contains("\"" + a.TransactionId + "\""))
                                    && !inProgressTrxs.Any(a => reqBody.ToJson().Contains("\"" + a.TransactionId + "\"")))
                                {
                                    if (string.IsNullOrEmpty(asyncReq.ResponseBody) ||
                                        transactions.Any(t => t.TransactionId == reqBody.Properties().FirstOrDefault(p => p.Name.ToLower() == "transactionid").Value.ToSafeString()))
                                        newBodyArray.Add(reqBody);
                                }

                            if (newBodyArray.Count != 0)
                                newBody = newBodyArray.ToJson();
                        }
                        else
                        {
                            var filteredTrx = transactions
                                .SingleOrDefault(a => acceptableRsCodes.Contains(a.EsbResponseRsCode.ToSafeInt().ToString()));

                            if (filteredTrx == null)
                                newBody = asyncReq.RequestBody;
                        }

                        if (string.IsNullOrWhiteSpace(newBody) && !inProgressTrxs.Any())
                        {
                            Logger.LogDebug($"Compelete.");

                            asyncReq.State = 1;
                            asyncReq.CompleteDate = DateTime.Now;

                            if (!string.IsNullOrWhiteSpace(asyncReq.CallbackUrl) && _serviceOptions.EnableAsyncNotif)
                                if (!trxContext.Notifications.Any(a => a.Id == asyncReq.TrackerId && a.NotifKind == NotificationKind.AsyncRequest))
                                {
                                    trxContext.Notifications.Add(new Notification()
                                    {
                                        Id = asyncReq.TrackerId,
                                        ActivationDateTime = DateTime.Now,
                                        Body = asyncReq.CallbackUrl,
                                        BaseDateTime = asyncReq.RegistrationDate,
                                        NotifKind = NotificationKind.AsyncRequest,
                                        RequestZone = null,
                                        DestinationZone = asyncReq.ExecutorZone,
                                        RequestId = asyncReq.RequestId,
                                        InsertDate = DateTime.Now,
                                        CreateDateTime = DateTime.Now
                                    });
                                    Logger.LogInformation($@"AsyncTrx Added Notif");
                                }
                                else
                                    Logger.LogInformation($"Notification was already existed.");

                            trxContext.SaveChanges();
                        }
                        else if (!string.IsNullOrWhiteSpace(newBody))
                        {
                            Logger.LogDebug($"ReSend.");
                            asyncReq.RetryCount += 1;
                            asyncReq.State = 3;
                            asyncReq.LastTryTime = DateTime.Now;
                            var queReqModel = asyncReq.QueueRequest.JsonDeserialize<QueueRequestMessageModel>();
                            var reqRes = queReqModel.Headers?.SingleOrDefault(a => a.Key == "RequestResponse").Value
                                ?.JsonDeserializeWithSafeTime<RequestResponseModel>();

                            queReqModel.Body = newBody;
                            reqRes.RequestBodyBytes = System.Text.Encoding.UTF8.GetBytes(newBody);

                            queReqModel.Headers.Remove("RequestResponse");

                            var requestId = asyncReq.RequestId;
                            requestId = requestId + "_" + asyncReq.RetryCount;
                            reqRes.RequestId = requestId;

                            reqRes.AsyncPattern = reqRes.RequestId.EncryptText(_serviceOptions.SymmetricKey);
                            if (queReqModel.Headers.Keys.Any(a => a.ToLower() == "requestguid"))
                            {
                                queReqModel.Headers.Remove(queReqModel.Headers.Keys.First(a => a.ToLower() == "requestguid"));
                                queReqModel.Headers.TryAdd($"RequestGUID", requestId);
                                if (reqRes.RequestHeaders.Keys.Any(a => a.ToLower() == "requestid"))
                                {
                                    reqRes.RequestHeaders.Remove(reqRes.RequestHeaders.Keys.First(a => a.ToLower() == "requestid"));
                                    reqRes.RequestHeaders.TryAdd($"RequestId", new string[] { requestId });
                                }
                            }

                            queReqModel.Headers.Add("RequestResponse", reqRes.ToJson());

                            SmallQueueMessage qMessage = new SmallQueueMessage()
                            {
                                ClientId = 1,
                                CoRelationId = requestId,
                                MessageBody = queReqModel.ToSafeJson(),
                                QueueName = asyncReq.AsyncQAddress,
                                RequestId = requestId,
                                TimeOut = TimeSpan.Zero,
                                TimeToLive = TimeSpan.Zero
                            };

                            trxContext.SaveChanges();
                            await ActiveMqHandler.SendToQueue(qMessage);
                        }
                        else
                            Logger.LogDebug("AllTrxAreInprogress RetryLater");


                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "HandleAsyncRequest Error");
                    }
                }
            }

        }

    }
}
