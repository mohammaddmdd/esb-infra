using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.AsyncInqueryRequest;
using BTM.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Serilog.Context;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators;
using ServiceBus.ApiGateway.BTM.Notifications.Jobs;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;

namespace ServiceBus.ApiGateway.BTM.AsyncInquiries.Jobs
{
    public class AsyncInquiryLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<AsyncInquiryOptions, AsyncInquiryLogicProcessor>
    {

        public AsyncInquiryLogicProcessor(ILogger<AsyncInquiryLogicProcessor> logger,
            TransactionsContext dbContext,
            NodeActiveRetainer nodeActiveRetainer,
            IActiveMqHandler activeMqHandler
            )
            : base(dbContext, nodeActiveRetainer, logger, activeMqHandler) { }

        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", $"AsyncInquiryJob"))
                Logger.LogDebug("AsyncInquirySrv DoAct func started");
            var dateTimeNow = DateTime.Now;
            try
            {
                var asyncInquiryRequests = await DataContext.AsyncInquiry
                        .Include(m => m.AsyncInquiryDetails.Where(x => !x.IsCompleted).Take(_serviceOptions.FetchDbInquiryDetailRows))
                        .Where(a =>
                            a.State == 0
                            )
                        .OrderBy(m => m.RegistrationDate)
                        //.ThenByDescending(m => m)
                        .Take(_serviceOptions.FetchDbInquiryRows)
                        .ToListAsync();



                await HandleAsyncInquiry(asyncInquiryRequests);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, ex.Message);
            }
            Logger.LogDebug("AsyncInquirySrv DoAct finished.");
        }

        private async Task HandleAsyncInquiry(List<AsyncInquiry> asyncInquiries)
        {
            foreach (var asyncInquiry in asyncInquiries)
            {
                using (LogContext.PushProperty("JobId", $"{asyncInquiry.RequestId}_AsyncInquiryJob"))
                {
                    try
                    {
                        string newBody = "";
                        var newBodyArray = new List<object>();

                        asyncInquiry.State = 2;

                        foreach (var reqBody in asyncInquiry.AsyncInquiryDetails)
                        {
                            newBodyArray.Add(reqBody.RequestBody.JsonDeserialize<object>());
                            reqBody.RetryCount += 1;
                            reqBody.LastTryTime = DateTime.Now;
                        }

                        if (newBodyArray.Count != 0)
                            newBody = newBodyArray.ToJson();

                        var queReqModel = asyncInquiry.QueueRequest.JsonDeserialize<QueueRequestMessageModel>();
                        var reqRes = queReqModel.Headers?.SingleOrDefault(a => a.Key == "RequestResponse").Value
                            ?.JsonDeserializeWithSafeTime<RequestResponseModel>();

                        queReqModel.Body = newBody;
                        reqRes.RequestBodyBytes = System.Text.Encoding.UTF8.GetBytes(newBody);

                        queReqModel.Headers.Remove("RequestResponse");
                        queReqModel.Headers.Remove("AsyncInquiry");
                        queReqModel.Headers.Add("RequestResponse", reqRes.ToJson());


                        SmallQueueMessage qMessage = new SmallQueueMessage()
                        {
                            ClientId = 1,
                            CoRelationId = asyncInquiry.RequestId,
                            MessageBody = queReqModel.ToSafeJson(),
                            QueueName = asyncInquiry.AsyncQAddress,
                            RequestId = asyncInquiry.RequestId,
                            TimeOut = TimeSpan.Zero,
                            TimeToLive = TimeSpan.Zero
                        };

                        DataContext.SaveChanges();
                        await ActiveMqHandler.SendToQueue(qMessage);
                        Logger.LogInformation("AsyncInquiry state change to 2 and sent to queue");
                    }
                    catch (Exception ex)
                    {
                        DataContext.ChangeTracker.Clear();
                        Logger.LogError(ex, "HandleAsyncRequest Error");
                    }
                }
            }
        }

        //private SmallQueueMessage BuildMessage(Notification notifJobInfo, int expiration)
        //{
        //    var ttl = TimeSpan.FromMilliseconds(expiration);

        //    return new SmallQueueMessage
        //    {
        //        RequestId = notifJobInfo.RequestId,
        //        MessageBody = new SendNotificationMessage() { RequestId = notifJobInfo.RequestId }.ToSafeJson(),
        //        QueueName = QueueExecutorZoneManager.Get(ActiveMqQueueName.Notifications).QueueName,
        //        TimeToLive = ttl,
        //        TimeOut = ttl
        //    };
        //}
    }
}
