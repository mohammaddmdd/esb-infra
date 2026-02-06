using Microsoft.Extensions.Options;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace ServiceBus.ApiGateway.BTM.GeneralModels
{
    public class HttpClientFactory : InterFace.IHttpClientFactory
    {
        private HttpClient _httpClient;
        private static CookieContainer _cookieContainer = new CookieContainer();
        CookieContainer InterFace.IHttpClientFactory.CookieContainer { get => _cookieContainer; set => _cookieContainer = value; }

        public HttpClientFactory(IOptions<Options> options )
        {
            HttpClientHandler httpClientHandler = new HttpClientHandler
            {
                MaxConnectionsPerServer = int.MaxValue,
                ServerCertificateCustomValidationCallback = ValidationCallback,
                SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls | SslProtocols.Tls11,
                CookieContainer = _cookieContainer
            };

            if (options.Value.Btm.AutomaticDecompression)
            {
                httpClientHandler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
            }

            _httpClient = new HttpClient(httpClientHandler);

            if (options.Value.Btm.RequestTimeout!= 0)
            {
                _httpClient.Timeout = TimeSpan.FromMilliseconds(options.Value.Btm.RequestTimeout);
            }
        }

        public HttpClient CreateHttpClient()
        {
            return _httpClient;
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
