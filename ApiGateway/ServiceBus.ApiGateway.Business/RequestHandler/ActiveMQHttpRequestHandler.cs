using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.RequestHandler
{
    public interface IHttpActiveMqRequestBuilder
    {
        Task BuildHttpRequestMessage(DispatcherMessage dispatcherMessage, IRedirectRequestHelper redirectRequestHelper, HttpRequestModel requestMessage);
        Task<HttpRequestModel> CreateHttpRequest(DispatcherMessage dispatcherMessage, IRedirectRequestHelper redirectRequestHelper);
    }

    public class JsonRequestActiveMqBuilder : IHttpActiveMqRequestBuilder
    {
        public async Task BuildHttpRequestMessage(DispatcherMessage dispatcherMessage, IRedirectRequestHelper redirectRequestHelper, HttpRequestModel httpRequest)
        {
            await Task.Run(() =>
            {
                var endPointRequestBody = redirectRequestHelper.GetEndPointRequestBody(dispatcherMessage.BodyBytes,
                    dispatcherMessage.SoapModuleApiReplaceItems, dispatcherMessage.SoapTargetNamespace,
                    dispatcherMessage.EndPointModel.MethodName);

                MediaTypeHeaderValue endPointRequestMediaType = redirectRequestHelper.GetEndPointRequestContentType(dispatcherMessage.ContentType);

                byte[] fileContents = endPointRequestBody;                
                ByteArrayContent byteArrayContent = new ByteArrayContent(fileContents);
                if (endPointRequestMediaType != null)
                    byteArrayContent.Headers.Add(Constants.Header.ContentType, endPointRequestMediaType.MediaType);
                httpRequest.Content = fileContents;
        
                endPointRequestMediaType?.Parameters?.ToList().ForEach(a =>
                {
                    if (!httpRequest.ContentTypeParameters.Contains(a))
                        httpRequest.ContentTypeParameters.Add(a);
                });

                if (!string.IsNullOrEmpty(dispatcherMessage.ContentEncoding))
                {
                    if (dispatcherMessage.ModuleType == ModuleType.Soap)
                        throw ServiceBusServerException.ContentEncodingException(dispatcherMessage.ContentEncoding);
                    else
                        dispatcherMessage.ContentEncoding?.Split(',').ToList().ForEach(a =>
                        {
                            httpRequest.ContentEncoding.Add(a);
                        });
                }
            });
        }

        public async Task<HttpRequestModel> CreateHttpRequest(DispatcherMessage dispatcherMessage, IRedirectRequestHelper redirectRequestHelper)
        {
            return await Task.Run(() =>
            {
                HttpRequestMessage reqMessage = reqMessage = redirectRequestHelper.CreateHttpRequest(dispatcherMessage.EndPointModel, dispatcherMessage.HttpMethod.ToString(), dispatcherMessage.ModuleType);
                return new HttpRequestModel
                {
                    Url = reqMessage?.RequestUri.AbsoluteUri,
                    MethodType = reqMessage?.Method
                };
            });
        }
    }

    public class UrlEncodedActiveMqRequestBuilder : IHttpActiveMqRequestBuilder
    {
        public async Task BuildHttpRequestMessage(DispatcherMessage dispatcherMessage, IRedirectRequestHelper redirectRequestHelper, HttpRequestModel httpRequest)
        {
            await Task.Run(() =>
            {
                List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("usecaseXML", dispatcherMessage.X_Www_Form_Urlencoded_Content)
                };
                //var content = new FormUrlEncodedContent(postData);
                httpRequest.PostData = postData;

                if (!string.IsNullOrEmpty(dispatcherMessage.ContentEncoding))
                {
                    if (dispatcherMessage.ModuleType == ModuleType.Soap)
                        throw ServiceBusServerException.ContentEncodingException(dispatcherMessage.ContentEncoding);
                    else
                        dispatcherMessage.ContentEncoding?.Split(',').ToList().ForEach(a =>
                        {
                            httpRequest.ContentEncoding.Add(a);
                        });
                }
            });
        }



        public async Task<HttpRequestModel> CreateHttpRequest(DispatcherMessage dispatcherMessage, IRedirectRequestHelper redirectRequestHelper)
        {
            return await Task.Run(() =>
            {
                Uri uri = new Uri(dispatcherMessage.EndPointModel.EndPointUri.Trim('/'));
                var httpRequest = new HttpRequestModel
                {
                    MethodType = new HttpMethod(dispatcherMessage.HttpMethod.ToString()),
                    Url = uri.AbsolutePath
                };
                return httpRequest;
            });
        }
    }
}
