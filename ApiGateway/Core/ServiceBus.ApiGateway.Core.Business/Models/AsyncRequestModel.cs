using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class AsyncRequestBasicModel
    {
        public string TrackerId { get; set; }
    }
    public sealed class AsyncRequestSmallInsertModel : BtmRequestModel
    {
        public string TrackerId { get; set; }
        public string TransactionIds { get; set; }
        public int State { get; set; }//Registered = 0, Compelete = 1
        public DateTime RegistrationDate { get; set; }
        public string CallbackUrl { get; set; }
        public QueueExecutorZone RequestZone { get; set; }
        public int ModuleApiId { get; set; }
        public string RequestBody { get; set; }
        public string NodeId { get; set; }
        public int MaxTryTime { get; set; }// second
        public List<string> AcceptableRsCodes { get; set; }
        public string AsyncQAddress { get; set; }
        public QueueRequestMessageModel QueueRequest { get; set; }
        public bool BypassTrxDate { get; set; } = false;

        public static AsyncRequestSmallInsertModel Set(RequestResponseModel requestResponse, string reqUrl, int reqTimeOut, string asyncTrackerId, string trxIds, string callBackUrl, QueueRequestMessageModel queueRequest, bool bypassTrxDate, int state)
        {
            if (requestResponse == null)
                return null;

            var shouldTry = true;
            if (requestResponse.RequestHeaders.ContainsKey("DisableRetryAsync"))
                bool.TryParse(requestResponse.RequestHeaders["DisableRetryAsync"].First().Split(',', StringSplitOptions.RemoveEmptyEntries).ToSafeString(), out shouldTry);
            else if (requestResponse.StaticValues.ContainsKey("DisableRetryAsync"))
                bool.TryParse(requestResponse.StaticValues["DisableRetryAsync"], out shouldTry);

            var acceptableRsCodes = new List<string>() { };
            if (requestResponse.RequestHeaders.ContainsKey("AcceptableAsyncRsCodes"))
                acceptableRsCodes.AddRange(requestResponse.RequestHeaders["AcceptableAsyncRsCodes"].First().Split(',', StringSplitOptions.RemoveEmptyEntries));
            else if (requestResponse.StaticValues.ContainsKey("AcceptableAsyncRsCodes"))
                acceptableRsCodes.AddRange(requestResponse.StaticValues["AcceptableAsyncRsCodes"].Split(',', StringSplitOptions.RemoveEmptyEntries));
            else
                acceptableRsCodes.AddRange(SystemSettings.RequestManagerOptions.AcceptableAsyncRsCodes.Split(',', StringSplitOptions.RemoveEmptyEntries));

            var maxAsyncTryTime = 0;
            if (shouldTry)
                if (requestResponse.RequestHeaders.ContainsKey("MaxAsyncTryTime"))
                    maxAsyncTryTime = requestResponse.RequestHeaders["MaxAsyncTryTime"].First().ToSafeInt();
                else if (requestResponse.StaticValues.ContainsKey("MaxAsyncTryTime"))
                    maxAsyncTryTime = requestResponse.StaticValues["MaxAsyncTryTime"].ToSafeInt();
                else
                    maxAsyncTryTime = SystemSettings.RequestManagerOptions.MaxAsyncTryTime;

            var asyncQAddress = SystemSettings.RequestManagerOptions.AsyncRequestListenQueueName;
            asyncQAddress = asyncQAddress.Insert(asyncQAddress.IndexOf('?'), $"/{Environment.MachineName}");

            return new AsyncRequestSmallInsertModel
            {
                RequestId = requestResponse.RequestId,
                RequestUrl = reqUrl,
                RequestTimeOut = reqTimeOut,
                ClientId = requestResponse.Client.Id,
                RequestZone = requestResponse.ExecutorZone,
                TrackerId = asyncTrackerId,
                TransactionIds = trxIds,
                ModuleApiId = requestResponse.Module.RequestModuleApi.Id,
                RegistrationDate = requestResponse.RequestDateTime,
                CallbackUrl = callBackUrl,
                RequestBody = requestResponse.RequestBodyBytes.ConvertToString(),
                NodeId = SystemSettings.RequestManagerOptions.RefNumberPrefix,
                MaxTryTime = maxAsyncTryTime,
                AcceptableRsCodes = acceptableRsCodes,
                AsyncQAddress = asyncQAddress,
                QueueRequest = queueRequest,
                BypassTrxDate = bypassTrxDate, 
                State = state
            };
        }

    }

    public sealed class AsyncRequestViewModel
    {
        public string TrackerId { get; set; }
        public string TransactionIds { get; set; }
        public int State { get; set; }//Registered = 0, Complete = 1
        public DateTime RegistrationDate { get; set; }
        public DateTime? CompleteDate { get; set; }
        public string CallbackUrl { get; set; }
        public string RequestId { get; set; }
        public int ClientId { get; set; }
        public QueueExecutorZone RequestZone { get; set; }
        public int ModuleApiId { get; set; }

        public static AsyncRequestViewModel Set(AsyncRequestSmallInsertModel model)
        {
            if (model == null)
                return null;

            return new AsyncRequestViewModel
            {
                TrackerId = model.TrackerId,
                TransactionIds = model.TransactionIds,
                ModuleApiId = model.ModuleApiId,
                RequestId = model.RequestId,
                CallbackUrl = model.CallbackUrl,
                ClientId = model.ClientId,
                RegistrationDate = model.RegistrationDate,
                State = model.State,
                RequestZone = model.RequestZone
            };
        }
    }



    public sealed class AsyncRequestUpdateTrxModel : ITransactionObject
    {
        public int State { get; set; }//Registered = 0, Complete = 1, Failed= 2
        public DateTime? CompleteDate { get; set; }
        public string ResponseBody { get; set; }
        public int? ForceToState { get; set; }//Registered = 0, Complete = 1, Failed = 2, InProgress = 3

    }

    public sealed class AsyncRequestUnCompleteReportModel
    {
        [JsonProperty("TransactionId")]
        public string TransactionId { get; set; }
        [JsonProperty("Response")]
        public Object Response { get; set; }
    }
}
