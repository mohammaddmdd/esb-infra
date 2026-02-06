using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;

namespace Shaparak
{
    public class RequestManager
    {        
        private HttpClient _httpClient;
        public RequestManager() {
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 |
                                                   SecurityProtocolType.Tls11 |
                                                   SecurityProtocolType.Tls;
            _httpClient = CreateClient();
        }

        public (HttpResponseMessage httpResponse, string responseBody) SendHttpReqSingle(Uri uri, byte[] bodyBytes, Dictionary<string, string> headers)
        {
            try
            {
                using var httpRequest = CreateHttpRequest(headers, uri);
                if (httpRequest.Method != HttpMethod.Get)
                {
                    var fileContents = bodyBytes;
                    var byteArrayContent = new ByteArrayContent(fileContents);
                    byteArrayContent.Headers.Add("Content-Type", "application/json");
                    httpRequest.Content = byteArrayContent;
                }

                var httpResponse = _httpClient.SendAsync(httpRequest).Result;
                var responseBody = httpResponse.Content.ReadAsStringAsync().Result;
                

                return (httpResponse ,responseBody);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public HttpClient CreateClient()
        {
            try
            {
                var socketHandler = new SocketsHttpHandler
                {
                    SslOptions = { RemoteCertificateValidationCallback = (sender, cert, chain, errors) => true },
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                    UseCookies = false,
                    CookieContainer = null
                };
                var httpClient = new HttpClient(socketHandler, false);
                httpClient.DefaultRequestHeaders.ConnectionClose = false;
                
                return httpClient;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public (HttpResponseMessage httpResponse, string responseBody) SendHttpReqByClient(Uri uri, byte[] bodyBytes, Dictionary<string, string> headers, HttpClient client)
        {
            try
            {
                using var httpRequest = CreateHttpRequest(headers, uri);
                if (httpRequest.Method != HttpMethod.Get)
                {
                    var fileContents = bodyBytes;
                    var byteArrayContent = new ByteArrayContent(fileContents);
                    byteArrayContent.Headers.Add("Content-Type", "application/json");
                    httpRequest.Content = byteArrayContent;
                }
                var httpResponse = client.SendAsync(httpRequest).Result;
                var responseBody = httpResponse.Content.ReadAsStringAsync().Result;

                return (httpResponse, responseBody);
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public (HttpResponseMessage httpResponse, string responseBody) SendHttpReq(Uri uri, byte[] bodyBytes, Dictionary<string, string> headers)
        {
            try
            {                
                var socketHandler = new SocketsHttpHandler
                {
                    SslOptions = { RemoteCertificateValidationCallback = (sender, cert, chain, errors) => true },
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                    UseCookies=false,
                    CookieContainer=null
                };
                using var httpClient = new HttpClient(socketHandler,false);
                httpClient.DefaultRequestHeaders.ConnectionClose = false;
                using var httpRequest = CreateHttpRequest(headers, uri);
                if (httpRequest.Method != HttpMethod.Get)
                {
                    var fileContents = bodyBytes;
                    var byteArrayContent = new ByteArrayContent(fileContents);
                    byteArrayContent.Headers.Add("Content-Type", "application/json");
                    httpRequest.Content = byteArrayContent;
                }                
                var httpResponse = httpClient.SendAsync(httpRequest).Result;
                var responseBody = httpResponse.Content.ReadAsStringAsync().Result;

                return (httpResponse, responseBody);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static string GenerateNewTid(string id, bool isGenerateFourPartTrxId = false)
        {
            string trxId;
            var code = 'C' + id;
            var guid = Guid.NewGuid().ToString().Replace("-", "");
            if (isGenerateFourPartTrxId)
            {
                var date = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                trxId = $"{code}-E{guid}-{date}-{GetStringCheckSum("E" + code + guid + date)}";
            }
            else
                trxId = $"{code}-E{guid}-{GetStringCheckSum("E" + code + guid)}";

            return trxId;
        }

        private static HttpRequestMessage CreateHttpRequest(Dictionary<string, string> headers, Uri uri)
        {
            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = uri
            };

            headers.ToList().ForEach(a => { httpRequest.Headers.TryAddWithoutValidation(a.Key, a.Value); });

            return httpRequest;

        }

        private static int GetStringCheckSum(string input) => input.Sum(c => c);
    }
}
