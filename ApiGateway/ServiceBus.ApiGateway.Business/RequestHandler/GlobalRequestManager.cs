using AutoMapper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Throttle;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using IHttpClientFactory = ServiceBus.ApiGateway.Core.Business.IHttpClientFactory;

namespace ServiceBus.ApiGateway.Business.RequestHandler
{
    public class GlobalRequestManager: IGlobalRequestManager
    {
        private readonly BaseContext _context;
        private readonly IDashboardCacheService _cacheService;
        private readonly ILogger _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private object lifecycleMonitor = new object();
        //private readonly QueueConfiguration _queueConfig;
        //private readonly IQueueSend _queue;


        public GlobalRequestManager(
            BaseContext context,
            IDashboardCacheService cacheService,
            ILogger<GlobalRequestManager> logger,
            //QueueConfiguration QueueConfig,
            //IQueueSend activeMQueueAddQueue,
            IHttpClientFactory httpClientFactory 
        )
        {
            _context = context;
            _cacheService = cacheService;
            _logger = logger;
            //_queueConfig = QueueConfig;
            //_queue = activeMQueueAddQueue;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ResponseMessage> SendRequestAsync(HttpRequestMessage httpRequest, TimeSpan timeout)
        {
            _logger.HttpRequestInfo("Start Sending Async Request");
            httpRequest.Properties["ssl_validator"] = new Func<X509Certificate2, SslPolicyErrors, bool>((_, errors) => true);
            ResponseMessage responseMessage = null;
            using (var cts = new CancellationTokenSource())
            {
                var watcher = new Stopwatch();
                try
                {
                    var httpClient = _httpClientFactory.GetOrCreate(httpRequest.RequestUri);
                    watcher.Start();
                    cts.CancelAfter(timeout);
                    using (var httpResponse = await httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseContentRead, cts.Token))
                    {
                        cts.Cancel();
                        watcher.Stop();
                        _logger.LogInformation($@"Request ResponseTime:{watcher.ElapsedMilliseconds}ms");
                        if (httpResponse.Content.Headers?.ContentType?.MediaType == "text/html")
                        {
                            var responseContent = await (httpResponse.Content?.ReadAsStringAsync() ?? Task.FromResult("Content can not be read from response"));
                            _logger.EndpointReturnedHtmlResponse(responseContent);
                            throw ServiceBusServerException.EndpointReturnedHttpResponse();
                        }

                        if (httpResponse != null)
                        {
                            _logger.HttpRequestInfo($@"start Create ResponseMessage");

                            responseMessage = new ResponseMessage
                            {
                                HttpStatusCode = (int)httpResponse.StatusCode,
                                IsSuccessStatusCode = httpResponse.IsSuccessStatusCode,
                                ContentType = string.Join(",", httpResponse?.Content?.Headers.ContentType),
                                RequestUrl = httpRequest?.RequestUri?.AbsolutePath,
                                Content = await (httpResponse.Content?.ReadAsStringAsync() ?? Task.FromResult(string.Empty)),
                            };

                            lock (lifecycleMonitor)
                            {
                                foreach (Cookie cookie in _httpClientFactory.CookieContainer.GetCookies(httpRequest.RequestUri)?.Cast<Cookie>())
                                    responseMessage.Cookies.Add(cookie);
                            }

                            if (httpResponse.Content?.Headers.ContentEncoding != null)
                                responseMessage.Headers.Add(Constants.Header.ContentEncoding, httpResponse?.Content?.Headers.ContentEncoding.ToArray());

                        }
                        else
                        {
                            responseMessage = new ResponseMessage
                            {
                                IsSuccessStatusCode = false,
                                HttpStatusCode = (int)HttpStatusCode.RequestTimeout,
                                RequestUrl = httpRequest?.RequestUri?.AbsolutePath
                            };
                        }
                    }
                }
                catch (TaskCanceledException tce)
                {
                    responseMessage = new ResponseMessage
                    {
                        IsSuccessStatusCode = false,
                        HttpStatusCode = (int)HttpStatusCode.RequestTimeout,
                        RequestUrl = httpRequest?.RequestUri?.AbsolutePath
                    };
                    _logger.HttpRequestException($@"SendRequestAsync TaskCanceledException ResponseTime: { watcher.ElapsedMilliseconds}ms -- {tce.Message}", tce);
                }
                catch (HttpRequestException hre)
                {
                    _logger.HttpRequestException($@"SendRequestAsync HttpRequestException ResponseTime: { watcher.ElapsedMilliseconds}ms -- {hre.Message}", hre);
                    throw ServiceBusServerException.ErrorInHttpResponseMessage(HttpStatusCode.ServiceUnavailable);
                }
                catch (Exception ex)
                {
                    _logger.HttpRequestException($@"SendRequestAsync Exception Message ResponseTime: { watcher.ElapsedMilliseconds}ms -- {ex.Message}", ex);
                    throw ServiceBusServerException.ErrorInHttpResponseMessage(HttpStatusCode.ServiceUnavailable);
                }
            }
            _logger.HttpRequestInfo("End Sending Async Request");
            return responseMessage;
        }
    }
}
