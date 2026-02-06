using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class RequestResponseModelBuilder
    {
        #region properties

        private byte[] _requestBodyBytes = ValidValues.RequestBody.ConvertToBytes();
        private string _requestZone = "Dmz";
        private string _requestBodyJson = "{\"CustomerNumber\":\"10007\"}";
        private string _responseBody = ValidValues.SuccessResponseBodyWithResultData;
        private HttpMethodType _httpMethod = HttpMethodType.Post;
        private string _requestType = string.Empty;
        private bool _isRequestAsync = false;
        private string _contentType = "application/json";
        private string _acceptEncoding = Constants.Header.AcceptEncoding;
        private string _contentEncoding = Constants.Header.ContentEncoding;
        private string _requestId = Guid.NewGuid().ToString();
        private ClientModel _client = new ClientModel { Id = 1 };
        private string _clientJson = string.Empty;
        private Uri _requestUri = new Uri("http://localhost:12000/ApiCache-New/GetCustomerDeposits");
        private string _incomingHttpRequestBody = string.Empty;
        private string _outComingHttpResponseBody = string.Empty;
        private DateTime _requestDateTime = DateTime.Now;
       //todo: incomplete
        //private string _esbRequestZone = "Dmz";
        private string _esbResponseTimes = string.Empty;
        private string _proxyResponseTimes = string.Empty;
        private string _requestUrl = "/ApiCache-New/GetCustomerDeposits";
        private string _requestSenderIp = ValidValues.Ip;
        private ModuleModel _module = null;
        private int? _serverPort = 12000;
        private SubscriptionApiModel _subscriptionApi = null;
        private Dictionary<string, string[]> _requestHeaders = new Dictionary<string, string[]>() { { "AsyncTrackerId", new string[] { "C5163-E733bedbe33ea46ff83c0a7f35769bb18-20220219144647340-3554" } } };
        private Dictionary<string, object> _tokenPayload = new Dictionary<string, object>();
        private HttpRequestCallType _httpRequestCallType = HttpRequestCallType.OriginalCall;
        private string _asyncPattern = string.Empty;
        private ResponseMessage _esbResponseMessage = new ResponseMessageBuilder().Build();
        private List<EsbCacheItemModel> _esbCacheItemModel = new List<EsbCacheItemModel>();
        private SubscriptionModel _subscription = null;
        private dynamic _queryString = string.Empty;

        private readonly ModuleModelBuilder _moduleModelBuilder = new ModuleModelBuilder();

        #endregion

        #region method

        public RequestResponseModelBuilder WithSomeValidModuleModel()
        {
            _module = new ModuleModelBuilder().Build();
            return this;
        }

        public RequestResponseModelBuilder WithRequestBodyBytes(byte[] requestBodyBytes)
        {
            _requestBodyBytes = requestBodyBytes;
            return this;
        }
        public RequestResponseModelBuilder WithResponseBody(string responseBody)
        {
            _responseBody = responseBody;
            return this;
        }
        public RequestResponseModelBuilder WithRequestId(string requestId)
        {
            _requestId = requestId;
            return this;
        }
        public RequestResponseModelBuilder WithClient(ClientModel client)
        {
            _client = client;
            return this;
        }
        public RequestResponseModelBuilder WithModule(ModuleModel module)
        {
            _module = module;
            return this;
        }
        public RequestResponseModelBuilder WithModuleApi(ModuleApiModel moduleApiModel)
        {
            _module = _moduleModelBuilder.WithRequestModuleApi(moduleApiModel).Build();
            return this;
        }
        public RequestResponseModelBuilder WithSubscriptionApi(SubscriptionApiModel subscriptionApi)
        {
            _subscriptionApi = subscriptionApi;
            return this;
        }
        public RequestResponseModelBuilder WithRequestHeader(string key, string[] value)
        {
            _requestHeaders.Add(key, value);
            return this;
        }
        public RequestResponseModelBuilder WithHttpRequestCallType(HttpRequestCallType httpRequestCallType)
        {
            _httpRequestCallType = httpRequestCallType;
            return this;
        }
        public RequestResponseModelBuilder WithAsyncPattern(string asyncPattern)
        {
            _asyncPattern = asyncPattern;
            return this;
        }
        public RequestResponseModelBuilder WithEsbResponseMessage(ResponseMessage esbResponseMessage)
        {
            _esbResponseMessage = esbResponseMessage;
            return this;
        }
        public RequestResponseModelBuilder WithRequestUri(Uri uri)
        {
            _requestUri = uri;
            return this;
        }
        
        public RequestResponseModelBuilder WithRequestSenderIp(string ip)
        {
            _requestSenderIp = ip;
            return this;
        }

        public RequestResponseModel Build()
        {
            return new RequestResponseModel
            {
                RequestBodyBytes = _requestBodyBytes,
                SubscriptionApi = _subscriptionApi,
                QueryString = _queryString,
                AcceptEncoding = _acceptEncoding,
                AsyncPattern = _asyncPattern,
                Client = _client,
                ClientJson = _clientJson,
                ContentEncoding = _contentEncoding,
                ContentType = _contentType,
                EsbCacheItemModel = _esbCacheItemModel,
                //EsbRequestZone = _esbRequestZone,
                EsbResponseMessage = _esbResponseMessage,
                EsbResponseTimes = _esbResponseTimes,
                HttpRequestCallType = _httpRequestCallType,
                HttpMethod = _httpMethod,
                IncomingHttpRequestBody = _incomingHttpRequestBody,
                IsRequestAsync = _isRequestAsync,
                Module = _module,
                OutComingHttpResponseBody = _outComingHttpResponseBody,
                ProxyResponseTimes = _proxyResponseTimes,
                RequestBodyJson = _requestBodyJson,
                RequestId = _requestId,
                RequestDateTime = _requestDateTime,
                RequestHeaders = _requestHeaders,
                RequestSenderIp = _requestSenderIp,
                RequestUri = _requestUri,
                RequestUrl = _requestUrl,
                RequestType = _requestType,
                //RequestZone = _requestZone,
                ResponseBody = _responseBody,
                ServerPort = _serverPort,
                Subscription = _subscription,
                TokenPayload = _tokenPayload
            };
        }

       

        #endregion
    }
}
