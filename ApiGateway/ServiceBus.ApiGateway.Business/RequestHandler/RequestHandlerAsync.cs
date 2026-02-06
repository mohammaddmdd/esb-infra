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

namespace ServiceBus.ApiGateway.Business.RequestHandler
{
    public class RequestHandlerAsync : IRequestHandlerAsync
    {
        private readonly ILogger _logger;
        private readonly IRequestManager _requestManager;

        public RequestHandlerAsync(
            ILogger<RequestHandlerAsync> logger,
            IRequestManager requestManager)
        {
            _logger = logger;
            _requestManager = requestManager;
        }

        public async Task<ResponseMessage> HandleAsync(RequestContext requestContext)
        {
            _logger.LogInformation("Start HandlerAsync");

            var requestResponse = (RequestResponseModel)requestContext.RequestResponse;
            if (!SystemSettings.RequestManagerOptions.SupportAsyncRequest)
                throw ServiceBusClientException.AsyncRequestNotSupported();

            if (!SystemSettings.QueueConfiguration.IsQueueEnable)
                throw ServiceBusServerException.ActiveMqIsNotConnected();

            var asyncTrackerId = requestResponse.RequestHeaders.FirstOrDefault(f => f.Key == SystemSettings.RequestManagerOptions.AsyncRequestTrackerIdHeaderName).Value?.FirstOrDefault();
            if (string.IsNullOrEmpty(asyncTrackerId))
                return ResponseMessage.CreateFailed(await _requestManager.GetResultMessageByRsCode(2225), requestResponse.ContentType, HttpStatusCode.BadRequest);

            Dictionary<string, string> staticValues = requestResponse?.StaticValues;
            bool bypassTrxDate = false;
            if (staticValues != null && staticValues.Any(a => a.Key == "BypassTrxDate"))
                bypassTrxDate = bool.TryParse(staticValues["BypassTrxDate"], out bool bypassVal) ? bypassVal : false;


            var validateTrxFormat = await _requestManager.CheckTransactionIdFormat(asyncTrackerId, requestResponse.Client, bypassTrxDate);
            if (!validateTrxFormat.IsSuccess)
                return ResponseMessage.CreateFailed(await _requestManager.GetResultMessageByRsCode(validateTrxFormat.rsCode), requestResponse.ContentType, HttpStatusCode.BadRequest);

            var reqBody = requestResponse.RequestBodyBytes?.ConvertToString();
            if (string.IsNullOrEmpty(reqBody))
                return ResponseMessage.CreateFailed(await _requestManager.GetResultMessageByRsCode(1038), requestResponse.ContentType, HttpStatusCode.BadRequest);


            var validateTrx = await ValidateTrxFormat(requestResponse, reqBody, bypassTrxDate);
            if (validateTrx.RsCode != 1)
                return ResponseMessage.CreateFailed(await _requestManager.GetResultMessageByRsCode(validateTrx.RsCode), requestResponse.ContentType, HttpStatusCode.BadRequest);


            var headers = new Dictionary<string, string>();

            foreach (var item in requestContext.Request.Headers)
                headers.Add(item.Key, item.Value.ToSafeString());

            var callType = requestResponse.HttpRequestCallType;
            requestResponse.HttpRequestCallType = HttpRequestCallType.AsyncCall;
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

            var responseBtmCall = await SendReqToInsertAsyncRequestTable(requestResponse, asyncTrackerId, validateTrx.Result, messageModel, bypassTrxDate, 2);
            if (!responseBtmCall.IsSuccess && responseBtmCall.RsCode != 1)
            {
                _logger.LogWarning($"InsertAsyncReq Failed. BtsRsCode: {responseBtmCall.RsCode}");
                requestResponse.HttpRequestCallType = callType;

                var statusCode = responseBtmCall.RsCode == 804 || responseBtmCall.HttResponse.HttpStatusCode == 408 ? HttpStatusCode.RequestTimeout : HttpStatusCode.BadRequest;

                return ResponseMessage.CreateFailed(await _requestManager.GetResultMessageByRsCode(responseBtmCall.RsCode), requestResponse.ContentType, statusCode);
            }

            await _requestManager.UpdateAsyncRequest(requestResponse, "", 2);
            //  var response = await SendReqToAsyncRequestQueue(messageModel, requestResponse.RequestId, requestResponse.Client.Id);
            ResponseMessage response = ResponseMessage.Create(await _requestManager.GetResultMessageByRsCode(1), null, "application/json");
            requestResponse.HttpRequestCallType = callType;
            return response;
        }

        private async Task<(int RsCode, string Result)> ValidateTrxFormat(RequestResponseModel requestResponse, string reqBody, bool bypassTrxDate)
        {
            try
            {
                _logger.LogInformation("Start ValidateTrxFormat AsyncReq");

                string strTrxIds = string.Empty;

                if (reqBody.TrimStart().StartsWith("["))
                {
                    var requestModels = reqBody.JsonDeserialize<List<TransactionInputJsonModel>>();

                    if (requestModels == null || !requestModels.Any(a => !string.IsNullOrEmpty(a.TransactionId) || !string.IsNullOrEmpty(a.UID)))
                        throw new ArgumentException($"NotFound TrxId In ReqBody");

                    var trxList = new List<string>();

                    foreach (var trx in requestModels.Select(item => !string.IsNullOrEmpty(item.TransactionId) ? item.TransactionId : item.UID))
                    {
                        var validateTrxFormat = await _requestManager.CheckTransactionIdFormat(trx, requestResponse.Client, bypassTrxDate);
                        if (validateTrxFormat.IsSuccess)
                            trxList.Add(trx);
                        else
                        {
                            _logger.LogWarning($"TrxId:{trx} NotValid Format In ReqBody");
                            return (1418, strTrxIds);
                        }
                    }
                    strTrxIds = string.Join(",", trxList);
                }
                else
                {
                    var requestModel = reqBody.JsonDeserialize<TransactionInputJsonModel>();

                    if (requestModel == null || (string.IsNullOrEmpty(requestModel.TransactionId) && string.IsNullOrEmpty(requestModel.UID)))
                        throw new ArgumentException($"NotFound TrxId In ReqBody");

                    var trx = !string.IsNullOrEmpty(requestModel.TransactionId) ? requestModel.TransactionId : requestModel.UID;

                    var validateTrxFormat = await _requestManager.CheckTransactionIdFormat(trx, requestResponse.Client, bypassTrxDate);
                    if (validateTrxFormat.IsSuccess)
                        strTrxIds = trx;
                    else
                    {
                        _logger.LogWarning($"TrxId:{trx} NotValid Format In ReqBody");
                        return (1418, strTrxIds);
                    }
                }

                return (1, strTrxIds);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"IsValidTrxFormat - {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"IsValidTrxFormat - {ex.Message}");
            }

            return (0, string.Empty);
        }

        //private async Task<ResponseMessage> SendReqToAsyncRequestQueue(QueueRequestMessageModel messageModel, string requestId, int clientId)
        //{
        //    _logger.LogInformation("Start SendAsyncReqToQ");

        //    var queueMessage = new ActiveMqProxyMessage
        //    {
        //        MessageBody = messageModel.ToJson(),
        //        DataKind = (int)ProxyReqKind.HttpRequest,
        //        DataKindName = ProxyReqKind.HttpRequest.ToString(),
        //        ClientId = clientId,
        //        RequestId = requestId
        //    };

        //    var queueSendProxy = ActiveMqSendProxyMessage.Create(queueMessage, QueueExecutorZoneManager.Get(ActiveMqQueueName.EsbAsyncRequest), TimeSpan.Zero);

        //    // Bad Nameing: acually send message to asyncrequest queue
        //    var response = await _requestManager.SendingHttpRequestToProxyAsync(queueSendProxy);

        //    response.Content = response.IsSuccessStatusCode
        //        ? EsbResponseBasicModel.Set(await _requestManager.GetResultMessageByRsCode(1)).ToSafeJson()
        //        : EsbResponseBasicModel.Set(await _requestManager.GetResultMessageByRsCode(0)).ToSafeJson();

        //    return response;
        //}

        private async Task<BtsResponseIncludeHttpResponseModel<AsyncRequestViewModel>> SendReqToInsertAsyncRequestTable(RequestResponseModel requestResponse, string asyncTrackerId, string trxIds, QueueRequestMessageModel queueRequestMessageModel, bool bypassTrxDate, int state)
        {
            var serviceUrl = SystemSettings.RequestManagerOptions.BtsAsyncRequestInsertUrl;
            var callbackUrl = requestResponse.RequestHeaders.FirstOrDefault(f => f.Key == SystemSettings.RequestManagerOptions.AsyncRequestCallBackUrlHeaderName).Value?.FirstOrDefault()?.TrimEnd('/');
            var serviceTimeOut = SystemSettings.DispatcherOptions.BtsAsyncTimeout;

            var RequestResponseHeader = queueRequestMessageModel.Headers.SingleOrDefault(a => a.Key == "RequestResponse");
            var RequestResponseHeaderValue = RequestResponseHeader.Value;

            var requestRes = RequestResponseHeaderValue.JsonDeserialize<RequestResponseModel>();
            requestRes.RequestBodyBytes = null;
            RequestResponseHeaderValue = requestRes.ToJson();

            var btsAsyncRequest = AsyncRequestSmallInsertModel.Set(requestResponse, serviceUrl, serviceTimeOut, asyncTrackerId, trxIds, callbackUrl, queueRequestMessageModel, bypassTrxDate, state);
            var btsAsyncResponse = await _requestManager.DirectBtsServiceCallSync<AsyncRequestViewModel>(btsAsyncRequest);

            return btsAsyncResponse;
        }
    }
}