using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ProxyApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HarimProxyController : ControllerBase
    {
         private readonly ILogger<ProxyController> _logger;

        public HarimProxyController(ILogger<ProxyController> logger)
        {
            _logger = logger;
        }

        public object Post(Input input)
        {
            _logger.LogDebug($"Try to proxy request: {input.ToJson()}");
            object result;
            string  resultString;
            try
            {
                var request = new HttpRequestMessage
                {
                    RequestUri = new Uri(input.Url),
                    Method = HttpMethod.Post,
                    Content = new StringContent(input.Body, Encoding.UTF8, "application/json")
                };

                foreach (var (key, value) in Request.Headers)
                    if (key != "Expect")
                    {
                        //request.Headers.Set(key, value.First());
                        request.Headers.Remove(key);
                        request.Headers.Add(key, value.First());
                        _logger.LogDebug("Header[" + key + "] = [" + value.First() + "]");
                    }

                using (var httpClientHandler = new HttpClientHandler())
                {
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.DefaultConnectionLimit = 9999;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls
                                                           | SecurityProtocolType.Tls11
                                                           | SecurityProtocolType.Tls12;

                    ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                    httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => 
                        true;

                    using (var client = new HttpClient(httpClientHandler,true))
                    {
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        var response = client.SendAsync(request).Result;
                        var responseByte = response.Content.ReadAsByteArrayAsync().Result;
                        resultString = Encoding.UTF8.GetString(responseByte);
                        _logger.LogDebug(" result: " + resultString);
                        result = resultString.JsonDeserialize<string>();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return StatusCode(500);
            }

            _logger.LogDebug("Proxy finished. result: " + resultString);
            
            return Content(result.ToString(),"application/json");
        }

        public class Input
        {
            public string Body { get; set; } = "";
            public string Url { get; set; } = "";
        }
    }
}