//using System.Linq;
//using System.Net.Http;
//using System.Net.Http.Headers;
//using System.Threading.Tasks;
//using ServiceBus.ApiGateway.Core.Business;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.ApiGateway.Core.Business.Exceptions;
//using ServiceBus.ApiGateway.Core.Business.Helper;
//using ServiceBus.ApiGateway.Core.Business.MessageQueue;

//namespace ServiceBus.ApiGateway.Business.RequestHandler
//{
//    public  interface IJsonRequestBuilder : IRequestBuilder
//    { }

//    public class JsonRequestBuilder : IJsonRequestBuilder
//    {
//        public async Task BuildHttpRequestMessage(DispatcherMessage dispatcherMessage,IRedirectRequestHelper redirectRequestHelper, HttpRequestMessage httpRequest)
//        {
//            await Task.Run(() =>
//            {
//                byte[] bodyByte = dispatcherMessage.SecondaryBodyBytes ?? dispatcherMessage.BodyBytes;

//                var endPointRequestBody = redirectRequestHelper.GetEndPointRequestBody(bodyByte,
//                    dispatcherMessage.SoapModuleApiReplaceItems, dispatcherMessage.SoapTargetNamespace,
//                    dispatcherMessage.EndPointModel.MethodName);

//                MediaTypeHeaderValue endPointRequestMediaType =
//                    redirectRequestHelper.GetEndPointRequestContentType(dispatcherMessage.ContentType);

//                byte[] fileContents = endPointRequestBody;
//                //httpRequest.Headers.ExpectContinue = false;
//                ByteArrayContent byteArrayContent = new ByteArrayContent(fileContents);
//                if (endPointRequestMediaType != null)
//                    byteArrayContent.Headers.Add(Constants.Header.ContentType, endPointRequestMediaType.MediaType);
//                httpRequest.Content = byteArrayContent;

//                endPointRequestMediaType?.Parameters?.ToList().ForEach(a =>
//                {
//                    if (!httpRequest.Content.Headers.ContentType.Parameters.Contains(a))
//                        httpRequest.Content.Headers.ContentType.Parameters.Add(a);
//                });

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
//            return await Task.Run(() => redirectRequestHelper.CreateHttpRequest(dispatcherMessage.EndPointModel,
//                dispatcherMessage.HttpMethod.ToString(), dispatcherMessage.ModuleType));
//        }
//    }
//}