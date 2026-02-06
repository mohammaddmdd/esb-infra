using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business
{
    public interface IHttpClientFactory
    {
        HttpClient GetOrCreate(Uri baseAddress);
        CookieContainer CookieContainer { get; set; }
    }
}
