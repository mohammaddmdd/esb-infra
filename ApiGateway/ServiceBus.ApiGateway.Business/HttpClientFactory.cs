using ServiceBus.ApiGateway.Core.Business;
using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using IHttpClientFactory = ServiceBus.ApiGateway.Core.Business.IHttpClientFactory;

namespace ServiceBus.ApiGateway.Business
{
    public class HttpClientFactory : IHttpClientFactory
    {
        private readonly ConcurrentDictionary<Uri, Lazy<HttpClient>> _httpClients;
        private readonly DispatcherOptions _option;
        private static CookieContainer _cookieContainer = new CookieContainer();
        CookieContainer IHttpClientFactory.CookieContainer { get => _cookieContainer; set => _cookieContainer = value; }

        public HttpClientFactory(DispatcherOptions option)
        {
            ServicePointManager.DnsRefreshTimeout = option.DnsRefreshTimeout;
            ServicePointManager.DefaultConnectionLimit = option.DefaultConnectionLimit;
            ServicePointManager.MaxServicePointIdleTime = option.ConnectionIdleTime;
            ServicePointManager.ReusePort = true;
            _httpClients = new ConcurrentDictionary<Uri, Lazy<HttpClient>>();
            _option = option;
        }

        public HttpClient GetOrCreate(Uri baseAddress)
        {
            var clientResult = _httpClients.GetOrAdd(baseAddress,
                             uri => new Lazy<HttpClient>(() =>
                             {
                                 var httpClientHandler = new HttpClientHandler
                                 {
                                     MaxConnectionsPerServer = _option.MaxConnectionPerUri,
                                     ServerCertificateCustomValidationCallback = ValidationCallback,
                                     SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls | SslProtocols.Tls11,
                                     CookieContainer = _cookieContainer
                                 };

                                 if (_option.AutomaticDecompression)
                                     httpClientHandler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

                                 var client = new HttpClient(httpClientHandler, disposeHandler: false) { BaseAddress = baseAddress };
                                 SetRequestTimeout(TimeSpan.FromMilliseconds(_option.ClientRequestTimeout), client);
                                 SetConnectionLeaseTimeout(baseAddress, client, _option);
                                 return client;
                             },
                             LazyThreadSafetyMode.ExecutionAndPublication)).Value;
            return clientResult;
        }

        public void Dispose()
        {
            foreach (var httpClient in _httpClients.Values)
            {
                httpClient.Value.Dispose();
            }
        }

        private static void SetConnectionLeaseTimeout(Uri baseAddress, HttpClient client, DispatcherOptions options)
        {
            client.DefaultRequestHeaders.ConnectionClose = false;
            ServicePoint sp = ServicePointManager.FindServicePoint(baseAddress);
            sp.ConnectionLimit = options.MaxConnectionPerUri;
            sp.MaxIdleTime = options.ConnectionIdleTime;
            sp.ConnectionLeaseTimeout = options.ConnectionLeaseTimeout;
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
}