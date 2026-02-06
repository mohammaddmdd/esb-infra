using System;
using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Http
{

    public interface IHttpClientServiceResolver
    {
        IHttpClientFactoryDefault GetServiceByName(bool includeCert, bool ignoreCookie);
    }

    public class HttpClientServiceResolver : IHttpClientServiceResolver
    {
        private readonly IHttpClientFactoryDefault _httpClientFactoryWithoutCookie;
        private readonly IHttpClientFactoryDefault _httpClientFactoryByThumbPrintWithoutCookie;
        private readonly IHttpClientFactoryDefault _httpClientFactory;
        private readonly IHttpClientFactoryDefault _httpClientFactoryByThumbPrint;

        public HttpClientServiceResolver(
            HttpClientFactoryWithoutCookie httpClientFactoryWithoutCookie,
            HttpClientFactoryByThumbPrintWithoutCookie httpClientFactoryByThumbPrintWithoutCookie,
            HttpClientFactoryWithSocketsHttpHandlerSetting httpClientFactory,
            HttpClientFactoryByThumbPrint httpClientFactoryByThumbPrint
            )
        {
            _httpClientFactoryWithoutCookie = httpClientFactoryWithoutCookie;
            _httpClientFactoryByThumbPrintWithoutCookie = httpClientFactoryByThumbPrintWithoutCookie;
            _httpClientFactory = httpClientFactory;
            _httpClientFactoryByThumbPrint = httpClientFactoryByThumbPrint;
        }

        public IHttpClientFactoryDefault GetServiceByName(bool includeCert, bool ignoreCookie)
        {

            switch (includeCert)
            {
                case true: return ignoreCookie ? _httpClientFactoryByThumbPrintWithoutCookie : _httpClientFactoryByThumbPrint;
                case false: return ignoreCookie ? _httpClientFactoryWithoutCookie : _httpClientFactory;
            }
        }
    }
}
