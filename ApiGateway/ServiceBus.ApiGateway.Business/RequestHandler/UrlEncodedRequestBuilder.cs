//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net;
//using System.Net.Http;
//using System.Text;
//using System.Threading.Tasks;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using ServiceBus.ApiGateway.Core.Business.Helper;
//using ServiceBus.ApiGateway.Core.Business.MessageQueue;
//using ServiceBus.ApiGateway.Core.Business.Options;

//namespace ServiceBus.ApiGateway.Business.RequestHandler
//{
//    public interface IUrlEncodedRequestBuilder : IRequestBuilder
//    {

//    }
//    public class UrlEncodedRequestBuilder : IUrlEncodedRequestBuilder
//    {
//        public async Task BuildHttpRequestMessage(DispatcherMessage dispatcherMessage, IRedirectRequestHelper redirectRequestHelper, HttpRequestMessage httpRequest)
//        {
//            await Task.Run(() =>
//            {
//                var urlEncodeParams = dispatcherMessage.UrlEncodeParams != null && dispatcherMessage.UrlEncodeParams.Any() ?
//                    dispatcherMessage.UrlEncodeParams :
//                    new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("usecaseXML", dispatcherMessage.X_Www_Form_Urlencoded_Content) };

//                if(dispatcherMessage.IsSameSession)
//                    urlEncodeParams.Add(new KeyValuePair<string, string>("sameSession","true"));

//                if (SystemSettings.RequestManagerOptions.UseFormUrlEncodedContent)
//                    httpRequest.Content = new FormUrlEncodedContent(urlEncodeParams);
//                else
//                {
//                    var encodedItems = urlEncodeParams.Select(x => WebUtility.UrlEncode(x.Key) + "=" + WebUtility.UrlEncode(x.Value));
//                    httpRequest.Content = new StringContent(string.Join("&", encodedItems), Encoding.UTF8, "application/x-www-form-urlencoded");
//                }

//                if (!string.IsNullOrEmpty(dispatcherMessage.ContentEncoding))
//                {
//                    if (dispatcherMessage.ModuleType == ModuleType.Soap)
//                        throw ServiceBusServerException.ContentEncodingException(dispatcherMessage.ContentEncoding);
//                    else
//                        dispatcherMessage.ContentEncoding?.Split(',').ToList().ForEach(a =>
//                        {
//                            httpRequest.Content.Headers.ContentEncoding.Add(a);
//                        });
//                }
//            });
//        }

//        public async Task<HttpRequestMessage> CreateHttpRequest(DispatcherMessage dispatcherMessage, IRedirectRequestHelper redirectRequestHelper)
//        {
//            return await Task.Run(() =>
//            {
//                Uri uri = new Uri(dispatcherMessage.EndPointModel.EndPointUri.Trim('/'));
//                HttpRequestMessage httpRequest = new HttpRequestMessage
//                {
//                    Method = new HttpMethod(dispatcherMessage.HttpMethod.ToString()),
//                    RequestUri = uri
//                };
//                return httpRequest;
//            });
//        }
//    }
//}