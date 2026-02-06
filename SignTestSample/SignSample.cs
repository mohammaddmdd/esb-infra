using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace SignTestSample
{
    public class SignSample
    {
        private const string PrivateKey = "<RSAKeyValue><Modulus>.....</RSAKeyValue>";
        private const string Url = "http://localhost:12000/Charging/reverse";
        private const string ApiKey = "11111111-1111-1111-1111-111111111111";
        private static HttpClient _httpClient;

        private static void SendHttpReq()
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
            var body = JsonConvert.SerializeObject(new { Guid = "esbfn22020040212493338760bc6c5d92ea4c92942f4d3b78a0537e", ProductItems = "6846", TraceNo = "2", ReferenceNo = "11" });
            var bodyBytes = Encoding.UTF8.GetBytes(body);
            var uri = new Uri(Url);
            var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
            var dataToSign = Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{ApiKey}#").Concat(bodyBytes).ToArray();
            //var stringData = Encoding.UTF8.GetString(Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{ApiKey}#").Concat(bodyBytes).ToArray());
            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(PrivateKey);
            var rsaParams = rsa.ExportParameters(true);
            var signedData = HashAndSignBytes(dataToSign, rsaParams);
            var strSignedData = Convert.ToBase64String(signedData);
            var headers = new Dictionary<string, string> { { "ApiKey", ApiKey }, { "Signature", strSignedData } };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 |
                                                   SecurityProtocolType.Tls11 |
                                                   SecurityProtocolType.Tls;

            using (_httpClient = new HttpClient())
            using (var httpRequest = CreateHttpRequest(headers, uri))
            {
                var byteArrayContent = new ByteArrayContent(bodyBytes);
                byteArrayContent.Headers.Add("Content-Type", "application/json");
                httpRequest.Content = byteArrayContent;

                var httpResponse = _httpClient.SendAsync(httpRequest).Result;
                var responseBody = httpResponse.Content.ReadAsStringAsync().Result;
            }

        }
        public static byte[] HashAndSignBytes(byte[] dataToSign, RSAParameters key)
        {
            try
            {
                // Create a new instance of RSACryptoServiceProvider using the  
                // key from RSAParameters.  
                var rsAalg = new RSACryptoServiceProvider();

                rsAalg.ImportParameters(key);

                // Hash and sign the data. Pass a new instance of SHA1CryptoServiceProvider 
                // to specify the use of SHA1 for hashing. 
                return rsAalg.SignData(dataToSign, new SHA1CryptoServiceProvider());
            }
            catch (CryptographicException e)
            {
                Console.WriteLine(e.Message);

                return null;
            }
        }

        private static HttpRequestMessage CreateHttpRequest(Dictionary<string, string> headers, Uri uri)
        {
            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = uri
            };

            headers.ToList().ForEach(a => { httpRequest.Headers.Add(a.Key, a.Value); });

            return httpRequest;

        }

    }
}
