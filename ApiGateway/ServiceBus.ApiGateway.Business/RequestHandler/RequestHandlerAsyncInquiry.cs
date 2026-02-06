using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.QueueProvider.Models;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Models.AsyncInquiry;

namespace ServiceBus.ApiGateway.Business.RequestHandler
{
    public class RequestHandlerAsyncInquiry : IRequestHandlerAsyncInquiry
    {
        private readonly ILogger _logger;
        private readonly IRequestManager _requestManager;

        public RequestHandlerAsyncInquiry(
            ILogger<RequestHandlerAsync> logger,
            IRequestManager requestManager)
        {
            _logger = logger;
            _requestManager = requestManager;
        }

        public async Task<ResponseMessage> HandleAsyncInquiry(RequestContext requestContext)
        {
            _logger.LogInformation("Start HandlerAsyncInquiry");

            var requestResponse = (RequestResponseModel)requestContext.RequestResponse;
            if (!SystemSettings.RequestManagerOptions.SupportAsyncInquiryRequest)
                throw ServiceBusClientException.AsyncInquiryRequestNotSupported();

            var asyncTrackerId = requestResponse.RequestHeaders
                .FirstOrDefault(f => f.Key == SystemSettings.RequestManagerOptions.AsyncRequestTrackerIdHeaderName).Value?.FirstOrDefault();
            if (string.IsNullOrEmpty(asyncTrackerId))
                throw new MediatorException("asyncTrackerId could not empty", 2225, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "شناسه رهگیری یافت نشد", ParamName = SystemSettings.RequestManagerOptions.AsyncRequestTrackerIdHeaderName, ParamPath = "Header" } });


            Dictionary<string, string> staticValues = requestResponse?.StaticValues;
            bool bypassTrxDate = false;
            if (staticValues != null && staticValues.Any(a => a.Key == "BypassTrxDate"))
                bypassTrxDate = bool.TryParse(staticValues["BypassTrxDate"], out bool bypassVal) ? bypassVal : false;


            var isOkTacker = await _requestManager.CheckTransactionIdFormat(asyncTrackerId, requestResponse.Client, bypassTrxDate);
            if (!isOkTacker.IsSuccess)
                throw new MediatorException("asyncTrackerId not valid format", isOkTacker.rsCode, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "فرمت شناسه رهگیری صحیح نیست", ParamName = SystemSettings.RequestManagerOptions.AsyncRequestTrackerIdHeaderName, ParamPath = "Header" } });

            var reqs = new List<AsyncInquiryRequestDetailDto>();
            var bigFiles = new List<string>();

            if (requestContext.Request.BigRequest)
            {
                bigFiles = requestContext.Request.LargeFilePaths;
            }
            else
            {
                var reqBody = requestResponse.RequestBodyBytes?.ConvertToString();
                if (string.IsNullOrEmpty(reqBody))
                    throw new MediatorException("input request could not empty", 1038);

                var token = JToken.Parse(reqBody);
                if (token is JArray)
                {
                    if (token.ToList().Any(m => m["RefId"] is null))
                        throw new MediatorException("refId not valid format", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "شناسه مرجع برای تمام آیتم ها اجباری است", ParamName = "RefId", ParamPath = "Body" } });

                    int index = 0;
                    foreach (var item in token.ToList())
                    {
                        int inx = item["RefId"].ToSafeInt();
                        if (inx != index)
                            throw new MediatorException("refId not sequential", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "شناسه مرجع میبایست عددی و منطبق بر شماره آیتم باشد", ParamName = "RefId", ParamPath = "Body" } });

                        reqs.Add(new AsyncInquiryRequestDetailDto { RefId = index, Body = item.ToString() });
                        index++;
                    }
                }
                else
                {
                    reqs.Add(new AsyncInquiryRequestDetailDto { RefId = 0, Body = token.ToString() });
                }
            }


            var headers = new Dictionary<string, string>();

            foreach (var item in requestContext.Request.Headers)
                headers.Add(item.Key, item.Value.ToSafeString());
            var callType = requestResponse.HttpRequestCallType;
            requestResponse.HttpRequestCallType = HttpRequestCallType.AsyncInquiry;
            requestResponse.AsyncPattern = requestResponse.RequestId.EncryptText(SystemSettings.RequestManagerOptions.EsbSymmetricKey);


            headers.Add("RequestResponse", requestResponse.ToJson());
            var messageModel = new QueueRequestMessageModel()
            {
                Body = "",
                CoRelationId = requestContext.Request.Headers.First(h => h.Key == "RequestGUID").Value,
                Headers = headers,
                Method = requestContext.Request.Method,
                Route = requestContext.Request.PathBase + requestContext.Request.Path
            };

            var responseBtsCall = await SendReqToInsertAsyncRequestTable(requestResponse, asyncTrackerId, messageModel, reqs, bigFiles);
            if (!responseBtsCall.IsSuccess && responseBtsCall.RsCode != 1)
            {
                await _requestManager.UpdateAsyncInquiry(requestResponse, "", "", 1);//say mr.TM 
                _logger.LogWarning($"AsyncInquiryReq ForcedToState 1. BtsRsCode: {responseBtsCall.RsCode}");
                requestResponse.HttpRequestCallType = callType;

                return ResponseMessage.CreateFailed(await _requestManager.GetResultMessageByRsCode(responseBtsCall.RsCode), requestResponse.ContentType, HttpStatusCode.BadRequest);
            }

            requestResponse.HttpRequestCallType = callType;
            return responseBtsCall.HttResponse;
        }

        private async Task<BtsResponseIncludeHttpResponseModel<AsyncRequestViewModel>> SendReqToInsertAsyncRequestTable(
            RequestResponseModel requestResponse,
            string asyncTrackerId,
            QueueRequestMessageModel queueRequestMessageModel,
            List<AsyncInquiryRequestDetailDto> requests,
            List<string> bigFiles)
        {
            var serviceUrl = SystemSettings.RequestManagerOptions.BtsAsyncInquiryRequestInsertUrl;
            var callbackUrl = requestResponse.RequestHeaders.FirstOrDefault(f => f.Key == SystemSettings.RequestManagerOptions.AsyncRequestCallBackUrlHeaderName).Value?.FirstOrDefault()?.TrimEnd('/');
            var serviceTimeOut = SystemSettings.DispatcherOptions.BtmTimeout;

            var RequestResponseHeader = queueRequestMessageModel.Headers.SingleOrDefault(a => a.Key == "RequestResponse");
            var RequestResponseHeaderValue = RequestResponseHeader.Value;

            var requestRes = RequestResponseHeaderValue.JsonDeserialize<RequestResponseModel>();
            requestRes.RequestBodyBytes = null;
            RequestResponseHeaderValue = requestRes.ToJson();

            var btmRequest = AsyncInquiryRequestDto.Set(requestResponse, serviceUrl, serviceTimeOut, asyncTrackerId, callbackUrl, queueRequestMessageModel, requests, bigFiles);
            var btmResponse = await _requestManager.DirectBtsServiceCallSync<AsyncRequestViewModel>(btmRequest);

            return btmResponse;
        }
    }
}