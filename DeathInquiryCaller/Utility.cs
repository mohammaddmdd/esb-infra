using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Serilog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;


namespace DeathInquiryCaller
{
    internal class Utility
    {
        public string BodyBuilder(string Date)
        {
            var request = Date + "," + Date;
            request = Convert.ToBase64String(Encoding.UTF8.GetBytes(request));
            var builder = new StringBuilder();
            builder.Append(@"{""FileName"":""");
            builder.Append(Date);
            builder.Append(@""", ""index"":1, ""Data"":""");
            builder.Append(request);
            builder.Append(@"""}");
            return builder.ToString();
        }
        public string SendHttpReq(string Url, string body, string ApiKey = null, string PrivateKey = null, string signature = null)
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
            body.Trim();
            var bodyBytes = Encoding.UTF8.GetBytes(body);
            var uri = new Uri(Url);
            //var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
            //var dataToSign = Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{ApiKey}#").Concat(bodyBytes).ToArray();
            // var stringData = Encoding.UTF8.GetString(Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{ApiKey}#").Concat(bodyBytes).ToArray());
            //var rsa = new RSACryptoServiceProvider();
            //rsa.FromXmlString(PrivateKey);
            //var rsaParams = rsa.ExportParameters(true);
            //var signedData = SignWithRsa.HashAndSignBytes(dataToSign, rsaParams);

            //var strSignedData = Convert.ToBase64String(signedData);

            var headers = new Dictionary<string, string> { { "ApiKey", ApiKey } };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 |
                                                   SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            using (HttpClient _httpClient = new HttpClient())
            using (var httpRequest = CreateHttpRequest(headers, uri))
            {
                if (httpRequest.Method != HttpMethod.Get)
                {
                    var fileContents = bodyBytes;
                    var byteArrayContent = new ByteArrayContent(fileContents);
                    byteArrayContent.Headers.Add("Content-Type", "application/json");
                    if (!string.IsNullOrEmpty(signature))
                        byteArrayContent.Headers.Add("Signature", signature);

                    httpRequest.Content = byteArrayContent;
                }
               
                var httpResponse = _httpClient.SendAsync(httpRequest).Result;
                var responseBody = httpResponse.Content.ReadAsStringAsync().Result;

                return responseBody;
            }

        }
        public HttpRequestMessage CreateHttpRequest(Dictionary<string, string> headers, Uri uri)
        {
            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = uri
            };

            headers.ToList().ForEach(a => { httpRequest.Headers.Add(a.Key, a.Value); });

            return httpRequest;
        }
        public int DateDiff(string start, string end)
        {
            PersianCalendar persianCalendar = new PersianCalendar();
            int sYear, sMonth, sDay;
            int.TryParse(start.Substring(0, 4), out sYear);
            int.TryParse(start.Substring(4, 2), out sMonth);
            int.TryParse(start.Substring(6, 2), out sDay);

            DateTime gStart = new DateTime(sYear, sMonth, sDay, persianCalendar);

            int eYear, eMonth, eDay;
            int.TryParse(end.Substring(0, 4), out eYear);
            int.TryParse(end.Substring(4, 2), out eMonth);
            int.TryParse(end.Substring(6, 2), out eDay);

            DateTime gEnd = new DateTime(eYear, eMonth, eDay, persianCalendar);

            var diff = gEnd.Subtract(gStart);
            return Convert.ToInt32(diff.TotalDays);
        }
        public string DateAdder(string date, int days)
        {
            PersianCalendar pc = new PersianCalendar();
            int.TryParse(date.Substring(0, 4), out int Year);
            int.TryParse(date.Substring(4, 2), out int Month);
            int.TryParse(date.Substring(6, 2), out int Day);
            DateTime Start = new DateTime(Year, Month, Day, pc);
            var newDay = Start.AddDays(days);

            var pdate = string.Format("{0}{1}{2}", pc.GetYear(newDay).ToString("0000"), pc.GetMonth(newDay).ToString("00"), pc.GetDayOfMonth(newDay).ToString("00"));
            return pdate;
        }
        public bool RequestHandler(string startTime, string apiKey, string privateKey, IConfigurationRoot configuration)
        {
            var utility = new Utility();
            try
            {
                var body = utility.BodyBuilder(startTime);
                var uploadResponse = utility.SendHttpReq(configuration.GetSection("UploadUrl").Value, body, apiKey, privateKey);
                var uploadReponseclass = JsonConvert.DeserializeObject<UploadResultClass>(uploadResponse);
                Log.Information($"UploadResponse: {uploadResponse}");
                Console.WriteLine($"Upload Request for {startTime} sent.");

                if (uploadReponseclass.IsSuccess)
                {
                    var downloadResultClass = new DownloadResult();
                    string downloadresponse;
                    int maxCount = 0;
                    var watch = Stopwatch.StartNew();
                    do
                    {
                        Thread.Sleep(new TimeSpan(0, 1, 0));
                        downloadresponse = utility.SendHttpReq(configuration.GetSection("DownloadUrl").Value, "", apiKey, privateKey);
                        Console.WriteLine($"Download Request for {startTime} sent. Counter: {maxCount}");
                        downloadResultClass = JsonConvert.DeserializeObject<DownloadResult>(downloadresponse);
                        maxCount++;
                    } while (downloadResultClass.Issucces != true || downloadResultClass.ResultData.Filename != startTime || maxCount == 20);

                    if (downloadResultClass.Issucces && maxCount <= 20)
                    {
                        watch.Stop();
                        Log.Information($"Downlaod Success Response in {maxCount} Time and after: {watch.Elapsed.ToString()}");
                        var data = Convert.FromBase64String(downloadResultClass.ResultData.Data);
                        using (StreamWriter sw = new StreamWriter(Path.Combine(configuration.GetSection("FilePath").Value,
                                    configuration.GetSection("FileName").Value), true, Encoding.UTF8, 64))
                        {
                            var str = Encoding.UTF8.GetString(data);
                            sw.Write(str);
                        }
                        Console.WriteLine($"Inqiry for {startTime} saved to file ");
                        return true;
                    }
                    else
                    {
                        Console.WriteLine("Error in download response");
                        Log.Information($"Error in download response- startTime {startTime}");
                        Log.Information($"DownloadResponse: {downloadresponse}");
                        return false;
                    }
                }
                else
                {
                    Console.WriteLine("Error in upload response");
                    Log.Information($"Error in upload response - startTime {startTime}");
                    Log.Information($"UploadResponse: {uploadResponse}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Fatal(startTime);
                Log.Fatal(ex, "catch exception");
                //throw new InvalidOperationException();
                return true;
            }

        }

        public string SignRequest(string requestBody, string xmlKey)
        {
            string base64String;

            var dataToSign = Encoding.UTF8.GetBytes(requestBody.Trim()).ToArray();
            // var cs = new CspParameters { KeyContainerName = apiKey };

            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(xmlKey);

                var rsaParams = rsa.ExportParameters(true);

                var signedData = rsa.SignData(dataToSign, HashAlgorithmName.SHA1);
                base64String = Convert.ToBase64String(signedData);
            }
            // var sign = base64String;

            using var rsa2 = new RSACryptoServiceProvider();
            //var publickey = "<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>";
            rsa2.FromXmlString(xmlKey);
            var param2 = rsa2.ExportParameters(false);


            var rsa3 = new RSACryptoServiceProvider();

            rsa3.ImportParameters(param2);
            var verifyResult = rsa3.VerifyData(dataToSign, HashAlgorithmName.SHA1, Convert.FromBase64String(base64String));

            return base64String;
        }

        public byte[] NewSignReq(string request, string privatekey)
        {
            try
            {
                var req = Encoding.UTF8.GetBytes(request); 
                RSAParameters param;
                
                using var rsa = new RSACryptoServiceProvider();
                {
                    rsa.FromXmlString(privatekey);
                    param = rsa.ExportParameters(true);
                }

                using var rsa2 = new RSACryptoServiceProvider();
                rsa2.ImportParameters(param);
                var signedData = rsa2.SignData(req,new SHA1CryptoServiceProvider());
                //var v = rsa2.VerifyData(req, HashAlgorithmName.SHA1, signedData); 
                var v = rsa2.VerifyData(req, new SHA1CryptoServiceProvider(), signedData); 
                return signedData;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public bool NewVerifySign(byte[] signedData,string cipherRequest, string privateKey)
        {
            try
            {
                RSAParameters param;
                using var rsa = new RSACryptoServiceProvider();
                {
                    rsa.FromXmlString(privateKey);
                    param = rsa.ExportParameters(true);
                }

                using var rsa2 = new RSACryptoServiceProvider();
                rsa2.ImportParameters(param);
                return rsa2.VerifyData(Encoding.UTF8.GetBytes(cipherRequest), HashAlgorithmName.SHA1, signedData); 
            }
            catch (Exception ex)
            {

                throw;
            }
        }



    }
}
