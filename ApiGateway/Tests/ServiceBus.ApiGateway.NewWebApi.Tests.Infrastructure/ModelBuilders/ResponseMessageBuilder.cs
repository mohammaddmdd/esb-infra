using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Net;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class ResponseMessageBuilder
    {
        #region properties & constructors

        private string _content = "{\"rsCode\": 0,\"isSuccess\": true,\"message\": \"عمليات با موفقيت انجام شد\"}";
        private string _contentType = "application/json";
        private int _httpStatusCode = 200;
        private long _esbResponseTime = 0;
        private Dictionary<string, string[]> _headers = new Dictionary<string, string[]>();
        private bool _isSuccessStatusCode = true;
        private string _requestId = Guid.NewGuid().ToString();
        private string _requestUrl = "https://10.100.8.217/FCB-RELEASE-PAS/httpUsecaseRunner";
        private List<Cookie> _cookies = new List<Cookie>();
        private long _proxyResponseTime = 0;
        private RequestResponseModelBase _smallReqResModel = new RequestResponseModelBase();
        private string _contentEncoding = "Content-Encoding";

        #endregion


        #region method

        public ResponseMessage Build()
        {
            return new ResponseMessage
            {
                Content = _content,
                ContentEncoding = _contentEncoding,
                ContentType = _contentType,
                Cookies = _cookies,
                EsbResponseTime = _esbResponseTime,
                Headers = _headers,
                IsSuccessStatusCode = _isSuccessStatusCode,
                ProxyResponseTime = _proxyResponseTime,
                RequestId = _requestId,
                RequestUrl = _requestUrl,
                HttpStatusCode = _httpStatusCode
            };
        }

        #endregion

    }
}
