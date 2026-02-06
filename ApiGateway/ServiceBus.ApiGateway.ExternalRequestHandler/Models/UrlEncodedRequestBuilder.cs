using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Models
{
    public class UrlEncodedRequestBuilder : IRequestBuilder
    {

        private readonly RRMConfiguration _rrmConfiguration;

        public UrlEncodedRequestBuilder(RRMConfiguration rrmConfiguration)
        {
            _rrmConfiguration = rrmConfiguration;
        }
        public void BuildHttpRequestMessage(DispatcherMessageHttpReq dispatcherMessage, IRedirectRequestHelper redirectRequestHelper, HttpRequestMessage httpRequest)
        {
            var UrlEncodeParams = dispatcherMessage.UrlEncodeParams != null && dispatcherMessage.UrlEncodeParams.Any()
                ? dispatcherMessage.UrlEncodeParams
                : new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("usecaseXML", dispatcherMessage.X_Www_Form_Urlencoded_Content) };
            if (dispatcherMessage.IsSameSession)
                UrlEncodeParams.Add(new KeyValuePair<string, string>("sameSession", "true"));
           
            if (_rrmConfiguration.UseFormUrlEncodedContent)
                httpRequest.Content = new FormUrlEncodedContent(UrlEncodeParams);
            else
            {
                var encodedItems = UrlEncodeParams.Select(x => WebUtility.UrlEncode(x.Key) + "=" + WebUtility.UrlEncode(x.Value));
                httpRequest.Content = new StringContent(string.Join("&", encodedItems), Encoding.UTF8, "application/x-www-form-urlencoded");
            }



            if (!string.IsNullOrEmpty(dispatcherMessage.ContentEncoding))
            {
                if (dispatcherMessage.ModuleType == ModuleType.Soap)
                    throw new Exception();
                else
                    dispatcherMessage.ContentEncoding?.Split(',').ToList().ForEach(a =>
                    {
                        httpRequest.Content.Headers.ContentEncoding.Add(a);
                    });
            }
        }

        public HttpRequestMessage CreateHttpRequest(DispatcherMessageHttpReq dispatcherMessage, IRedirectRequestHelper redirectRequestHelper)
        {
            Uri uri = new Uri(dispatcherMessage.EndPointModel.EndPointUri.Trim('/'));
            HttpRequestMessage httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod(dispatcherMessage.HttpMethod.ToString()),
                RequestUri = uri
            };
            return httpRequest;
        }
    }
}
