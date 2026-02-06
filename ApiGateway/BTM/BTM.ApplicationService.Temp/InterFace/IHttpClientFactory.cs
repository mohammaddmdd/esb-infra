using System.Net;
using System.Net.Http;

namespace ServiceBus.ApiGateway.BTM.InterFace
{
    public interface IHttpClientFactory
    {
        HttpClient CreateHttpClient();
        CookieContainer CookieContainer { get; set; }
    }
}
