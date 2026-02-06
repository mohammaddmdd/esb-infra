using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.InterFace;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public interface IRequestManager
    {
        Task<string> MakeDirectCoreServiceCall(string reqId, string endPointRequestBody, string requestUrl, Dictionary<string, string[]> requestHeaders = null);
        Task<string> MakeRestReqToEsb(string reqId, string content, string url, HttpMethod method, Dictionary<string, string> requestHeader = null);
        Task<string> CallUrlencodedByQeueue(string reqId, string requestBody, QueueExecutorZone requestZone, HttpMethodType method, string url, Dictionary<string, string[]> requestHeader = null);
        Task<string> CallRestByQueue(string reqId, string requestBody, QueueExecutorZone requestZone, HttpMethodType method, EndPointModel endPoint, Dictionary<string, string[]> requestHeader = null);
        Task<string> MakeDirectQueryStringFormatServiceCall(string reqId, string requestUrl);
        Task<string> CallQueryStringByQeueue(string reqId, QueueExecutorZone requestZone, HttpMethodType method, string url);
        Task<HttpResponseMessage> DirectQueryStringServiceCall(string reqId, string requestUrl);
        Task<Dictionary<string, string[]>> SignRequest(string reqId, Uri uri, string requestBody, string apiKey);
        Task<ResponseMessage> CallQueryStringByQeueueWithFullResponse(string reqId, QueueExecutorZone requestZone, HttpMethodType method, string url);
        Task<ResponseMessage> CallPostMethodByQeueueWithFullResponse(string reqId, QueueExecutorZone requestZone, HttpMethodType method, string url, string body);
    }

    public class RequestManager : IRequestManager
    {
        private readonly ILogger<RequestManager> _logger;
        private readonly Options _options;
        private readonly IActiveMqHandler _activeMqHandler;
        private readonly InterFace.IHttpClientFactory _httpClient;

        public RequestManager(
            ILogger<RequestManager> logger,
            Options options,
            IActiveMqHandler activeMqHandler,
            InterFace.IHttpClientFactory httpClient)
        {
            _logger = logger;
            _options = options;
            _activeMqHandler = activeMqHandler;
            _httpClient = httpClient;
        }

        public async Task<string> MakeRestReqToEsb(string reqId, string content, string url, HttpMethod method, Dictionary<string, string> requestHeader = null)
        {
            _logger.LogInformation($"RId-{reqId} - MakeRestReqToEsb url:{url}");

            string result = "";
            var watcher = new Stopwatch();
            var endpointRes = string.Empty;
            try
            {
                var uri = new Uri(url);
                var bodyBytes = Encoding.UTF8.GetBytes(content.Trim());
                var signedHeader = await SignRequest(reqId, bodyBytes, uri, _options.Esb.ApiKey);

                if (requestHeader == null)
                    requestHeader = new Dictionary<string, string>();

                requestHeader.Add("ApiKey", _options.Esb.ApiKey);
                requestHeader.Add("Accept-version", "2");
                requestHeader.Add("Signature", signedHeader);

                var client = _httpClient.CreateHttpClient();
                using (var httpRequest = CreateHttpRequest(reqId, requestHeader, uri))
                {
                    if (httpRequest.Method != HttpMethod.Get)
                    {
                        var byteArrayContent = new ByteArrayContent(bodyBytes);
                        byteArrayContent.Headers.Add("Content-Type", "application/json");
                        httpRequest.Content = byteArrayContent;
                    }

                    watcher.Start();
                    var response = await client.SendAsync(httpRequest);
                    watcher.Stop();
                    endpointRes = Encoding.UTF8.GetString(response.Content.ReadAsByteArrayAsync().Result);
                }
                result = endpointRes;
            }
            catch (Exception ex)
            {
                watcher.Stop();
                _logger.LogError(ex, $"RId-{reqId} - Error in Call Endpoint {ex.Message} ResTime:{watcher.ElapsedMilliseconds}ms");
            }

            _logger.LogInformation($"RId-{reqId} -Call Endpoint finished ResTime:{watcher.ElapsedMilliseconds}ms Res:{endpointRes}");

            return result;
        }

        public Task<string> SignRequest(string reqId, byte[] Content, Uri uri, string apiKey)
        {
            var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
            var dataToSign = Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{apiKey}#").Concat(Content).ToArray();
            string strSignedData;
            using (var rsa = new RSACryptoServiceProvider())
            {
				rsa.FromXmlString(_options.Esb.PrivateKey);
				var rsaParams = rsa.ExportParameters(true);
                var signedData = SignWithRsa.HashAndSignBytes(dataToSign, rsaParams);
                strSignedData = Convert.ToBase64String(signedData);
            }
            _logger.LogInformation($"RId-{reqId} - SignRequest");

            return Task.FromResult(strSignedData);
        }

        public Task<Dictionary<string, string[]>> SignRequest(string reqId, Uri uri, string requestBody, string apiKey)
        {
            string base64String;

            var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
            var dataToSign = Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{apiKey}#").Concat(Encoding.UTF8.GetBytes(requestBody.Trim())).ToArray();

            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(_options.Esb.PrivateKey);
                var rsaParams = rsa.ExportParameters(true);
                var signedData = SignWithRsa.HashAndSignBytes(dataToSign, rsaParams);
                base64String = Convert.ToBase64String(signedData);
            }
            var header = new Dictionary<string, string[]>
            {
                { "Signature", new string[] { base64String } },
                { "ApiKey",new string []{ apiKey } },
                { "Accept-version",new string []{ "2" } }
            };
            _logger.LogInformation($"RId-{reqId} - SignRequest");
            return Task.FromResult(header);
        }

        public async Task<string> MakeDirectCoreServiceCall(string reqId, string endPointRequestBody, string requestUrl, Dictionary<string, string[]> requestHeader = null)
        {
            _logger.LogInformation($"RId-{reqId} - DirectCallCore");
            var watcher = new Stopwatch();
            try
            {
                List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("usecaseXML", endPointRequestBody.Trim()) };

                HttpRequestMessage httpRequest = new HttpRequestMessage
                {
                    Method = new HttpMethod("POST"),
                    RequestUri = new Uri(requestUrl)
                };

                var content = new FormUrlEncodedContent(postData);
                httpRequest.Content = content;

                if (requestHeader != null)
                    foreach (KeyValuePair<string, string[]> header in requestHeader)
                        httpRequest.Headers.TryAddWithoutValidation(header.Key.Trim(), header.Value);

                var httpClient = _httpClient.CreateHttpClient();
                watcher.Start();
                var httpResponse = await httpClient.SendAsync(httpRequest);
                watcher.Stop();
                var endPointResponse = await httpResponse.Content?.ReadAsStringAsync();
                _logger.LogInformation($"RId-{reqId} - DirectCoreCall finish ResTime:{watcher.ElapsedMilliseconds}ms Res:{endPointResponse}");
                return endPointResponse;
            }
            catch (Exception ex)
            {
                watcher.Stop();
                _logger.LogError(ex, $"RId-{reqId} - Error in DirectCoreCall - {ex.Message} ResTime:{watcher.ElapsedMilliseconds}ms");
            }

            return string.Empty;
        }

        public async Task<string> CallUrlencodedByQeueue(string reqId, string requestBody, QueueExecutorZone requestZone, HttpMethodType method, string url, Dictionary<string, string[]> requestHeader = null)
        {
            var watcher = new Stopwatch();
            try
            {
                var simulatorOption = _options.Simulator;

                if (simulatorOption.UseSimulator && url.Contains(simulatorOption.SimulatorUrl))
                {
                    if (requestHeader == null)
                        requestHeader = new Dictionary<string, string[]>(); 

                    _logger.LogInformation($"Add headers of Simulator-RId:{reqId}");
                    AddHeader(requestHeader, "ApiKey", simulatorOption.ESBApiKey);
                    AddHeader(requestHeader, "ESBRequestGUID", reqId);
                }

                var request = new DispatcherMessageHttpReq
                {
                    RequestId = reqId,
                    RequestTimeout = TimeSpan.FromMilliseconds(_options.QueueConfiguration.TimeToLiveMilliSec),
                    X_Www_Form_Urlencoded_Content = requestBody,
                    HttpMethod = method,
                    RequestZone = requestZone,
                    ContentType = "application/x-www-form-urlencoded",
                    EndPointModel = new EndPointModel { EndPointUri = url },
                    ESBConnectionType = ESBConnectionType.PassThrough,
                    RequestHeaders = requestHeader
                };

                var response = SendHttpRequestByQueue(reqId, request);
                _logger.LogInformation($"RId- {reqId} Call Urlencoded ByQ finish.");
                return await response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{reqId} - Error Urlencoded ByQ - {ex.Message}");
            }
            return string.Empty;
        }

        public async Task<string> CallRestByQueue(string reqId, string requestBody, QueueExecutorZone requestZone, HttpMethodType method, EndPointModel endPoint, Dictionary<string, string[]> requestHeader = null)
        {
            try
            {
                var request = new DispatcherMessageHttpReq
                {
                    RequestId = reqId,
                    RequestTimeout = TimeSpan.FromMilliseconds(_options.QueueConfiguration.TimeToLiveMilliSec),
                    BodyBytes = Encoding.UTF8.GetBytes(requestBody),
                    HttpMethod = method,
                    RequestZone = requestZone,
                    ContentType = "application/json",
                    EndPointModel = endPoint,
                    ESBConnectionType = ESBConnectionType.PassThrough,
                    RequestHeaders = requestHeader
                };
                var response = SendHttpRequestByQueue(reqId, request);

                _logger.LogInformation($"RId- {reqId} CallRestByQueue finish.");
                return await response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{reqId} - Error in CallRestByQueue - {ex.Message}");
            }

            return string.Empty;
        }

        public async Task<string> MakeDirectQueryStringFormatServiceCall(string reqId, string requestUrl)
        {
            _logger.LogInformation($"RId-{reqId} - DirectCall");
            var watcher = new Stopwatch();
            try
            {
                HttpRequestMessage httpRequest = new HttpRequestMessage
                {
                    Method = new HttpMethod("Get"),
                    RequestUri = new Uri((requestUrl.ToString().Trim('&')).Trim('/'))

                };

                var httpClient = _httpClient.CreateHttpClient();
                watcher.Start();
                var httpResponse = await httpClient.SendAsync(httpRequest);
                watcher.Stop();
                var endPointResponse = await httpResponse.Content?.ReadAsStringAsync();
                _logger.LogInformation($"RId-{reqId} - DirectCall finish ResTime:{watcher.ElapsedMilliseconds}ms Res:{endPointResponse}");
                return endPointResponse;
            }
            catch (Exception ex)
            {
                watcher.Stop();
                _logger.LogError(ex, $"RId-{reqId} - Error in DirectCall - {ex.Message} ResTime:{watcher.ElapsedMilliseconds}ms");
            }

            return string.Empty;
        }

        public async Task<HttpResponseMessage> DirectQueryStringServiceCall(string reqId, string requestUrl)
        {
            _logger.LogInformation($"RId-{reqId} - DirectCall");
            var watcher = new Stopwatch();
            HttpResponseMessage httpResponse = null;
            try
            {
                var httpRequest = new HttpRequestMessage
                {
                    Method = new HttpMethod("Get"),
                    RequestUri = new Uri(requestUrl.Trim('&').Trim('/'))
                };

                var httpClient = _httpClient.CreateHttpClient();
                watcher.Start();
                httpResponse = await httpClient.SendAsync(httpRequest);
                watcher.Stop();

                _logger.LogInformation($"RId-{reqId} - DirectCall finish ResTime:{watcher.ElapsedMilliseconds}ms");
            }
            catch (Exception ex)
            {
                watcher.Stop();
                _logger.LogError(ex, $"RId-{reqId} - Error in DirectCall - {ex.Message} ResTime:{watcher.ElapsedMilliseconds}ms");
            }

            return httpResponse;
        }


        public async Task<string> CallQueryStringByQeueue(string reqId, QueueExecutorZone requestZone, HttpMethodType method, string url)
        {
            try
            {
                var request = new DispatcherMessageHttpReq
                {
                    RequestId = reqId,
                    RequestTimeout = TimeSpan.FromMilliseconds(_options.QueueConfiguration.TimeToLiveMilliSec),
                    HttpMethod = method,
                    RequestZone = requestZone,
                    ContentType = "text/plain",
                    EndPointModel = new EndPointModel { EndPointUri = url },
                    ESBConnectionType = ESBConnectionType.PassThrough
                };
                var response = SendHttpRequestByQueue(reqId, request);
                _logger.LogInformation($"RId- {reqId} Call QueryString ByQ finish.");
                return await response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{reqId} - Error QueryString ByQ - {ex.Message}");
            }
            return string.Empty;
        }

        public async Task<ResponseMessage> CallQueryStringByQeueueWithFullResponse(string reqId, QueueExecutorZone requestZone, HttpMethodType method, string url)
        {
            ResponseMessage response = null;
            try
            {
                var request = new DispatcherMessageHttpReq
                {
                    RequestId = reqId,
                    RequestTimeout = TimeSpan.FromMilliseconds(_options.QueueConfiguration.TimeToLiveMilliSec),
                    HttpMethod = method,
                    RequestZone = requestZone,
                    ContentType = "application/json",
                    EndPointModel = new EndPointModel { EndPointUri = url },
                    ESBConnectionType = ESBConnectionType.PassThrough
                };
                response = await SendHttpRequestByQueueWithFullResponse(reqId, request);
                _logger.LogInformation($"RId- {reqId} CallQueryStringByQeueueWithFullResponse finish.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{reqId} - Error CallQueryStringByQeueueWithFullResponse - {ex.Message}");
            }
            return response;
        }

        public async Task<ResponseMessage> CallPostMethodByQeueueWithFullResponse(string reqId, QueueExecutorZone requestZone, HttpMethodType method, string url, string body)
        {
            ResponseMessage response = null;
            try
            {
                var request = new DispatcherMessageHttpReq
                {
                    RequestId = reqId,
                    RequestTimeout = TimeSpan.FromMilliseconds(_options.QueueConfiguration.TimeToLiveMilliSec),
                    HttpMethod = method,
                    RequestZone = requestZone,
                    ContentType = "application/json",
                    EndPointModel = new EndPointModel { EndPointUri = url },
                    ESBConnectionType = ESBConnectionType.PassThrough,
                    BodyBytes = Encoding.UTF8.GetBytes(body)
                };
                response = await SendHttpRequestByQueueWithFullResponse(reqId, request);
                _logger.LogInformation($"RId- {reqId} CallPostMethodByQeueueWithFullResponse finish.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId-{reqId} - Error CallPostMethodByQeueueWithFullResponse - {ex.Message}");
            }
            return response;
        }



        #region PrivateMethod

        private async Task<string> SendHttpRequestByQueue(string reqId, DispatcherMessageHttpReq model)
        {
            _logger.LogInformation($"RId- {reqId} SendToQWaitForResponse.");

            var qModel = _activeMqHandler.CreateActiveMqProxyMessage(reqId, model.RequestZone, model.ToJson());

            var responseMessage = await _activeMqHandler.SendingToQueueWaitForResponse(qModel);

            _logger.LogInformation($"RId- {reqId} Res received.");
            return responseMessage?.Content;
        }
        private async Task<ResponseMessage> SendHttpRequestByQueueWithFullResponse(string reqId, DispatcherMessageHttpReq model)
        {
            _logger.LogInformation($"RId- {reqId} SendToQWaitForResponse.");

            var qModel = _activeMqHandler.CreateActiveMqProxyMessage(reqId, model.RequestZone, model.ToJson());

            var responseMessage = await _activeMqHandler.SendingToQueueWaitForResponse(qModel);

            _logger.LogInformation($"RId- {reqId} Res received.");
            return responseMessage;
        }
        private HttpRequestMessage CreateHttpRequest(string reqId, Dictionary<string, string> headers, Uri uri)
        {
            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = uri
            };
            headers.ToList().ForEach(a => { httpRequest.Headers.Add(a.Key, a.Value); });

            _logger.LogInformation($"RId- {reqId} HttpReq Created.");
            return httpRequest;
        }
        private void AddHeader(Dictionary<string, string[]> requestHeader, string headerKey, string headerValue)
        {
            if (!requestHeader.ContainsKey(headerKey))
                requestHeader.Add(headerKey, new string[] { headerValue });
            else
                requestHeader[headerKey] = new string[] { headerValue };
        }

        #endregion

    }
}
