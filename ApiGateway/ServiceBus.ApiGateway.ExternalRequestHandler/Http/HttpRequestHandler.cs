using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Infra.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.ExternalRequestHandler.Helper;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Http
{
    public class HttpRequestHandler : IHttpRequestHandler
    {
        private readonly ILogger<HttpRequestHandler> _logger;
        private readonly RRMConfiguration _rrmConfiguration;
        private readonly IActiveMqHandler _activeMqHandler;
        private readonly IHttpClientServiceResolver httpClientResolver;
        private readonly List<string> acceptableFileTypes;
        public HttpRequestHandler(
            ILogger<HttpRequestHandler> logger,
            RRMConfiguration rrmConfiguration,
            IHttpClientServiceResolver httpClientServiceResolver,
            IActiveMqHandler activeMqHandler
            )
        {
            httpClientResolver = httpClientServiceResolver;
            _logger = logger;
            _rrmConfiguration = rrmConfiguration;
            _activeMqHandler = activeMqHandler;
            acceptableFileTypes = _rrmConfiguration.AcceptableFileTypes.ToLower().Split(",").ToList();
        }

        public async Task<ResponseMessage> ProcessHttpRequest(ExternalRequestModel model)
        {
			_logger.LogDebug($@"Start Proc HttpReq. requestModel.");
            DispatcherMessageHttpReq requestModel = null;
            var responseBody = string.Empty;
            Stopwatch proxyWatcher = new Stopwatch();
            proxyWatcher.Start();
            ResponseMessage httpResponse = null;
            try
            {
                if (!_rrmConfiguration.TestModeEnable || !model.HttpRequest.RequestHeaders.ContainsKey("Health-Check"))
                {
                    requestModel = model.HttpRequest;
                    if (!model.IsDirectCall)
                    {
                        httpResponse = await SendHttpRequest(requestModel);
                        if (requestModel.ExtraInfo != null)
                            _logger.LogInformation($@"HttpRequest IpAddress: {CurrentIp.Ip} , ProcessTime: {proxyWatcher.ElapsedMilliseconds},  MediatorName: {requestModel?.ExtraInfo?.MediatorName} , ModuleId : {requestModel?.ExtraInfo?.ModuleId}, ModuleName : {requestModel?.ExtraInfo?.ModuleName}, ModuleApiId : {requestModel?.ExtraInfo?.ModuleApiId}, ModuleApiName : {requestModel?.ExtraInfo?.ModuleApiName}, Zone : {requestModel?.ExtraInfo?.Zone}, RequestAddress : {requestModel?.ExtraInfo?.RequestAddress}, MediatorIndex : {requestModel?.ExtraInfo?.MediatorIndex}, EndPointAddress : {requestModel?.ExtraInfo?.EndPointUri}, StatusCode : {httpResponse.HttpStatusCode}");

                        responseBody = httpResponse?.ToJson() ?? string.Empty;
                    }
                    else
                    {
                        if (model.WaitForResponse)
                            httpResponse = await SendHttpRequest(requestModel);
                        else
                        {
                            Task.Run(async () =>
                            {
                                _ = await SendHttpRequest(requestModel);
                            });
                            httpResponse = new ResponseMessage
                            {
                                IsSuccessStatusCode = true,
                                HttpStatusCode = (int)HttpStatusCode.OK
                            };
                        }
                    }
                }
                else
                {
                    _logger.LogInformation($@"RId : {model.RequestId} -- Test Mode Enable. TransactionId: {requestModel?.TransactionId}, \{requestModel.ToSafeJson()}");
                    if (!model.IsDirectCall)
                        responseBody = new ResponseMessage { Content = _rrmConfiguration.TestModeResponseJson, IsSuccessStatusCode = true, HttpStatusCode = 200, ContentType = _rrmConfiguration.TestModeContentType }.ToJson();
                    else
                        httpResponse = new ResponseMessage { Content = _rrmConfiguration.TestModeResponseJson, IsSuccessStatusCode = true, HttpStatusCode = 200, ContentType = _rrmConfiguration.TestModeContentType };

                    await Task.Delay(_rrmConfiguration.TestModeTimeOutMilliSec);
                }

                if (!model.IsDirectCall && model.WaitForResponse)
                {
                    model.TextMessage.NMSReplyTo = _activeMqHandler.GetDestinationReply(GetQueueNameByRefNumber(model.NMSCorrelationID));
                    var replyModel = ActiveMqProcessMessage.Create(model.RequestId, model.TextMessage, responseBody);
                    var flagResponse = await _activeMqHandler.ReplyResponseToQueue(replyModel);

                    if (!flagResponse)
                    {
                        _logger.LogDebug($@"failed httpRes Reply Sender.");

                        await ProcessTransaction(requestModel, responseBody);
                    }
                    else
                        _logger.LogDebug($@"Success httpRes Reply Sender.");
                }
                else
                    _logger.LogDebug($@"Sender Set Config NoReply Res.");
            }
            catch (Exception exception)
            {
                await ProcessTransaction(requestModel, responseBody);
                _logger.LogError(exception, exception.Message);
            }
            finally
            {
                proxyWatcher.Stop();
            }
            _logger.LogDebug($@"End Proc HttpReq.");

            return httpResponse;
        }

        public async Task<T> ProcessHttpRequest<T>(DispatcherMessageHttpReq dispatcherMessage) where T : class
        {
            _logger.LogDebug($@"Start Proc HttpReq. requestModel.");
            T responseBody = null;
            try
            {
                var httpResponse = await SendHttpRequest(dispatcherMessage);
                responseBody = httpResponse?.Content.JsonDeserialize<T>();
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, exception.Message);
            }
            _logger.LogDebug($@"End Proc HttpReq.");
            return responseBody;
        }

        private async Task<ResponseMessage> SendHttpRequest(DispatcherMessageHttpReq dispatcherMessage)
        {
            _logger.LogDebug($@"Start SendHttpRequest.");
            ResponseMessage responseMessage = null;
            try
            {
                using (var httpRequest = GenerateHttpRequest(dispatcherMessage))
                    responseMessage = await SendRequestAsync(httpRequest, dispatcherMessage);
            }
            catch (Exception exception)
            {
                responseMessage = new ResponseMessage
                {
                    IsSuccessStatusCode = false,
                    HttpStatusCode = (int)HttpStatusCode.BadRequest,
                    RequestId = dispatcherMessage.RequestId,
                    ProxyIP = CurrentIp.Ip,
                    //ProxyEndPointUrl = dispatcherMessage?.EndPointModel?.EndPointUri
                };
                _logger.LogError(exception, exception.Message);
            }
            _logger.LogDebug($@"End SendHttpRequest.");
            return responseMessage;
        }

        private HttpRequestMessage GenerateHttpRequest(DispatcherMessageHttpReq dispatcherMessage)
        {
            _logger.LogDebug($@"Start GenerateHttpReq");

            HttpRequestMessage httpRequest = null;
            try
            {
                IRedirectRequestHelper redirectRequestHelper = dispatcherMessage.ESBConnectionType == ESBConnectionType.PassThrough
              ? (IRedirectRequestHelper)new PassThroughRequestHelper()
              : new RestApiRequestHelper();

                var requestBuilder = GetService(dispatcherMessage.ContentType);

                httpRequest = requestBuilder.CreateHttpRequest(dispatcherMessage, redirectRequestHelper);
                byte[] endPointRequestBody = { };

                _logger.LogDebug($@"SendBodyInGetRequest Is : {dispatcherMessage.SendBodyInGetRequest}");
                if (httpRequest.Method != HttpMethod.Get || dispatcherMessage.SendBodyInGetRequest)
                    requestBuilder.BuildHttpRequestMessage(dispatcherMessage, redirectRequestHelper, httpRequest);

                dispatcherMessage.AcceptEncoding?.Split(',').Select(StringWithQualityHeaderValue.Parse).ToList().ForEach(a =>
                {
                    httpRequest.Headers.AcceptEncoding.Add(a);
                });

                if (dispatcherMessage.RequestHeaders != null)
                    foreach (KeyValuePair<string, string[]> header in dispatcherMessage.RequestHeaders)
                        httpRequest.Headers.TryAddWithoutValidation(header.Key.Trim(), header.Value);

                httpRequest.Properties["ssl_validator"] = new Func<X509Certificate2, SslPolicyErrors, bool>((_, errors) =>
                {
                    return true;
                });

                if (httpRequest.Headers.All(a => a.Key != "Request-Id"))
                    httpRequest.Headers.Add("Request-Id", dispatcherMessage.RequestId);

            }
            catch (Exception exception)
            {
                _logger.LogError(exception.Message, exception);
                throw;
            }
            _logger.LogDebug($@"End GenerateHttpReq");

            return httpRequest;
        }

        private async Task<ResponseMessage> SendRequestAsync(HttpRequestMessage httpRequest, DispatcherMessageHttpReq dispatcherMessage)
        {
            _logger.LogDebug($@"Start SendReqAsync. ReqUri: {httpRequest.RequestUri.GetLeftPart(UriPartial.Path)}, ThumbPrint: {dispatcherMessage.EndPointThumbPrint}, includeClientCert: {dispatcherMessage.IncludeClientCert}, IgnoreCookie: {dispatcherMessage.IsIgnoreCookie}.");
            ResponseMessage responseMessage = null;
            using (var cts = new CancellationTokenSource())
            {
                var watcher = new Stopwatch();
                try
                {
                    string requestPath = string.Empty;
                    if (dispatcherMessage.IsIgnoreCookie)
                        requestPath = httpRequest.RequestUri.AbsolutePath.Trim('/');

                    var httpClientFactory = httpClientResolver.GetServiceByName(!string.IsNullOrEmpty(dispatcherMessage.EndPointThumbPrint), dispatcherMessage.IsIgnoreCookie);

                    var httpClient = httpClientFactory.GetOrCreate(CertificateByThumbPrintModel.Set(dispatcherMessage, requestPath));

                    if (httpClient.Value != null)
                        httpRequest.Headers.Add("X-ARR-ClientCert", httpClient.Value.GetRawCertDataString());

                    _logger.LogDebug($@"TimeOut: " + dispatcherMessage.RequestTimeout);

                    watcher.Start();
                    cts.CancelAfter(dispatcherMessage.RequestTimeout);
                    using (var httpResponse = await httpClient.Key.SendAsync(httpRequest, cts.Token))
                    {
                        cts.Cancel();
                        watcher.Stop();
                        _logger.LogDebug($@"ResTime:{watcher.ElapsedMilliseconds}ms");
                        if (httpResponse.Content.Headers?.ContentType?.MediaType == "text/html")
                        {
                            var responseContent = await (httpResponse.Content?.ReadAsStringAsync() ?? Task.FromResult("Content can not be read from response"));
                            _logger.LogInformation(responseContent);
                            throw new Exception("Content is text/html");
                        }

                        if (httpResponse != null)
                        {
                            _logger.LogDebug($@"start Create ResMessage");

                            responseMessage = new ResponseMessage
                            {
                                HttpStatusCode = (int)httpResponse.StatusCode,
                                IsSuccessStatusCode = httpResponse.IsSuccessStatusCode,
                                ContentType = string.Join(",", httpResponse?.Content?.Headers.ContentType),
                                RequestUrl = httpRequest?.RequestUri?.AbsolutePath,
                                RequestId = dispatcherMessage.RequestId,
                                ProxyResponseTime = watcher.ElapsedMilliseconds,
                                ProxyIP = CurrentIp.Ip,
                                //ProxyEndPointUrl = dispatcherMessage?.EndPointModel?.EndPointUri
                            };

                            if ((!string.IsNullOrWhiteSpace(responseMessage?.ContentType) && acceptableFileTypes.Any(m => m == httpResponse?.Content?.Headers?.ContentType?.MediaType?.ToLower())) || acceptableFileTypes.Any(m => m == httpRequest?.Content?.Headers?.ContentType?.MediaType?.ToLower()))
                                responseMessage.Content = Convert.ToBase64String(await httpResponse.Content.ReadAsByteArrayAsync());
                            else
                                responseMessage.Content = await DecompressBrotliCompressedContent(httpResponse) ?? await (httpResponse.Content?.ReadAsStringAsync() ?? Task.FromResult(string.Empty));

                            foreach (var cookie in httpClientFactory.CookieContainer.GetCookies(httpRequest.RequestUri)?.Cast<Cookie>())
                                responseMessage.Cookies.Add(cookie);

                            if (httpResponse?.Content?.Headers.ContentEncoding != null)
                                responseMessage.Headers.Add(Constants.Header.ContentEncoding, httpResponse?.Content?.Headers.ContentEncoding.ToArray());

                            if (dispatcherMessage.OutPutTransformHeaders != null)
                            {
                                var responseHeaders = ComputeResponseHeaders(httpResponse, dispatcherMessage);

                                foreach (var header in responseHeaders)
                                    responseMessage.Headers.Add(header.Key, header.Value);
                            }
                            _logger.LogInformation($@"HttpStatusCode:{(int)httpResponse.StatusCode} => {((HttpStatusCode)responseMessage.HttpStatusCode).ToString()} -- HttpIsSuccessStatus:{httpResponse.IsSuccessStatusCode} -- Res:{(string.IsNullOrEmpty(responseMessage?.Content) ? "NOT" : "")} Include Content.");

                        }
                        else
                        {
                            _logger.LogDebug($@"HttpRes is null");
                            throw new Exception("HttpResponse is null from Service");
                        }
                    }
                }
                catch (TaskCanceledException tce)
                {
                    watcher.Stop();
                    responseMessage = new ResponseMessage
                    {
                        IsSuccessStatusCode = false,
                        HttpStatusCode = (int)HttpStatusCode.RequestTimeout,
                        RequestUrl = httpRequest?.RequestUri?.AbsolutePath,
                        RequestId = dispatcherMessage.RequestId,
                        ProxyResponseTime = watcher.ElapsedMilliseconds,
                        ProxyIP = CurrentIp.Ip,
                        //ProxyEndPointUrl = dispatcherMessage?.EndPointModel?.EndPointUri
                    };

                    _logger.LogWarning(tce, $@"SendReqAsync TaskCanceledException ResTime: {watcher.ElapsedMilliseconds}ms -- {tce.Message}");
                }
                catch (HttpRequestException hre)
                {
                    watcher.Stop();
                    responseMessage = new ResponseMessage
                    {
                        IsSuccessStatusCode = false,
                        HttpStatusCode = (int)HttpStatusCode.ServiceUnavailable,
                        RequestUrl = httpRequest?.RequestUri?.AbsolutePath,
                        RequestId = dispatcherMessage.RequestId,
                        ProxyResponseTime = watcher.ElapsedMilliseconds,
                        ProxyIP = CurrentIp.Ip,
                        //ProxyEndPointUrl = dispatcherMessage?.EndPointModel?.EndPointUri
                    };

                    _logger.LogError(hre, $@"SendReqAsync HttpRequestException ResTime: {watcher.ElapsedMilliseconds}ms -- {hre.Message}");
                }
                catch (Exception ex)
                {
                    watcher.Stop();
                    responseMessage = new ResponseMessage
                    {
                        IsSuccessStatusCode = false,
                        HttpStatusCode = new[] { "BadComputeResponseHeaders", "SSLThumbPrintNotFound" }.Contains(ex.Message) ? (int)HttpStatusCode.InternalServerError : (int)HttpStatusCode.ServiceUnavailable,
                        RequestUrl = httpRequest?.RequestUri?.AbsolutePath,
                        RequestId = dispatcherMessage.RequestId,
                        ProxyResponseTime = watcher.ElapsedMilliseconds,
                        ProxyIP = CurrentIp.Ip,
                    };

                    _logger.LogError(ex, $@"SendReqAsync Exception ResTime: {watcher.ElapsedMilliseconds}ms -- {ex.Message}");
                }
            }
            return responseMessage;
        }

        private IRequestBuilder GetService(string contentType)
        {
            switch (contentType)
            {
                case "application/x-www-form-urlencoded":
                    return new UrlEncodedRequestBuilder(_rrmConfiguration);
                default:
                    return new JsonRequestBuilder();
            }
        }

        private Dictionary<string, string[]> ComputeResponseHeaders(HttpResponseMessage response, DispatcherMessageHttpReq dispatcherMessage)
        {
            var responseHeaders = new Dictionary<string, string[]>();
            try
            {
                if (_rrmConfiguration.EnableNewHeaderStrategy)
                {
                    Dictionary<string, string> headers = new Dictionary<string, string>();
                    foreach (var transformHeader in dispatcherMessage.OutPutTransformHeaders)
                    {
                        var header = response?.Headers
                            .FirstOrDefault(h => Regex.IsMatch(h.Key.ToLowerInvariant(), $@"^({transformHeader.IncomingName.ToLowerInvariant()})$", RegexOptions.Multiline));

                        if (header.Value.Key == null)
                            header = response?.Content?.Headers
                            .FirstOrDefault(h => Regex.IsMatch(h.Key.ToLowerInvariant(), $@"^({transformHeader.IncomingName.ToLowerInvariant()})$", RegexOptions.Multiline));

                        if (header.Value.Key == null)
                            continue;

                        var outgoingName = string.IsNullOrWhiteSpace(transformHeader.OutgoingName) ? header.Value.Key : transformHeader.OutgoingName;

                        if (!responseHeaders.ContainsKey(outgoingName))
                            responseHeaders.Add(outgoingName, header.Value.Value?.ToArray());
                        else
                            responseHeaders[transformHeader.OutgoingName] = responseHeaders[transformHeader.OutgoingName].Concat(header.Value.Value?.ToArray()).ToArray();

                    }
                }
                else
                {
                    foreach (var transformHeader in dispatcherMessage.OutPutTransformHeaders)
                    {
                        var headerValue = new List<string>();
                        var keys = response?.Headers
                            .Where(h => Regex.IsMatch(h.Key.ToLowerInvariant(), $@"^({transformHeader.IncomingName.ToLowerInvariant()})$", RegexOptions.Multiline))
                            .Select(h => h.Key).ToList();

                        foreach (var key in keys)
                            if (string.IsNullOrWhiteSpace(transformHeader.OutgoingName))
                                responseHeaders.Add(key, response?.Headers.GetValues(key).ToArray());
                            else
                                headerValue.AddRange(response?.Headers.GetValues(key));

                        if (headerValue.Count > 0)
                        {
                            if (!responseHeaders.ContainsKey(transformHeader.OutgoingName))
                                responseHeaders.Add(transformHeader.OutgoingName, headerValue.ToArray());
                            else
                                responseHeaders[transformHeader.OutgoingName] = responseHeaders[transformHeader.OutgoingName].Concat(headerValue).ToArray();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $@"ComputeResponseHeaders Exception Message: {ex.Message}");
                throw new Exception("BadComputeResponseHeaders", ex);
            }
            return responseHeaders;
        }

        private async Task ProcessTransaction(DispatcherMessageHttpReq requestModel, string responseMessage)
        {
            _logger.LogInformation($@"Start add Reverse Transaction with trx : {requestModel?.TransactionId} ");

            if (!string.IsNullOrWhiteSpace(requestModel?.TransactionId))
            {
                (var flagResult, _) = await _activeMqHandler.AddTrxToQueue(requestModel, responseMessage);//todo: save in proxy too????

                if (flagResult)
                    _logger.LogDebug($@"Obj add to Trx Q success");
                else
                    _logger.LogError($@"Obj add to Trx Q failed Tid :{requestModel.TransactionId} -- reqMessage :{SmallDispatcherMessage.GetBase64(requestModel)} -- resMessage :{(!string.IsNullOrWhiteSpace(responseMessage) ? Convert.ToBase64String(Encoding.UTF8.GetBytes(responseMessage)) : "")}");
            }
            else
                _logger.LogError($@"Req NotReversible Tid is null");
        }

        private async Task<string> DecompressBrotliCompressedContent(HttpResponseMessage httpResponse)
        {
            string responseContent = null;
            if (httpResponse?.Content?.Headers?.ContentEncoding != null && httpResponse.Content.Headers.ContentEncoding.Select(c => c.ToLower()).Contains("br"))
            {
                using var brotli = new BrotliStream(await httpResponse.Content?.ReadAsStreamAsync(), CompressionMode.Decompress);
                using var streamReader = new StreamReader(brotli);
                responseContent = await streamReader.ReadToEndAsync();
            }
            return responseContent;
        }

        private string GetQueueNameByRefNumber(string coRelationId)
        {
            return coRelationId.SplitString(":").FirstOrDefault();

        }

    }
}
