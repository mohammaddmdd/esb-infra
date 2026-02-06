using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using Simulator.Shared.Extensions;
using System.Security.Cryptography;
using System.IO;
using System.Globalization;
using Simulator.Shared.Models.EncryptionModels;
using Simulator.Shared.Models;
using System.Threading.Tasks;
using Simulator.Shared.Models.Options;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Helpers;

namespace Simulator.Business
{
    public class HarimBusiness : IHarimBusiness
    {
        public async Task<ApiResult<HarimSignEncResult>> GenerateHarimIssuerData(HarimRequest harimRequest, HarimPostmanOptions options, HarimToolOptions toolOptions, ILogger logger)
        {
            try
            {
                var data = JsonConvert.DeserializeObject<Rootobject>(harimRequest.InputData);

                harimRequest.HostName = !string.IsNullOrWhiteSpace(harimRequest.HostName) ? harimRequest.HostName : toolOptions.HostName;
                harimRequest.HarimUrl = !string.IsNullOrWhiteSpace(harimRequest.HarimUrl) ? harimRequest.HarimUrl : toolOptions.Url;
                harimRequest.HarimUserName = !string.IsNullOrWhiteSpace(harimRequest.HarimUserName) ? harimRequest.HarimUserName : toolOptions.Username;
                harimRequest.PrivateKeyXml = !string.IsNullOrWhiteSpace(harimRequest.PrivateKeyXml) ? harimRequest.PrivateKeyXml : toolOptions.HarimExternalTestPrivateKey;
                harimRequest.HarimPublicPem = !string.IsNullOrWhiteSpace(harimRequest.HarimPublicPem) ? harimRequest.HarimPublicPem : toolOptions.PublicPem;
                harimRequest.SharedSecret = !string.IsNullOrWhiteSpace(harimRequest.SharedSecret) ? harimRequest.SharedSecret : toolOptions.SharedSecret;

                var cardInfo = new
                {
                    cardInfo = new
                    {
                        pan = data.CardNumber,
                        expireDate = "",
                        cvv2 = "",
                        secondPin = ""
                    },
                    PayeeCard = string.IsNullOrWhiteSpace(data.PayeeCard) ? null : data.PayeeCard
                }.ToSafeJson().ConvertToBytes();
                //var cardInfo = new
                //{
                //    cardInfo = new
                //    {
                //        pan = data.CardNumber,
                //        expireDate = "140506",
                //        cvv2 = "588",
                //    }
                //}.ToSafeJson().ConvertToBytes();
                var encryptedCardInfo = EncryptionHelper.EncryptAes(cardInfo, harimRequest.HarimPublicPem, logger);

                var sendingBody = new
                {
                    trace = data.Trace,
                    encOtpRequestData = encryptedCardInfo,
                    amount = data.Amount,
                    acquire = data.Acquire,
                    terminalTypeCode = data.TerminalTypeCode,
                    //prCode = data.Action,
                    prCode = data.PrCode,
                    mcc = data.Mcc,
                    cardAcceptorId = data.CardAcceptorId,
                    cardAcceptorName = data.CardAcceptorName,
                    cardAcceptorUrl = data.CardAcceptorUrl,
                    cardAcceptorEmail = data.CardAcceptorEmail,
                    cardAcceptorTel = data.CardAcceptorTel,
                    acceptorTerminalId = data.AcceptorTerminalId,
                    otpRequesterId = data.OtpRequesterId
                }.ToJson().RemoveExtraCharacter();

                var authorizationHeader = GenerateBasicAuth(harimRequest.SharedSecret, harimRequest.HarimUserName);

                string queryString = null;
                var requestParameters = !string.IsNullOrWhiteSpace(queryString) ?
               queryString.Split('&')
                   .Select(a => new
                   {
                       Key = HttpUtility.UrlEncode(a.Split('=')[0]),
                       Value = HttpUtility.UrlEncode(a.Split('=').Length == 2 ? a.Split('=')[1] : "")
                   })
                   .OrderBy(a => a.Key)
                   .Select(a => a.Key + "=" + a.Value)
                   .Aggregate((a, b) => a + "&" + b) : "";

                var canonicalHeaders = "\n";

                var filteredHeaders = new List<KeyValuePair<string, string[]>> { new KeyValuePair<string, string[]>("host", new[] { harimRequest.HostName }) };

                if (filteredHeaders.Any())
                    canonicalHeaders = filteredHeaders
                                            .Select(a => new
                                            {
                                                Key = a.Key.ToLower(),
                                                Value = a.Value.First().ToString().Trim().Replace(" ", "")
                                                .Replace("  ", "").Replace("\t", "")
                                            })
                                            .OrderBy(a => a.Key)
                                            .Select(a => a.Key + ":" + a.Value)
                                            .Aggregate((a, b) => a + "\n" + b) + "\n";

                var signedHeaders = filteredHeaders.Select(a => a.Key.ToLower()).OrderBy(a => a).Aggregate((a, b) => a + ";" + b);
                var canonicalRp = new List<string> { "POST", harimRequest.HarimUrl, requestParameters, canonicalHeaders, signedHeaders, ToSha256(sendingBody) };
                var canonicalRs = GetCanonicalString(canonicalRp);
                logger.LogInformation($"canonicalRequestString: {canonicalRs}");
                var canonicalRHash = ToSha256(canonicalRs);
                logger.LogInformation($"canonicalRequestHash: {canonicalRHash}");
                var signedCReq = SignData(canonicalRHash, harimRequest.PrivateKeyXml);
                logger.LogInformation($"signedCanonicalReq: {signedCReq}");

                return await ApiResultSuccess<HarimSignEncResult>.Create(new HarimSignEncResult
                {
                    Signature = signedCReq,
                    SignedHeaders = signedHeaders,
                    IsSuccess = true,
                    Body = sendingBody,
                    AuthorizationHeader = authorizationHeader,
                    CanonicalRs = canonicalRs
                });
            }
            catch (Exception ex)
            {
                logger.LogError("ErroInHarimSign", ex.Message);
                return await ApiResultFailed<HarimSignEncResult>.Create(ex.Message);
            }
        }

        private static byte[] ToHashText(string text)
        {
            var sha1Hasher = new SHA1Managed();
            var encoding = new UTF8Encoding();
            var data = encoding.GetBytes(text);
            var hash = sha1Hasher.ComputeHash(data);
            return hash;
        }
        private static string SignData(string text, string key)
        {
            var provider = new RSACryptoServiceProvider();
            provider.FromXmlString(key);
            var signature = provider.SignHash(ToHashText(text), CryptoConfig.MapNameToOID("SHA1"));
            return signature.Aggregate("", (s, e) => s + $"{e:x2}", s => s.ToUpper());
        }
        private static string ToSha256(string rawData)
        {
            using (var sha256Hash = SHA256.Create())
            {
                var bytes = sha256Hash.ComputeHash(rawData.ConvertToBytes());
                return bytes.Aggregate("", (s, e) => s + $"{e:x2}", s => s.ToUpper());
            }
        }
        private static string ToHMAC_SHA256(string message, string secret)
        {
            var encoding = new UTF8Encoding();
            var key = encoding.GetBytes(secret);
            var myhmacsha256 = new HMACSHA256(key);
            var byteArray = encoding.GetBytes(message);
            var stream = new MemoryStream(byteArray);
            var result = myhmacsha256.ComputeHash(stream)
                .Aggregate("", (s, e) => s + $"{e:x2}", s => s.ToUpper());

            return result;
        }
        private static string GenerateBasicAuth(string sharedSecret, string harimUserName)
        {
            var unixTimestamp = ((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString(CultureInfo.InvariantCulture);

            var password = "v1," + unixTimestamp + "," + ToHMAC_SHA256(unixTimestamp, sharedSecret);
            var authorization = $"Basic {Convert.ToBase64String((harimUserName + ":" + password).ConvertToBytes())}";
            return authorization;
        }
        private static string GetCanonicalString(List<string> input)
        {
            return input.Aggregate((a, b) => a + "\n" + b);
        }
    }
}