using System;
using System.IO;
using System.Text;
using System.Net.Http;
using PodIpgServiceCall.Shared;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace PodIpgServiceCall
{
    public class PodIpgService
    {
        private static HttpClient _httpClient;
        public async Task SendHttpRequset()
        {
            Console.OutputEncoding = Encoding.UTF8;
            string body = string.Empty;
            string currentDirName = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), @"..\..\.."));
            using (StreamReader r = new StreamReader($"{currentDirName}/{PodIpgServiceCallConsts.JsonFileName}"))
            {
                body = r.ReadToEnd();
            };
            var bodyBytes = Encoding.UTF8.GetBytes(body);
            var uri = new Uri(PodIpgServiceCallConsts.Url);
            var headers = new Dictionary<string, string>
            {
                { PodIpgServiceCallConsts.ApiKey, PodIpgServiceCallConsts.ApiKeyValue },
                { PodIpgServiceCallConsts.AcceptVersion, PodIpgServiceCallConsts.AcceptVersionValue},
                { PodIpgServiceCallConsts.AcceptEncoding, PodIpgServiceCallConsts.AcceptEncodingValue },
            };

            using (_httpClient = new HttpClient())
            using (var httpRequest = CreateHttpRequest(headers, uri))
            {
                httpRequest.Content = new ByteArrayContent(bodyBytes);
                var response = await _httpClient.SendAsync(httpRequest);
                var responseByte = await response.Content.ReadAsByteArrayAsync();
                var resultString = Encoding.UTF8.GetString(responseByte);
                // var result = JsonConvert.DeserializeObject<Result>(resultString);
                Console.WriteLine(resultString);

            }

        }
        private static HttpRequestMessage CreateHttpRequest(Dictionary<string, string> headers, Uri uri)
        {
            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod(HttpMethod.Post.ToString()),
                RequestUri = uri
            };
            foreach (var item in headers)
            {
                httpRequest.Headers.Add(item.Key, item.Value);
            }

            return httpRequest;

        }
    }
}
