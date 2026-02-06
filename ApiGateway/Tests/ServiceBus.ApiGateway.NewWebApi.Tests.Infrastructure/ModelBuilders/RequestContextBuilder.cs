using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class RequestContextBuilder
    {
        #region properties & constructors
        private RequestConnectionInfo _requestConnectionInfo = new RequestConnectionInfo();
        private IHeaderDictionary _httpRequestHeaders = new HeaderDictionary();
        private IHeaderDictionary _httpResponseHeaders = new HeaderDictionary();
        private Dictionary<object, object> Items = new Dictionary<object, object>();
        private RequestResponseModelBuilder _requestResponseModelBuilder;
        private RequestResponseModel _requestResponseModel;
        private string _requestContentType = string.Empty;

        public RequestContextBuilder() { }

        public RequestContextBuilder(RequestResponseModelBuilder requestResponseModelBuilder)
        {
            _requestResponseModelBuilder = requestResponseModelBuilder;
            _requestResponseModel = _requestResponseModelBuilder.Build();

        }
        #endregion

        #region method

        public RequestContextBuilder WithRequestHeaders(string key, StringValues value)
        {
            _httpRequestHeaders.Add(key, value);
            return this;
        }

        public RequestContextBuilder WithRequestContentType(string requestContent)
        {
            _requestContentType = requestContent;
            return this;
        }

        public RequestContextBuilder WithHttpResponseHeaders(string key, StringValues value)
        {
            _httpResponseHeaders.Add(key, value);
            return this;
        }

        public RequestContextBuilder WithHttpResponseHeaders(RequestConnectionInfo requestConnectionInfo)
        {
            _requestConnectionInfo = new RequestConnectionInfo
            {
                Id = Guid.NewGuid().ToString("N").Substring(0, 7),
                RemotePort = 1
            };
            return this;
        }

        public RequestContextBuilder WithRequestResponseModel(RequestResponseModel requestResponseModel)
        {
            _requestResponseModel = requestResponseModel;
            return this;
        }

        public RequestContextBuilder WithAddingItem(object key, object value)
        {
            if (Items.ContainsKey(key))
                Items[key] = value;
            else Items.Add(key, value);

            return this;
        }

        public RequestContext BuildRaw()
        {
            var http = new DefaultHttpContext();
            var requestContext = new RequestContext(
                _httpRequestHeaders,
                _httpResponseHeaders,
                RequestConnectionInfo.GetConnectionInfo(http.Connection),
                null)
            { Items = Items };

            requestContext.Connection.LocalPort = 12000;
            requestContext.Connection.RemoteIpAddress = new System.Net.IPAddress(123);
            requestContext.Connection.Id = "1";

            requestContext.Request.Scheme = "tcp";
            requestContext.Request.Host = new HostString();
            requestContext.Request.Path = new PathString();
            requestContext.Request.QueryString = new QueryString("?QueryString");
            requestContext.Request.Method = "post";
            requestContext.Request.Headers.Add("Accept-Encoding", "gzip, deflate, br");
            requestContext.Request.Headers.Add("Content-Encoding", "gzip, deflate, br");
            requestContext.Request.ContentType = _requestContentType;
            requestContext.Response.Body = Encoding.UTF8.GetBytes("{test:123}");
            requestContext.Request.Body = Encoding.UTF8.GetBytes("{test:123}");
            return requestContext;

        }
        public RequestContext BuildDefult()
        {
            var requestContext = BuildRaw();
            requestContext.RequestResponse = _requestResponseModel;
            requestContext.Response.Body = Encoding.UTF8.GetBytes(_requestResponseModel.ResponseBody); //todo=> complete and check 

            return requestContext;
        }

        #endregion
    }
}
