using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ProxyApi.Helper
{
    public static class MimeTypes
    {
        public static class Application
        {
            public const string Json = "application/json";
            public const string Xml = "application/xml";
            public const string Urlencoded = "application/x-www-form-urlencoded";
            public const string Zip = "application/zip";
        }
        public static class Text
        {
            public const string Html = "text/html";
            public const string Plain = "text/plain";
            public const string Xml = "text/xml";
        }
    }

    //useless class
    public class HttpClientHelper : IDisposable
    {
        private HttpClient _client;
        public HttpClientHelper()
        {
            _client = new HttpClient();
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            _client.DefaultRequestHeaders.Accept.Clear();
        }

        public void Dispose()
        {
            ((IDisposable)_client).Dispose();
        }
        public async Task<string> SendHttpRequest(HttpMethod method, string url, string content, string contentType, string acceptType, Dictionary<string, string> headers = null)
        {
            string result = string.Empty;
            acceptType = acceptType?.ToLower();
            contentType = contentType?.ToLower();
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(acceptType));
            var httpRequestMessage = new HttpRequestMessage
            {
                Method = method,
                RequestUri = new Uri(url)
            };
            if (headers == null)
                headers = new Dictionary<string, string>();
            
            foreach (var item in headers)
                httpRequestMessage.Headers.Add(item.Key, item.Value);
            
            switch (method.Method)
            {
                case "POST" when contentType == MimeTypes.Application.Json:
                    {
                        HttpContent httpContent = new StringContent(content, Encoding.UTF8, MimeTypes.Application.Json);
                        httpRequestMessage.Content = httpContent;
                        break;
                    }
                case "POST" when contentType == MimeTypes.Application.Urlencoded:
                    {
                        HttpContent httpContent = new FormUrlEncodedContent(new[] { new KeyValuePair<string, string>("usecaseXML", content) });
                        httpContent.Headers.ContentType = new MediaTypeHeaderValue(MimeTypes.Application.Urlencoded);
                        httpRequestMessage.Content = httpContent;
                        break;
                    }
                case "POST" when (contentType == MimeTypes.Application.Xml || contentType == MimeTypes.Text.Xml):
                    {
                        HttpContent httpContent = new StringContent(content, Encoding.UTF8);
                        httpRequestMessage.Content = httpContent;
                        break;
                    }
                default:
                    break;
            }
            try
            {
                HttpResponseMessage response = await _client.SendAsync(httpRequestMessage);
                if (response.IsSuccessStatusCode)
                    result = await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
            }
            return result;
        }
    }
}
