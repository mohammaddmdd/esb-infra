using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using IHttpClientFactory = ServiceBus.ApiGateway.Core.Business.IHttpClientFactory;

namespace ServiceBus.ApiGateway.Infra.Cryptography
{
    public class HarimCryptographyService : IHarimCryptographyService
    {
        private readonly IHarimAesCryptography aesCryptography;
        private readonly IHarimRsaCryptography rsaCryptography;
        private readonly ILogger _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public HarimCryptographyService(IHarimAesCryptography aesCryptography, IHarimRsaCryptography rsaCryptography, ILogger<HarimCryptographyService> logger, IHttpClientFactory httpClientFactory)
        {
            this.aesCryptography = aesCryptography;
            this.rsaCryptography = rsaCryptography;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<byte[]> DecryptData(EncryptedMessage message, string rsaPrivateKey)
        {
            byte[] res = null;
            try
            {
                var request = new
                {
                    privateKey = rsaPrivateKey,
                    rawData = ByteArrayToHexString(message.EncryptedAesKey)
                }.ToJson();

                var encryptedKey = await MakeDirectServiceCall(request, SystemSettings.RequestManagerOptions.EsbSecurityServiceAddress.Trim('/') + "/decryptByXml");

                if (!string.IsNullOrEmpty(encryptedKey))
                {
                    var aesKey = FromHex(encryptedKey);
                    res = aesCryptography.Decrypt(message.EncryptedData, aesKey, message.AesIv);
                    _logger.AesKeyEncryption(encryptedKey);
                }
                else
                {
                    _logger.LogInformation("encryptedKey is null");
                    throw new Exception("encryptedKey is null");
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, $"In Exception Security Decrypt:" + exception.Message);
                throw CryptogaphyServerException.DecryptionError(exception.Message);
            }
            return res;
        }

        public async Task<EncryptedMessage> EncryptData(byte[] original, string rsaPublicKey)
        {
            var aesKey = GenerateRandomNumber(16);
            var encryptedMessage = new EncryptedMessage
            {
                AesIv = GenerateRandomNumber(16)
            };

            // Encrypt data with AES and AES Key with RSA
            encryptedMessage.EncryptedData = aesCryptography.Encrypt(original, aesKey, encryptedMessage.AesIv);

            var request = new
            {
                publicKey = rsaPublicKey,
                rawData = ByteArrayToHexString(aesKey)
            }.ToJson();

            var encryptedKey = await MakeDirectServiceCall(request, SystemSettings.RequestManagerOptions.EsbSecurityServiceAddress.Trim('/') + "/encryptByXML");
            encryptedMessage.EncryptedAesKey = FromHex(encryptedKey);
            return encryptedMessage;
        }

        public async Task<string> MakeDirectServiceCall(string endPointRequestBody, string requestUrl)
        {
            var result = "";
            var watcher = new Stopwatch();
            using (var cts = new CancellationTokenSource())
            {
                using (var httpRequest = new HttpRequestMessage
                {
                    Method = new HttpMethod("POST"),
                    RequestUri = new Uri(requestUrl),
                    Content = new StringContent(endPointRequestBody, Encoding.UTF8, "application/json")
                })
                {
                    try
                    {
                        _logger.LogInformation($@"HarimCryptographyService start call Security Service cancel after:{SystemSettings.RequestManagerOptions.EsbSecurityServiceTimeOut}ms");
                        watcher.Start();
                        cts.CancelAfter(TimeSpan.FromMilliseconds(SystemSettings.RequestManagerOptions.EsbSecurityServiceTimeOut));
                        using (var httpResponse = await _httpClientFactory.GetOrCreate(httpRequest.RequestUri).SendAsync(httpRequest, cts.Token))
                        {
                            watcher.Stop();
                            cts.Cancel();
                            _logger.LogInformation($@"Security app ResponseTime:{watcher.ElapsedMilliseconds}ms");
                            if (httpResponse != null)
                            {
                                result = await httpResponse?.Content.ReadAsStringAsync() ?? "";
                                _logger.LogInformation($@"httpResponse.StatusCode: {(int)httpResponse.StatusCode} => {httpResponse.StatusCode.ToString()} -- httpResponse.IsSuccessStatusCode:{ httpResponse.IsSuccessStatusCode} -- Response is {result} .");
                            }
                            else
                                _logger.LogInformation("HarimCryptographyService httpResponse is null");

                        }
                        _logger.LogInformation("HarimCryptographyService End call Security Service");
                    }
                    catch (HttpRequestException hre)
                    {
                        watcher.Stop();
                        _logger.LogError(hre, $@"HarimCryptographyService HttpRequestException ResponseTime:{watcher.ElapsedMilliseconds}ms ** {hre.Message}");
                    }
                    catch (TaskCanceledException tce)
                    {
                        watcher.Stop();
                        _logger.LogError(tce, $@"HarimCryptographyService TaskCanceledException ResponseTime:{watcher.ElapsedMilliseconds}ms ** {tce.Message}");
                    }
                    catch (Exception ex)
                    {
                        watcher.Stop();
                        _logger.LogError(ex, $@"HarimCryptographyService Exception Message ResponseTime:{ watcher.ElapsedMilliseconds}ms ** {ex.Message}");
                    }
                }
            }
            //httpResponse?.Dispose();
            // httpClient?.Dispose();
            // content?.Dispose();            
            return result;
        }

        public static byte[] FromHex(string hex)
        {
            hex = hex.Replace("-", "");
            var raw = new byte[hex.Length / 2];
            for (var i = 0; i < raw.Length; i++)
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return raw;
        }

        public static string ByteArrayToHexString(byte[] bytes)
        {
            var hexString = new StringBuilder(bytes.Length * 2);
            foreach (var item in bytes)
                hexString.Append(item.ToString("X2"));

            return hexString.ToString().ToUpper();
        }

        private static byte[] GenerateRandomNumber(int length)
        {
            using (var randomNumberGenerator = new RNGCryptoServiceProvider())
            {
                var randomNumber = new byte[length];
                randomNumberGenerator.GetBytes(randomNumber);

                return randomNumber;
            }
        }

        public byte[] EncodeMessage(string content, CryptographyAlgorithmType? algorithm, Dictionary<string, object> encParams = null)
        {
            throw new NotImplementedException();
        }

        public string DecodeMessage(byte[] message, CryptographyAlgorithmType? algorithm, Dictionary<string, object> encParams = null)
        {
            throw new NotImplementedException();
        }
    }
}
