using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Interface
{
    public interface IHttpClientFactoryDefault
    {
        KeyValuePair<HttpClient, X509Certificate> GetOrCreate(CertificateByThumbPrintModel certificateByThumbPrintModel);
        CookieContainer CookieContainer { get; set; }
    }
}
