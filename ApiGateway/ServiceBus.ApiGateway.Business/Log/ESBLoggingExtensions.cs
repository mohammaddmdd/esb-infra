using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System.Net.Http.Headers;
using System.Text;

namespace ServiceBus.ApiGateway.Business.Log
{
    public static class ESBLoggingExtensions
    {
        private static readonly Action<ILogger, int, Exception> _getModuleEndpointFromDB;
        private static readonly Action<ILogger, int, Exception> _getModuleEndpointFromCache;
        private static readonly Action<ILogger, string, Exception> _getClientFromDB;
        private static readonly Action<ILogger, string, Exception> _getCIFClientFromDBWithNickname;
        private static readonly Action<ILogger, string, Exception> _getClientFromCache;
        private static readonly Action<ILogger, string, Exception> _getCIFClientFromCacheWithNickname;
        private static readonly Action<ILogger, string, Exception> _getBasicAuthClientFromCacheWithNickname;
        private static readonly Action<ILogger, string, ClientModel, Exception> _clientModel;
        private static readonly Action<ILogger, string, ClientModel, Exception> _clientModelWithNickname;
        private static readonly Action<ILogger, string, ClientModel, Exception> _clientModelWithBasicAuth;
        private static readonly Action<ILogger, string, Exception> _getModuleFromDB;
        private static readonly Action<ILogger, string, Exception> _getModuleFromCache;
        private static readonly Action<ILogger, string, string, Exception> _getModulePerApiFromCache;
        private static readonly Action<ILogger, string, ModuleModel, Exception> _moduleModel;
        private static readonly Action<ILogger, int, int, Exception> _getSubscriptionFromDB;
        private static readonly Action<ILogger, int, int, int, SubscriptionModel, Exception> _subscriptionModel;
        private static readonly Action<ILogger, int, int, Exception> _getSubscriptionFromCache;
        private static readonly Action<ILogger, int, int, int, Exception> _getSubscriptionPerApiFromCache;
        private static readonly Action<ILogger, int, int, int, Exception> _removeSubscriptionPerApiFromCache;
        private static readonly Action<ILogger, string, int, Exception> _getScopeApiSubscriptionFromCache;
        private static readonly Action<ILogger, DispatcherMessage, string, Exception> _dispatcherMessageInfo;
        private static readonly Action<ILogger, string, Exception> _callEndpoint;
        private static readonly Action<ILogger, string, int, Exception> _getEndpointResponse;
        private static readonly Action<ILogger, string, MediaTypeHeaderValue, ICollection<string>, HttpHeaderValueCollection<StringWithQualityHeaderValue>, string, string, Exception> _setHttpRequestToCallEndpoint;
        private static readonly Action<ILogger, Exception> _usingTrustCertificate;
        private static readonly Action<ILogger, Exception> _usingExactCertificate;
        private static readonly Action<ILogger, Exception> _usingNoCertificate;
        private static readonly Action<ILogger, Exception> _noCertificateUploaded;
        private static readonly Action<ILogger, Exception> _asyncHandleRequestMessage;
        private static readonly Action<ILogger, Exception> RpcHandleRequestMessage;
        private static readonly Action<ILogger, ResponseMessage, Exception> _rpcResponseMessageSendToQueue;
        private static readonly Action<ILogger, ResponseMessage, string, Exception> _asyncResponseMessageSendToQueue;
        private static readonly Action<ILogger, RequestMessage, string, Exception> _asyncRequestMessageSendToQueue;
        private static readonly Action<ILogger, ResponseMessage, Exception> _getAsyncResponseMessage;
        private static readonly Action<ILogger, ResponseMessage, Exception> _getHttpResponseMessage;
        private static readonly Action<ILogger, Exception> _httpRequestHandlerSendDispatcherMessage;
        private static readonly Action<ILogger, Exception> _encryptContentOfResponseMessageStart;
        private static readonly Action<ILogger, Exception> _signContentOfResponseMessageStart;
        private static readonly Action<ILogger, DispatcherMessage, string, Exception> _rpcRequestMessageSendToQueue;
        private static readonly Action<ILogger, ResponseMessage, Exception> _getRPCResponseMessage;
        private static readonly Action<ILogger, string, Exception> _requestMessageHandlerError;
        private static readonly Action<ILogger, string, Exception> _mediatorProcessStart;
        private static readonly Action<ILogger, string, Exception> _mediatorProcessEnd;
        private static readonly Action<ILogger, string, Exception, Exception> _mediatorException;
        private static readonly Action<ILogger, Exception> _getResultMessageAsync;
        private static readonly Action<ILogger, Exception> _getThirdPartyMsgAsync;
        private static readonly Action<ILogger, string, Exception> _mediatorNotFound;
        private static readonly Action<ILogger, string, Exception> _mediatorLogInput;
        private static readonly Action<ILogger, string, int, Exception> _transactionIdGenerated;
        private static readonly Action<ILogger, string, Exception> _endpointReturnedHtmlResponse;
        private static readonly Action<ILogger, string, Exception, Exception> _manageQueueRetryException;
        private static readonly Action<ILogger, string, Exception, Exception> _manageQueueTimeoutException;
        private static readonly Action<ILogger, string, Exception, Exception> _manageQueueFinalException;
        private static readonly Action<ILogger, string, Exception> _manageQueueInfo;
        private static readonly Action<ILogger, object, Exception> _dispatcherInfo;
        private static readonly Action<ILogger, string, Exception> _dispatcherWarning;
        private static readonly Action<ILogger, string, Exception, Exception> _dispatcherException;
        private static readonly Action<ILogger, string, Exception> _incomingHttpRequestBody;
        private static readonly Action<ILogger, string, Exception> _httpReuestUrl;
        private static readonly Action<ILogger, string, Exception> _httpReuestUrlWithoutMediator;
        private static readonly Action<ILogger, string, Exception> _httpRequestBody;
        private static readonly Action<ILogger, string, Exception> _httpResponseBody;
        private static readonly Action<ILogger, string, Exception> _endPointResponse;
        private static readonly Action<ILogger, string, Exception> _outcomingHttpResponseBody;
        private static readonly Action<ILogger, string, Exception> _httpRequestInfo;
        private static readonly Action<ILogger, string, Exception, Exception> _httpRequestException;
        private static readonly Action<ILogger, string, Exception> _queueRequestBody;
        private static readonly Action<ILogger, Exception> _decryptRequestBodyStart;
        private static readonly Action<ILogger, string, Exception> _outcomingHttpResponseHeader;
        private static readonly Action<ILogger, string, Exception> _httpResponseHeader;
        private static int _prefixEventId = 0;

        static ESBLoggingExtensions()
        {
            _getModuleEndpointFromDB = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 1, "GetModuleEndpointFromDB"),
                "Getting ModuleEndpoint({ModuleEndpointId}) from DB");

            _getClientFromDB = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 2, "GetClientFromDB"),
                "Getting Client({ApiKey}) from DB");

            _clientModel = LoggerMessage.Define<string, ClientModel>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 3, "ClientModel"),
                "Client({ApiKey}) is {@ClientModel}");

            _getModuleFromDB = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 4, "GetModuleFromDB"),
                "Getting Module({ModuleSection}) from DB");

            _moduleModel = LoggerMessage.Define<string, ModuleModel>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 5, "ModuleModel"),
                "Module({ModuleSection}) is {@ModuleModel}");

            _getSubscriptionFromDB = LoggerMessage.Define<int, int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 6, "GetSubscriptionFromDB"),
                "Getting Subscription({ ModuleId},{ ClientId}) from DB");

            _subscriptionModel = LoggerMessage.Define<int, int, int, SubscriptionModel>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 7, "SubscriptionModel"),
                "Subscription({ModuleId},{ModuleApiId},{ClientId}) is {@SubscriptionModel}");

			_getClientFromCache = LoggerMessage.Define<string>(
				LogLevel.Trace,
				new EventId(_prefixEventId + 8, "GetClientFromCache"),
				"Getting Client({ApiKey}) from cache");

            _getModuleFromCache = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 9, "GetModuleFromCache"),
                "Getting Module({ModuleSection}) from cache");

            _getSubscriptionFromCache = LoggerMessage.Define<int, int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 10, "GetSubscriptionFromCache"),
                "Getting Subscription({ModuleId},{ClientId}) from cache");

            _getModuleEndpointFromCache = LoggerMessage.Define<int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 11, "GetModuleEndpointFromCache"),
                "Getting ModuleEndpoint({ModuleEndpointId}) from cache");

            _dispatcherMessageInfo = LoggerMessage.Define<DispatcherMessage, string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 12, "DispatcherMessageInfo"),
                "DispatcherMessage info is: {@DispatcherMessage} and body is: {dispatcherMessageBody}");

            _callEndpoint = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 13, "CallEndpoint"),
                "Call endPoint.Uri:{EndPonitUri}");

            _getEndpointResponse = LoggerMessage.Define<string, int>(
                LogLevel.Information,
                new EventId(_prefixEventId + 14, "GetEndpointResponse"),
                "Get endPoint response.Response:{EndPointResponse} # StatusCode:{EndPointStatusCode}");

            _setHttpRequestToCallEndpoint = LoggerMessage.Define<string, MediaTypeHeaderValue, ICollection<string>, HttpHeaderValueCollection<StringWithQualityHeaderValue>, string, string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 15, "SetHttpRequestToCallEndpoint"),
                "HttpRequest was set.Uri:{EndPointRequestUri} # ContentType:{EndPointRequestContentType} # "
                + "ContentEncoding:{EndPointRequestContentEncoding} # AcceptEncoding:{EndPointRequestAcceptEncoding} # "
                + "{EndPointRequestHeadersLogs} # Body:{EndPointRequestBody}");

            _usingTrustCertificate = LoggerMessage.Define(
                LogLevel.Debug,
                new EventId(_prefixEventId + 16, "UsingTrustCertificate"),
                "Using Trust certificates");

            _usingExactCertificate = LoggerMessage.Define(
              LogLevel.Debug,
              new EventId(_prefixEventId + 17, "UsingExactCertificate"),
              "Using Exact Certificate and Comparing certificates");

            _noCertificateUploaded = LoggerMessage.Define(
             LogLevel.Debug,
             new EventId(_prefixEventId + 18, "NoCertificateUploaded"),
             "No Certificate has been uploaded");

            RpcHandleRequestMessage = LoggerMessage.Define(
                LogLevel.Debug,
                new EventId(_prefixEventId + 19, "RPCHandleRequestMessage"),
                "Handling RPC for RequestMessage");

            _asyncHandleRequestMessage = LoggerMessage.Define(
               LogLevel.Debug,
               new EventId(_prefixEventId + 20, "AsyncHandleRequestMessage"),
               "Handling Async for RequestMessage");

            _rpcResponseMessageSendToQueue = LoggerMessage.Define<ResponseMessage>(
                LogLevel.Information,
                new EventId(_prefixEventId + 21, "PRCResponseMessageSendToQueue"),
                "ResponseMessage:{@ResponseMessage} was sent to RPCQueue.");

            _asyncResponseMessageSendToQueue = LoggerMessage.Define<ResponseMessage, string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 22, "AsyncResponseMessageSendToQueue"),
                "ResponseMessage:{@ResponseMessage} was sent to Queue:{QueueName}.");

            _asyncRequestMessageSendToQueue = LoggerMessage.Define<RequestMessage, string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 23, "AsyncRequestMessageSendToQueue"),
                "AsyncRequestHandler sent RequestMessage to queue: {@RequestMessage} and the body is: {RequestMessageString}");

            _getAsyncResponseMessage = LoggerMessage.Define<ResponseMessage>(
                LogLevel.Information,
                new EventId(_prefixEventId + 24, "GetAsyncResponseMessage"),
                "Get ResponseMessage:{@ResponseMessage}");

            _getHttpResponseMessage = LoggerMessage.Define<ResponseMessage>(
                LogLevel.Information,
                new EventId(_prefixEventId + 25, "GetHttpResponseMessage"),
                "Get ResponseMessage:{@ResponseMessage}");

            _httpRequestHandlerSendDispatcherMessage = LoggerMessage.Define(
                LogLevel.Debug,
                new EventId(_prefixEventId + 26, "HttpRequesthandlerSendDispatcherMessage"),
                "HttpSyncRequesthandler sent DispatcherMessage");

            _encryptContentOfResponseMessageStart = LoggerMessage.Define(
                LogLevel.Debug,
                new EventId(_prefixEventId + 27, "EncryptContentOfResponseMessageStart"),
                "Encrypt ResponseMessage.Content started");

            _signContentOfResponseMessageStart = LoggerMessage.Define(
               LogLevel.Debug,
               new EventId(_prefixEventId + 28, "SignContentOfResponseMessageStart"),
               "Sign ResponseMessage.Content started");

            _rpcRequestMessageSendToQueue = LoggerMessage.Define<DispatcherMessage, string>(
               LogLevel.Information,
               new EventId(_prefixEventId + 29, "RPCRequestMessageSendToQueue"),
               "ToBeQueuedSyncRequestHandler sent RequestMessage to queue: {@RequestMessage} and the body is: {RequestMessageString}");

            _getRPCResponseMessage = LoggerMessage.Define<ResponseMessage>(
                LogLevel.Information,
                new EventId(_prefixEventId + 30, "GetRPCResponseMessage"),
                "Get ResponseMessage:{@ResponseMessage}");

            _requestMessageHandlerError = LoggerMessage.Define<string>(
                LogLevel.Error,
                new EventId(_prefixEventId + 31, "RequestMessageHandlerError"),
                "{Message}");

            _mediatorProcessStart = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 32, "MediatorProcessStart"),
                "{MediatorName} process started");

            _usingNoCertificate = LoggerMessage.Define(
                LogLevel.Debug,
                new EventId(_prefixEventId + 33, "UsingNoCertificate"),
                "Using No Certificate");

            _getResultMessageAsync = LoggerMessage.Define(
                LogLevel.Trace,
                new EventId(_prefixEventId + 34, "GetResultMessageAsync"),
                "Get Result-Messages Async");

            _getCIFClientFromCacheWithNickname = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 35, "GetCIFClientFromCacheWithNickname"),
                "Getting CIF Client({Nickname}) from cache");

            _getBasicAuthClientFromCacheWithNickname = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 35, "GetBasicAuthClientFromCacheWithNickname"),
                "Getting BasicAuth Client({Nickname}) from cache");

            _getCIFClientFromDBWithNickname = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 36, "GetCIFClientFromDB"),
                "Getting CIF Client({ApiKey}) from DB");

            _clientModelWithNickname = LoggerMessage.Define<string, ClientModel>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 37, "ClientModel"),
                "Client({Nickname}) is {@ClientModel}");

            _mediatorProcessEnd = LoggerMessage.Define<string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 38, "MediatorProcessEnd"),
                "{MediatorName} process ended");

            _mediatorException = LoggerMessage.Define<string, Exception>(
                LogLevel.Error,
                new EventId(_prefixEventId + 39, "MediatorException"),
                "{MediatorName} exception occured: {@Exception}");

            _mediatorNotFound = LoggerMessage.Define<string>(
                LogLevel.Error,
                new EventId(_prefixEventId + 40, "MediatorNotFound"),
                "{MediatorName} not found");

            _mediatorLogInput = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 41, "MediatorLogInput"),
                "Mediator input Content:{mediatorInput}");

            _clientModelWithBasicAuth = LoggerMessage.Define<string, ClientModel>(
               LogLevel.Information,
               new EventId(_prefixEventId + 42, "ClientModel"),
               "Client({BasicAuthUsername}) is {@ClientModel}");

            _transactionIdGenerated = LoggerMessage.Define<string, int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 43, "TransactionId"),
                "TransactionId ({TransactionId}) generated for Client Id ({ClientId})");

            _endpointReturnedHtmlResponse = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 44, "EndpointReturnedHtmlResponse"),
                "Endpoint Returned Html Response:{HttpResponse}");


            _manageQueueRetryException = LoggerMessage.Define<string, Exception>(
                LogLevel.Error,
                new EventId(_prefixEventId + 45, "ManageQueueRetryException"),
                "Manage Queue Retry Exception:{RetryExceptionMessage}"
               + "exception occured: {@Exception}");

            _manageQueueTimeoutException = LoggerMessage.Define<string, Exception>(
                LogLevel.Error,
                new EventId(_prefixEventId + 46, "ManageQueueTimeoutException"),
                "Manage Queue Timeout Exception:{TimeoutExceptionMessage}"
                + "exception occured: {@Exception}");

            _manageQueueFinalException = LoggerMessage.Define<string, Exception>(
                LogLevel.Error,
                new EventId(_prefixEventId + 47, "ManageQueueFinalException"),
                "Manage Queue Final Exception:{FinalExceptionMessage}"
                + "exception occured: {@Exception}");

            _manageQueueInfo = LoggerMessage.Define<string>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 48, "Queue Information"),
                "Queue Information:{ManageQueueInfo}");

            _dispatcherInfo = LoggerMessage.Define<object>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 49, "Dispatcher Info"),
                "Dispatcher Info:{ManageDispatcherInfo}");

            _dispatcherException = LoggerMessage.Define<string, Exception>(
                LogLevel.Error,
                new EventId(_prefixEventId + 50, "ManageDispatcherException"),
                "Manage Dispatcher Exception Message:{ManageDispatcherException}"
                + "exception occured: {@Exception}");

            _incomingHttpRequestBody = LoggerMessage.Define<string>(
               LogLevel.Information,
               new EventId(_prefixEventId + 51, "IncomingHttpRequestBody"),
               "Incoming Http Request Body:{IncomingHttpRequestBody}");

            _httpReuestUrl = LoggerMessage.Define<string>(
            LogLevel.Information,
            new EventId(_prefixEventId + 52, "httpRequestUrl"),
            "Http Request Url:{httpReuqestUrl}");

            _httpRequestBody = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 53, "httpRequestBody"),
                "Http Request Body:{httpRequestBody}");

            _httpResponseBody = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 54, "httpResponseBody"),
                "Http Response Body{httpResponseBody}");

            _endPointResponse = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 55, "endPointResponse"),
                "EndPoint Response:{endPointResponse}");

            _httpRequestInfo = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 56, "SendHttpRequest"),
                "HttpRequest info:{sendHttpRequest}");

            _httpRequestException = LoggerMessage.Define<string, Exception>(
               LogLevel.Error,
               new EventId(_prefixEventId + 57, "HttpRequestException"),
               "{httpRequestException} exception occured: {@Exception}");

            _outcomingHttpResponseBody = LoggerMessage.Define<string>(
               LogLevel.Information,
               new EventId(_prefixEventId + 58, "OutcomingHttpResponseBody"),
               "Outcoming Http Response Body:{OutcomingHttpResponseBody}");

            _httpReuestUrlWithoutMediator = LoggerMessage.Define<string>(
           LogLevel.Information,
           new EventId(_prefixEventId + 59, "HttpReuestUrlWithoutMediator"),
           "Http Request Url Without Mediator:{httpReuqestUrl}");

            _getThirdPartyMsgAsync = LoggerMessage.Define(
                LogLevel.Trace,
                new EventId(_prefixEventId + 60, "GetThirdPartyMsgAsync"),
                "Get Third Party Msg Async");

            _getModulePerApiFromCache = LoggerMessage.Define<string, string>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 61, "GetModulePerApiFromCache"),
                "Getting ModulePerApi(absolutePath:{absolutePath} ,soapAction:{soapAction}) from cache");

            _getSubscriptionPerApiFromCache = LoggerMessage.Define<int, int, int>(
                LogLevel.Trace,
                new EventId(_prefixEventId + 62, "GetSubscriptionPerApiFromCache"),
                "Getting SubscriptionPerApi(ModuleId:{ModuleId},moduleApiId:{moduleApiId},ClientId:{ClientId}) from cache");

            _queueRequestBody = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(_prefixEventId + 63, "queueRequestBody"),
                "Queue Request Body:{queueRequestBody}");

            _dispatcherWarning = LoggerMessage.Define<string>(
                LogLevel.Warning,
                new EventId(_prefixEventId + 64, "DispatcherWarning"),
                "{DispatcherWarning}");

            _decryptRequestBodyStart = LoggerMessage.Define(
                LogLevel.Debug,
                new EventId(_prefixEventId + 65, "DecryptRequestBodyStart"),
                "Dec ReqBody started");

            _outcomingHttpResponseHeader = LoggerMessage.Define<string>(
               LogLevel.Information,
               new EventId(_prefixEventId + 66, "OutcomingHttpResponseHeader"),
               "Outcoming Http Response Header:{OutcomingHttpResponseHeader}");

            _httpResponseHeader = LoggerMessage.Define<string>(
               LogLevel.Information,
               new EventId(_prefixEventId + 67, "httpResponseHeaders"),
               "ResponseHeaders:{ResponseHeaders}");

            _removeSubscriptionPerApiFromCache = LoggerMessage.Define<int, int, int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 68, "RemoveSubscriptionPerApiFromCache"),
                "Removing SubscriptionPerApi(ModuleId:{ModuleId},moduleApiId:{moduleApiId},ClientId:{ClientId}) from cache");

            _getScopeApiSubscriptionFromCache = LoggerMessage.Define<string, int>(
                LogLevel.Debug,
                new EventId(_prefixEventId + 69, "GetScopeModuleApiSubscriptionFromCache"),
                "Getting ScopeModuleApiSubscription(ScopeName:{scope},moduleApiId:{moduleApiId}) from cache");
        }

        public static void GetModuleEndpointFromDB(this ILogger logger, int moduleEndpointId)
        {
            _getModuleEndpointFromDB(logger, moduleEndpointId, null);
        }

        public static void GetClientFromDB(this ILogger logger, string apiKey)
        {
            _getClientFromDB(logger, apiKey, null);
        }

        public static void GetCIFClientFromDBWithNickname(this ILogger logger, string nickname)
        {
            _getCIFClientFromDBWithNickname(logger, nickname, null);
        }

        public static void ClientModel(this ILogger logger, string apiKey, ClientModel client)
        {
            _clientModel(logger, apiKey, client, null);
        }

        public static void ClientModelWithNickname(this ILogger logger, string nickname, ClientModel client)
        {
            _clientModelWithNickname(logger, nickname, client, null);
        }

        public static void GetModuleFromDB(this ILogger logger, string moduleSection)
        {
            _getModuleFromDB(logger, moduleSection, null);
        }

        public static void ModuleModel(this ILogger logger, string moduleSection, ModuleModel module)
        {
            _moduleModel(logger, moduleSection, module, null);
        }

        public static void GetSubscriptionFromDB(this ILogger logger, int moduleId, int clientId)
        {
            _getSubscriptionFromDB(logger, moduleId, clientId, null);
        }

        public static void SubscriptionModel(this ILogger logger, int moduleId, int moduleApiId, int clientId, SubscriptionModel subscriptionModel)
        {
            _subscriptionModel(logger, moduleId, moduleApiId, clientId, subscriptionModel, null);
        }

        public static void GetClientFromCache(this ILogger logger, string apiKey)
        {
            _getClientFromCache(logger, apiKey, null);
        }

        public static void GetCIFClientFromCacheWithNickname(this ILogger logger, string nickname)
        {
            _getCIFClientFromCacheWithNickname(logger, nickname, null);
        }

        public static void GetBasicAuthClientFromCacheWithNickname(this ILogger logger, string nickname)
        {
            _getBasicAuthClientFromCacheWithNickname(logger, nickname, null);
        }

        public static void GetModuleFromCache(this ILogger logger, string moduleSection)
        {
            _getModuleFromCache(logger, moduleSection, null);
        }

        public static void GetModulePerApiFromCache(this ILogger logger, string absolutePath, string soapAction, LogState? logState)
        {
            //_getModulePerApiFromCache(logger, absolutePath, soapAction, null, logState);
            logger.LogWithState(
                message: $"Getting ModulePerApi(absolutePath:{absolutePath} ,soapAction:{soapAction}) from cache",
                eventId: new EventId(_prefixEventId + 61, "GetModulePerApiFromCache"),
                logState: logState);
        }

        public static void GetSubscriptionFromCache(this ILogger logger, int moduleId, int clientId)
        {
            _getSubscriptionFromCache(logger, moduleId, clientId, null);
        }

        public static void GetSubscriptionPerApiFromCache(this ILogger logger, int moduleId, int moduleApiId, int clientId)
        {
            _getSubscriptionPerApiFromCache(logger, moduleId, moduleApiId, clientId, null);
        }

        public static void RemoveSubscriptionPerApiFromCache(this ILogger logger, int moduleId, int moduleApiId, int clientId)
        {
            _removeSubscriptionPerApiFromCache(logger, moduleId, moduleApiId, clientId, null);
        }

        public static void GetScopeModuleApiSubscriptionFromCache(this ILogger logger, string scope, int moduleApiId)
        {
            _getScopeApiSubscriptionFromCache(logger, scope, moduleApiId, null);
        }

        public static void GetModuleEndpointFromCache(this ILogger logger, int moduleEndpointId)
        {
            _getModuleEndpointFromCache(logger, moduleEndpointId, null);
        }

        public static void DispatcherMessageInfo(this ILogger logger, DispatcherMessage dispatcherMessage, List<string> noLogItems)
        {
            string dispatcherMessageBody = dispatcherMessage.BodyBytes.GetRequestBodyLogMessage(noLogItems, dispatcherMessage.ContentType);
            _dispatcherMessageInfo(logger, dispatcherMessage, dispatcherMessageBody, null);
        }

        public static void CallEndpoint(this ILogger logger, string endPonitUri, List<string> noLogItems)
        {
            _callEndpoint(logger, endPonitUri.RemoveQueryStringKeys(noLogItems), null);
        }

        public static void GetEndpointResponse(this ILogger logger, string endPointResponse, int endPointStatusCode)
        {
            _getEndpointResponse(logger, endPointResponse, endPointStatusCode, null);
        }

        public static void SetHttpRequestToCallEndpoint(this ILogger logger, HttpRequestMessage httpRequestMessage, byte[] endPointRequestBody, List<string> nologItems)
        {
            string bodyLogMessage =
                endPointRequestBody.GetEndpointBodyLogMessage(nologItems, httpRequestMessage.Content?.Headers.ContentType?.MediaType);

            var endPointRequestUri = $"{httpRequestMessage.RequestUri}-{httpRequestMessage.Method}".RemoveQueryStringKeys(nologItems);

            List<string> endPointRequestHeadersLogs =
                httpRequestMessage.Headers.Select(h => h.Key + ": " + string.Join(",", h.Value)).ToList();

            _setHttpRequestToCallEndpoint(
                logger,
                endPointRequestUri,
                httpRequestMessage.Content?.Headers.ContentType,
                httpRequestMessage.Content?.Headers.ContentEncoding,
                httpRequestMessage.Headers.AcceptEncoding,
                string.Join(" # ", endPointRequestHeadersLogs),
                bodyLogMessage, null);
        }

        public static void UsingExactCertificate(this ILogger logger)
        {
            _usingExactCertificate(logger, null);
        }

        public static void UsingTrustCertificate(this ILogger logger)
        {
            _usingTrustCertificate(logger, null);
        }

        public static void UsingNoCertificate(this ILogger logger)
        {
            _usingNoCertificate(logger, null);
        }

        public static void NoCertificateUploaded(this ILogger logger)
        {
            _noCertificateUploaded(logger, null);
        }

        public static void RPCHandleRequestMessage(this ILogger logger)
        {
            RpcHandleRequestMessage(logger, null);
        }

        public static void AsyncHandleRequestMessage(this ILogger logger)
        {
            _asyncHandleRequestMessage(logger, null);
        }

        public static void RPCResponseMessageSendToQueue(this ILogger logger, ResponseMessage responseMessage)
        {
            _rpcResponseMessageSendToQueue(logger, responseMessage, null);
        }

        public static void AsyncResponseMessageSendToQueue(this ILogger logger, ResponseMessage responseMessage, string queueName)
        {
            _asyncResponseMessageSendToQueue(logger, responseMessage, queueName, null);
        }

        public static void AsyncRequestMessageSendToQueue(this ILogger logger, RequestMessage requestMessage, List<string> noLogItems)
        {
            string body = requestMessage.BodyBytes.GetRequestBodyLogMessage(noLogItems, requestMessage.ContentType);
            _asyncRequestMessageSendToQueue(logger, requestMessage, body, null);
        }

        public static void GetAsyncResponseMessage(this ILogger logger, ResponseMessage responseMessage)
        {
            _getAsyncResponseMessage(logger, responseMessage, null);
        }

        public static void GetHttpResponseMessage(this ILogger logger, ResponseMessage responseMessage)
        {
            _getHttpResponseMessage(logger, responseMessage, null);
        }

        public static void HttpRequestHandlerSendDispatcherMessage(this ILogger logger , LogState? logState)
        {
            //_httpRequestHandlerSendDispatcherMessage(logger, null);
            logger.LogWithState(
                    message: "HttpSyncRequesthandler sent DispatcherMessage",
                    eventId: new EventId(_prefixEventId + 26, "HttpRequesthandlerSendDispatcherMessage"),
                    logState: logState);
        }

        public static void DecryptRequestBodyStart(this ILogger logger , LogState? logState)
        {
            //_decryptRequestBodyStart(logger, null);
            logger.LogWithState(
                message: "Dec ReqBody started",
                eventId: new EventId(_prefixEventId + 65, "DecryptRequestBodyStart"),
                logState: logState);
        }

        public static void EncryptContentOfResponseMessageStart(this ILogger logger)
        {
            _encryptContentOfResponseMessageStart(logger, null);
        }

        public static void SignContentOfResponseMessageStart(this ILogger logger)
        {
            _signContentOfResponseMessageStart(logger, null);
        }

        public static void GetRPCResponseMessage(this ILogger logger, ResponseMessage responseMessage)
        {
            _getRPCResponseMessage(logger, responseMessage, null);
        }

        public static void RPCRequestMessageSendToQueue(this ILogger logger, DispatcherMessage requestMessage, List<string> noLogItems)
        {
            var body = requestMessage.BodyBytes.GetRequestBodyLogMessage(noLogItems, requestMessage.ContentType);
            _rpcRequestMessageSendToQueue(logger, requestMessage, body, null);
        }

        public static void RequestMessageHandlerError(this ILogger logger, Exception exception)
        {
            _requestMessageHandlerError(logger, exception.Message, exception);
        }

        public static void MediatorProcessStart(this ILogger logger, string mediatorName, LogState? logState)
        {
            //_mediatorProcessStart(logger, mediatorName, null);

            logger.LogWithState(
                message: $"{mediatorName} process started",
                eventId: new EventId(_prefixEventId + 32, "MediatorProcessStart"),
                logState: logState);
        }

        public static void MediatorProcessEnd(this ILogger logger, string mediatorName, LogState? logState)
        {
            //_mediatorProcessEnd(logger, mediatorName, null);

            logger.LogWithState(
                message: $"{mediatorName} process ended",
                eventId: new EventId(_prefixEventId + 38, "MediatorProcessEnd"),
                logState: logState);
        }

        public static void MediatorException(this ILogger logger, string mediatorName, Exception exception, Exception _exception = null)
        {
            _mediatorException(logger, mediatorName, exception, null);
        }

        public static void GetResultMessagesAsync(this ILogger logger)
        {
            _getResultMessageAsync(logger, null);
        }
        public static void GetThirdPartyMsgAsync(this ILogger logger)
        {
            _getThirdPartyMsgAsync(logger, null);
        }

        public static void MediatorNotFound(this ILogger logger, string mediatorName)
        {
            _mediatorNotFound(logger, mediatorName, null);
        }

        public static void MediatorLogInput(this ILogger logger, string mediatorInput)
        {
            _mediatorLogInput(logger, mediatorInput, null);
        }

        public static void ClientModelWithBasicAuth(this ILogger logger, string nickname, ClientModel client)
        {
            _clientModelWithBasicAuth(logger, nickname, client, null);
        }

        public static void TransactionIdGenerated(this ILogger logger, string transactionId, int clientId)
        {
            _transactionIdGenerated(logger, transactionId, clientId, null);
        }

        public static void EndpointReturnedHtmlResponse(this ILogger logger, string httpResponse)
        {
            _endpointReturnedHtmlResponse(logger, httpResponse, null);
        }

        public static void ManageQueueRetryException(this ILogger logger, string retryExceptionMessage, Exception exception, Exception _exception = null)
        {
            _manageQueueRetryException(logger, retryExceptionMessage, exception, _exception);
        }

        public static void ManageQueueTimeoutException(this ILogger logger, string timeoutExceptionMessage, Exception exception = null, Exception _exception = null)
        {
            _manageQueueTimeoutException(logger, timeoutExceptionMessage, exception, _exception);
        }

        public static void ManageQueueFinalException(this ILogger logger, string finalExceptionMessage, Exception exception, Exception _exception = null)
        {
            _manageQueueFinalException(logger, finalExceptionMessage, exception, _exception);
        }

        public static void ManageQueueInfo(this ILogger logger, string queueInfo)
        {
            _manageQueueInfo(logger, queueInfo, null);
        }

        public static void ManageDispatcherInfo(this ILogger logger, object dispatcherInfo, LogState? logState)
        {
            //_dispatcherInfo(logger, dispatcherInfo, null);
            logger.LogWithState(
                message: $"Dispatcher Info:{dispatcherInfo.ToSafeJson()}",
                eventId: new EventId(_prefixEventId + 49, "Dispatcher Info"),
                logState: logState);
        }

        public static void ManageDispatcherException(this ILogger logger, string dispatcherExceptionMessage, Exception exception = null, Exception _exception = null)
        {
            _dispatcherException(logger, dispatcherExceptionMessage, exception, _exception);
        }
        public static void ManageDispatcherWarning(this ILogger logger, string warning)
        {
            _dispatcherWarning(logger, warning, null);
        }
        public static void IncomingHttpRequestBody(this ILogger logger, DispatcherMessage model)
        {
            string content = "";
            if (!string.IsNullOrEmpty(model.ContentType) && model.ContentType.Contains("multipart/form-data"))
                content = "multipart/form-data";
            else if (model.IsRequestBigSize())
                content = "BigData";
            else
            {
                content = model.Body;
                if (model.ModuleApiRegexs != null && model.ModuleApiRegexs.Any())
                    content = content.ReadyToLog(model.ModuleApiRegexs?.Where(w => w.LogPort == ModuleApiLogPort.IncomingHttpRequestBody).ToList(), model.ContentType);
                else
                    content = content.GetRequestBodyLogMessage(model.LogOptions.NoLogItems, model.ContentType);
            }
            model.RequestResponse.IncomingHttpRequestBody = content;
            //_incomingHttpRequestBody(logger, content, null);
            logger.LogWithState(
                message: $"Incoming Http Request Body:{content}",
                eventId: new EventId(_prefixEventId + 51, "IncomingHttpRequestBody"),
                logState: model.RequestResponse.Module.RequestModuleApi.RequestBodyLogState);
        }

        public static void HttpRequestUrl(this ILogger logger, DispatcherMessage model)
        {
            string content = model.EndPointModel.GetEndPointUri(model.ModuleType).ToString();

            if (model.GetMediatorRegexs() != null && model.GetMediatorRegexs().Any())
                content = content.ReadyToLog(model.GetMediatorRegexs()?.Where(w => w.LogPort == MediatorLogPort.HttpRequestUrl).ToList());
            else
                content = content.RemoveQueryStringKeys(model.LogOptions.NoLogItems);
            //_httpReuestUrl(logger, content, null);

            logger.LogWithState(
                message: $"Http Request Url:{content}",
                eventId: new EventId(_prefixEventId + 52, "httpRequestUrl"),
                logState: model.RequestResponse?.Module?.RequestModuleApi?.LogState);

        }
        public static void HttpRequestUrlWithoutMediator(this ILogger logger, DispatcherMessage model)
        {
            string content = model.EndPointModel.GetEndPointUri(model.ModuleType).ToString();

            if (model.ModuleApiRegexs != null && model.ModuleApiRegexs.Any())
                content = content.ReadyToLog(model.ModuleApiRegexs?.Where(w => w.LogPort == ModuleApiLogPort.HttpRequestUrl).ToList(), model.ContentType);
            else
                content = content.RemoveQueryStringKeys(model.LogOptions.NoLogItems);
            //_httpReuestUrlWithoutMediator(logger, content, null);

            logger.LogWithState(
                message: $"Http Request Url Without Mediator:{content}",
                eventId: new EventId(_prefixEventId + 59, "HttpReuestUrlWithoutMediator"),
                logState: model.RequestResponse?.Module?.RequestModuleApi?.LogState);
        }

        public static void HttpRequestBody(this ILogger logger, DispatcherMessage model)
        {
            var content = string.Empty;
            try
            {
                content = string.IsNullOrEmpty(model.X_Www_Form_Urlencoded_Content) ? model.SecondaryBodyBytes?.ConvertToString() : model.X_Www_Form_Urlencoded_Content;
                if (string.IsNullOrEmpty(content) && model.UrlEncodeParams != null && model.UrlEncodeParams.Any())
                {
                    var sb = new StringBuilder();
                    var temp = string.Empty;
                    var counter = 0;

                    model.UrlEncodeParams = model.UrlEncodeParams.OrderBy(o => o.Key).ToList();

                    foreach (var obj in model.UrlEncodeParams)
                    {
                        if (model.UrlEncodeParams.Count(c => c.Key.Equals(obj.Key, StringComparison.OrdinalIgnoreCase)) > 1)
                        {
                            counter = temp == obj.Key ? counter + 1 : 0;
                            temp = obj.Key;
                            sb.Append($"{obj.Key}#{counter}={obj.Value}&");
                        }
                        else
                            sb.Append($"{obj.Key}={obj.Value}&");
                    }

                    content = $"UrlEncode?{sb.ToString()?.TrimEnd('&')}";
                }

                if (!string.IsNullOrEmpty(content))
                {
                    if (model.GetMediatorRegexs() != null && model.GetMediatorRegexs().Any())
                        content = content.ReadyToLog(model.GetMediatorRegexs()?.Where(w => w.LogPort == MediatorLogPort.HttpRequestBody).ToList(), model.ContentType);
                    else
                        content = content.Sanitize(model.LogOptions.NoLogItems, model.ContentType);
                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, ex.Message);
            }
            //_httpRequestBody(logger, content, null);

            logger.LogWithState(
                    message: $"Http Request Body:{content}",
                    eventId: new EventId(_prefixEventId + 53, "httpRequestBody"),
                    logState: model.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[model.MediatorIndex].RequestBodyLogState);
        }

        public static void QueueRequestBody(this ILogger logger, DispatcherMessage model)
        {
            var content = model.QueueRequest.Content;
            if (model.GetMediatorRegexs() != null && model.GetMediatorRegexs().Any())
                content = content.ReadyToLog(model.GetMediatorRegexs()?.Where(w => w.LogPort == MediatorLogPort.QueueRequestBody).ToList(), model.ContentType);
            else
                content = content.Sanitize(model.LogOptions.NoLogItems, model.ContentType);
            //_queueRequestBody(logger, content, null);
            logger.LogWithState(
                message: $"Queue Request Body:{content}",
                eventId: new EventId(_prefixEventId + 63, "queueRequestBody"),
                logState: model.RequestResponse?.Module?.RequestModuleApi?.LogState);
        }

        public static void HttpResponseBody(this ILogger logger, DispatcherMessage model)
        {
            var content = model.EndPointResponse;
            if (model.GetMediatorRegexs() != null && model.GetMediatorRegexs().Any())
                content = content.ReadyToLog(model.GetMediatorRegexs()?.Where(w => w.LogPort == MediatorLogPort.HttpResponseBody).ToList(), model.ContentType);
            else
                content = content.Sanitize(model.LogOptions.NoLogItems, model.ContentType);

            int partSize = SystemSettings.RequestManagerOptions.ResponseBodyLogPartSize;
            if (partSize == 0 || content.Length < partSize)
            {
                //_httpResponseBody(logger, $":{content}", null);
                logger.LogWithState(
                    message: $"Http Response Body:{content}",
                    eventId: new EventId(_prefixEventId + 54, "httpResponseBody"),
                    logState: model.RequestResponse?.Module?.RequestModuleApi?.ModuleApiSteps[model.MediatorIndex]?.ResponseBodyLogState);
            }
            else
            {
                int index = 0;
                for (int i = 0; i < content.Length; i += partSize)
                {
                    string part = content.Substring(i, Math.Min(partSize, content.Length - i));
                    //_httpResponseBody(logger, $"-{index++}:{part}", null);
                    logger.LogWithState(
                        message: $"Http Response Body:-{index++}:{part}",
                        eventId: new EventId(_prefixEventId + 54, "httpResponseBody"),
                        logState: model.RequestResponse?.Module?.RequestModuleApi?.ModuleApiSteps[model.MediatorIndex]?.ResponseBodyLogState);
                }
            }
        }

        public static void EndPointResponse(this ILogger logger, DispatcherMessage model)
        {
            var content = model.EndPointResponse;
            if (model.GetMediatorRegexs() != null && model.GetMediatorRegexs().Any())
                content = content.ReadyToLog(model.GetMediatorRegexs()?.Where(w => w.LogPort == MediatorLogPort.EndPointResponse).ToList(), model.ContentType);
            else
                content = content.Sanitize(model.LogOptions.NoLogItems, model.ContentType);
            //_endPointResponse(logger, content, null);

            logger.LogWithState(
                message: $"EndPoint Response:{content}",
                eventId: new EventId(_prefixEventId + 55, "endPointResponse"),
                logState: model.RequestResponse?.Module?.RequestModuleApi?.LogState);
        }

        public static void HttpRequestInfo(this ILogger logger, string exceptionMessage, Exception exception = null)
        {
            _httpRequestInfo(logger, exceptionMessage, exception);
        }

        public static void HttpRequestException(this ILogger logger, string exceptionMessage, Exception exception = null, Exception _exception = null)
        {
            _httpRequestException(logger, exceptionMessage, exception, _exception);
        }

        public static void HttpResponseHeaders(this ILogger logger, ResponseMessage model, LogState? logState)
        {
            if (model.Headers == null)
            {
                //_httpResponseHeader(logger, "null", null);
                logger.LogWithState(
                    message: $"ResponseHeaders:null",
                    eventId: new EventId(_prefixEventId + 67, "httpResponseHeaders"),
                    logState: logState);
            }
            else
            {
                //_httpResponseHeader(logger, $@"{model.Headers.ToJson()}", null);
                logger.LogWithState(
                    message: $"ResponseHeaders:{model.Headers.ToJson()}",
                    eventId: new EventId(_prefixEventId + 67, "httpResponseHeaders"),
                    logState: logState);
            }
        }

        public static void OutcomingHttpRequestBody(this ILogger logger, DispatcherMessage model)
        {
            string content = model.EndPointResponse;
            if (model.ModuleApiRegexs != null && model.ModuleApiRegexs.Any())
                content = content.ReadyToLog(model.ModuleApiRegexs?.Where(w => w.LogPort == ModuleApiLogPort.OutcomingHttpResponseBody).ToList(), model.ContentType);
            else
                content = content.Sanitize(model.LogOptions.NoLogItems, model.ContentType);

            model.RequestResponse.OutComingHttpResponseBody = content;


			//_outcomingHttpResponseHeader(logger, model.ResponseHeaders.ToSafeJson(), null);
			//_outcomingHttpResponseBody(logger, content, null);


			logger.LogWithState(
				message: $"Outcoming Http Response Header:{model.ResponseHeaders.ToSafeJson()}",
				eventId: new EventId(_prefixEventId + 66, "OutcomingHttpResponseHeader"),
				logState: model.RequestResponse?.Module?.RequestModuleApi?.ResponseBodyLogState);

			int partSize = SystemSettings.RequestManagerOptions.ResponseBodyLogPartSize;
			if (partSize == 0 || content.Length < partSize)
			{
				logger.LogWithState(
				    message: $"Outcoming Http Response Body:{content}",
				    eventId: new EventId(_prefixEventId + 58, "OutcomingHttpResponseBody"),
				    logState: model.RequestResponse?.Module?.RequestModuleApi?.ResponseBodyLogState);
			}
			else
			{
				int index = 0;
				for (int i = 0; i < content.Length; i += partSize)
				{
					string part = content.Substring(i, Math.Min(partSize, content.Length - i));
					logger.LogWithState(
						message: $"Outcoming Http Response Body:-{index++}:{part}",
						eventId: new EventId(_prefixEventId + 58, "OutcomingHttpResponseBody"),
						logState: model.RequestResponse?.Module?.RequestModuleApi?.ResponseBodyLogState);
				}
			}
        }
    }
}
