using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.ApiGateway.Core.Business.Models.AsyncInquiry
{
    public class AsyncInquiryRequestDto : BtmRequestModel
    {
        public string TrackerId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public QueueExecutorZone RequestZone { get; set; }
        public int ModuleApiId { get; set; }
        public string HttpMethod { get; set; }
        public string RequestType { get; set; }
        public string ContentType { get; set; }
        public string CallbackUrl { get; set; }
        public List<string> BigFiles { get; set; }
        public List<AsyncInquiryRequestDetailDto> Requests { get; set; } = new List<AsyncInquiryRequestDetailDto>();

        public string NodeId { get; set; }
        public int AsyncInquiryStepCount { get; set; }
        public int MaxTryTime { get; set; }
        public List<string> RetryableRsCodes { get; set; }
        public string AsyncQAddress { get; set; }
        public QueueRequestMessageModel QueueRequest { get; set; }
        public bool BypassTrxDate { get; set; } = false;

        public static AsyncInquiryRequestDto Set(
            RequestResponseModel requestResponse,
            string reqUrl,
            int reqTimeOut,
            string asyncTrackerId,
            string callBackUrl,
            QueueRequestMessageModel queueRequest,
            List<AsyncInquiryRequestDetailDto> requests,
            List<string> bigFiles)
        {
            if (requestResponse == null)
                return null;

            var retryableRsCodes = new List<string>() { };
            if (requestResponse.RequestHeaders.ContainsKey("RetryableRsCodes"))
                retryableRsCodes.AddRange(requestResponse.RequestHeaders["RetryableRsCodes"].First().Split(',', StringSplitOptions.RemoveEmptyEntries));
            else if (requestResponse.StaticValues.ContainsKey("RetryableRsCodes"))
                retryableRsCodes.AddRange(requestResponse.StaticValues["RetryableRsCodes"].Split(',', StringSplitOptions.RemoveEmptyEntries));
            else
                retryableRsCodes.AddRange(SystemSettings.RequestManagerOptions.RetryableRsCodes.Split(',', StringSplitOptions.RemoveEmptyEntries));

            var maxAsyncTryTime = 0;
            if (requestResponse.RequestHeaders.ContainsKey("MaxAsyncTryTime"))
                maxAsyncTryTime = requestResponse.RequestHeaders["MaxAsyncTryTime"].First().ToSafeInt();
            else if (requestResponse.StaticValues.ContainsKey("MaxAsyncTryTime"))
                maxAsyncTryTime = requestResponse.StaticValues["MaxAsyncTryTime"].ToSafeInt();
            else
                maxAsyncTryTime = SystemSettings.RequestManagerOptions.MaxAsyncTryTime;

            var asyncQAddress = SystemSettings.RequestManagerOptions.AsyncRequestListenQueueName;
            asyncQAddress = asyncQAddress.Insert(asyncQAddress.IndexOf('?'), $"/{Environment.MachineName}");

              
            bool bypassTrxDate = false;
            var staticValues = requestResponse?.StaticValues;
            if (staticValues != null && staticValues.Any(a => a.Key == "BypassTrxDate"))
                bypassTrxDate = bool.TryParse(staticValues["BypassTrxDate"], out bool bypassVal) ? bypassVal : false;

            return new AsyncInquiryRequestDto
            {
                RequestId = requestResponse.RequestId,
                RequestUrl = reqUrl,
                RequestTimeOut = reqTimeOut,
                ClientId = requestResponse.Client.Id,
                RequestZone = requestResponse.ExecutorZone,
                TrackerId = asyncTrackerId,
                ModuleApiId = requestResponse.Module.RequestModuleApi.Id,
                RegistrationDate = requestResponse.RequestDateTime,
                CallbackUrl = callBackUrl,
                BigFiles = bigFiles,

                ContentType = requestResponse.ContentType,
                HttpMethod = requestResponse.HttpMethod.ToString(),
                RequestType = requestResponse.RequestType,
                Requests = requests,

                NodeId = SystemSettings.RequestManagerOptions.RefNumberPrefix,
                MaxTryTime = maxAsyncTryTime,
                RetryableRsCodes = retryableRsCodes,
                AsyncQAddress = asyncQAddress,
                QueueRequest = queueRequest,
                BypassTrxDate = bypassTrxDate
            };
        }
    }

    public class AsyncInquiryRequestDetailDto
    {
        public int RefId { get; set; }
        public string Body { get; set; }
    }
}
