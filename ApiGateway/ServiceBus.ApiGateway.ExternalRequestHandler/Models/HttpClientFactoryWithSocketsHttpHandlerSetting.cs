using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Threading;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Models
{
    public class HttpClientFactoryWithSocketsHttpHandlerSetting : IHttpClientFactoryDefault
    {
        private readonly ConcurrentDictionary<string, Lazy<HttpClient>> _httpClients;
        private HttpClient _httpClient;
        private static CookieContainer _cookieContainer = new CookieContainer();
        private readonly ILogger<HttpClientFactoryWithSocketsHttpHandlerSetting> _logger;
        public CookieContainer CookieContainer { get => _cookieContainer; set => _cookieContainer = value; }
        private readonly RRMConfiguration _config;
        private readonly bool _ignoreCookie;

        public HttpClientFactoryWithSocketsHttpHandlerSetting(RRMConfiguration config, ILogger<HttpClientFactoryWithSocketsHttpHandlerSetting> logger, bool ignoreCookie = false)
        {
            _logger = logger;
            _config = config;
            _ignoreCookie = ignoreCookie;
            _httpClients = new ConcurrentDictionary<string, Lazy<HttpClient>>();
            ServicePointManager.DnsRefreshTimeout = _config.DnsRefreshTimeout;
            ServicePointManager.DefaultConnectionLimit = config.DefaultConnectionLimit;
            ServicePointManager.MaxServicePointIdleTime = config.ConnectionIdleTime;
            ServicePointManager.ReusePort = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

            var socketHandler = new SocketsHttpHandler
            {
                MaxConnectionsPerServer = _config.MaxConnectionPerUri,
                PooledConnectionIdleTimeout = TimeSpan.FromMilliseconds(_config.ConnectionIdleTime),
                PooledConnectionLifetime = TimeSpan.FromMilliseconds(_config.ConnectionLeaseTimeout),
                CookieContainer = _cookieContainer,
                SslOptions =
                {
                    RemoteCertificateValidationCallback = (sender, certificate, chain, errors) => true
                }
            };

            if (ignoreCookie)
            {
                socketHandler.CookieContainer = null;
                socketHandler.UseCookies = false;
            }

            if (_config.AutomaticDecompression)
                socketHandler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            _httpClient = new HttpClient(socketHandler);

            if (_config.HttpClientTimeOut != 0)
            {
                _httpClient.Timeout = TimeSpan.FromMilliseconds(_config.HttpClientTimeOut);
            }
        }

        public KeyValuePair<HttpClient, X509Certificate> GetOrCreate(CertificateByThumbPrintModel certificateByThumbPrintModel)
        {
            if (string.IsNullOrEmpty(certificateByThumbPrintModel.ExtraKey))
                return new KeyValuePair<HttpClient, X509Certificate>(_httpClient, null);
            else
            {
                var clientResult = _httpClients.GetOrAdd(certificateByThumbPrintModel.ExtraKey,
                            uri => new Lazy<HttpClient>(() =>
                            {                                
                                var socketHandler = new SocketsHttpHandler
                                {
                                    MaxConnectionsPerServer = _config.MaxConnectionPerUri,
                                    PooledConnectionIdleTimeout = TimeSpan.FromMilliseconds(_config.ConnectionIdleTime),
                                    PooledConnectionLifetime = TimeSpan.FromMilliseconds(_config.ConnectionLeaseTimeout),
                                    CookieContainer = _cookieContainer,
                                    SslOptions =
                                    {
                                         RemoteCertificateValidationCallback = (sender, cert, chain, errors) => true
                                    }
                                };

                                if (_ignoreCookie)
                                {
                                    socketHandler.CookieContainer = null;
                                    socketHandler.UseCookies = false;
                                }

                                if (_config.AutomaticDecompression)
                                    socketHandler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;                                

                                var client = new HttpClient(socketHandler, disposeHandler: false);

                                SetConnectionConfiguration(client, _config);

                                return client;
                            },

                            LazyThreadSafetyMode.ExecutionAndPublication)).Value;
                
                return new KeyValuePair<HttpClient, X509Certificate>(clientResult, null);
            }
        }

        private static void SetConnectionConfiguration(HttpClient client, RRMConfiguration config)
        {
            client.DefaultRequestHeaders.ConnectionClose = false;
            SetRequestTimeout(TimeSpan.FromMilliseconds(config.HttpClientTimeOut), client);
        }

        private static void SetRequestTimeout(TimeSpan? timeout, HttpClient client)
        {
            if (timeout.HasValue)
            {
                client.Timeout = timeout.Value;
            }
        }

        private static bool ValidationCallback(HttpRequestMessage httpRequestMessage, X509Certificate2 certificate, X509Chain chain, SslPolicyErrors errors)
        {
            if (httpRequestMessage.Properties.TryGetValue("ssl_validator", out object value) && value is Func<X509Certificate2, SslPolicyErrors, bool> validator)
            {
                return validator(certificate, errors);
            }

            return false;
        }
    }

    public class HttpClientFactoryWithoutCookie : HttpClientFactoryWithSocketsHttpHandlerSetting
    {
        public HttpClientFactoryWithoutCookie(RRMConfiguration _config, ILogger<HttpClientFactoryWithSocketsHttpHandlerSetting> logger) : base(_config, logger, true)
        {
        }
    }
}

