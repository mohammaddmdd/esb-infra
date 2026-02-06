using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Models
{
    public class JsonRequestBuilder : IRequestBuilder
    {
        public void BuildHttpRequestMessage(DispatcherMessageHttpReq dispatcherMessage, IRedirectRequestHelper redirectRequestHelper, HttpRequestMessage httpRequest)
        {

            var endPointRequestMediaType = redirectRequestHelper.GetEndPointRequestContentType(dispatcherMessage.ContentType);
            if (dispatcherMessage.ContentType.ToLower() != "multipart/form-data")
            {
                byte[] fileContents = redirectRequestHelper.GetEndPointRequestBody(dispatcherMessage.BodyBytes,
                    dispatcherMessage.SoapModuleApiReplaceItems, dispatcherMessage.SoapTargetNamespace,
                    dispatcherMessage.EndPointModel.MethodName);

                var byteArrayContent = new ByteArrayContent(fileContents);
                if (endPointRequestMediaType != null)
                    byteArrayContent.Headers.Add("Content-Type", endPointRequestMediaType.MediaType);
                httpRequest.Content = byteArrayContent;
            }
            else
            {
                var multipartFormData = new MultipartFormDataContent();
                foreach (var (propName, multipartContent) in dispatcherMessage.MultipartContents)
                {
                    if (multipartContent.PropType == MultipartPropType.Text)
                        multipartFormData.Add(new StringContent(multipartContent.ContentString), propName);
                    else
                    {
                        //Stream stream = new MemoryStream(multipartContent.Content);
                        //StreamContent streamContent = new StreamContent(stream);
                        //streamContent.Headers.ContentType = multipartContent.FileType;
                        //multipartFormData.Add(streamContent, propName, multipartContent.FileName);
                        var content = new ByteArrayContent(multipartContent.Content);
                        content.Headers.ContentType = multipartContent.FileType;
                        multipartFormData.Add(content, propName, multipartContent.FileName); 
                    }
                }

                httpRequest.Content = multipartFormData;
            }

            endPointRequestMediaType?.Parameters?.ToList().ForEach(a =>
            {
                if (!httpRequest.Content.Headers.ContentType.Parameters.Contains(a))
                    httpRequest.Content.Headers.ContentType.Parameters.Add(a);
            });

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
            return redirectRequestHelper.CreateHttpRequest(dispatcherMessage.EndPointModel, dispatcherMessage.HttpMethod.ToString(), dispatcherMessage.ModuleType);
        }
    }
}
