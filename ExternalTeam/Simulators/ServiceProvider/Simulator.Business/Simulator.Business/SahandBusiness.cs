
using System;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using System.Globalization;
using System.Threading.Tasks;
using Simulator.Shared.Models;
using Simulator.Shared.Helpers;
using System.Collections.Generic;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Models.Options;
using Simulator.Shared.Models.EncryptionModels;

namespace Simulator.Business
{
    public class SahandBusiness : ISahandBusiness
    {

        public async Task<ApiResult<SahandSignEncResult>> GenerateIssuerData(SahandRequest request, SahandToolOptions toolOptions, ILogger logger)
        {
            try
            {
                var data = JsonConvert.DeserializeObject<SahandObject>(request.InputData);
                request.HostName = !string.IsNullOrWhiteSpace( request.HostName) ? request.HostName : toolOptions.HostName;
                request.SahandUrl = !string.IsNullOrWhiteSpace(request.SahandUrl) ? request.SahandUrl : toolOptions.Url;
                request.SahandUserName = !string.IsNullOrWhiteSpace(request.SahandUserName) ? request.SahandUserName : toolOptions.Username;
                request.PrivateKeyXml = !string.IsNullOrWhiteSpace(request.PrivateKeyXml) ? request.PrivateKeyXml : toolOptions.SahandExternalTestPrivateKey;
                request.SahandPublicPem = !string.IsNullOrWhiteSpace(request.SahandPublicPem) ? request.SahandPublicPem : toolOptions.PublicPem;
                request.SharedSecret = !string.IsNullOrWhiteSpace(request.SharedSecret) ? request.SharedSecret : toolOptions.SharedSecret;

                var cardInfo = new
                {
                    cardInfo = new
                    {
                        pan = data.Pan,
                        expireDate = data.ExpireDate,
                        cvv2 = data.Cvv2,
                    }
                }.ToSafeJson().ConvertToBytes();

                var encryptedCardInfo = EncryptionHelper.EncryptAes(cardInfo, request.SahandPublicPem, logger);

                var sendingBody = new
                {
                    trace = data.Trace,
                    encCardInfo = encryptedCardInfo.ToSafeJson(),
                    tokenRequestorId = data.TokenRequestorId,
                    tokenUniqueReference = data.TokenUniqueReference,
                    correlationId = data.CorrelationId,
                    personInfo = new
                    {
                        nationalCode = data.NationalCode,
                        mobile = data.Mobile,
                        fristName = data.FristName,
                        lastName = data.LastName
                    },
                    iranianPaymentAccountReference = data.IranianPar
                }.ToJson().RemoveExtraCharacter();

                var authorizationHeader = GenerateBasicAuth(request.SharedSecret, request.SahandUserName);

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

                var filteredHeaders = new List<KeyValuePair<string, string[]>> { new KeyValuePair<string, string[]>("host", new[] { request.HostName }) };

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
                var canonicalRp = new List<string> { "POST", request.SahandUrl, requestParameters, canonicalHeaders, signedHeaders, sendingBody.ToSha256() };
                var canonicalRs = GetCanonicalString(canonicalRp);
                logger.LogInformation($"canonicalRequestString: {canonicalRs}");
                var canonicalRHash = canonicalRs.ToSha256();
                logger.LogInformation($"canonicalRequestHash: {canonicalRHash}");
                var signedCReq = SignData(canonicalRHash, request.PrivateKeyXml);
                logger.LogInformation($"signedCanonicalReq: {signedCReq}");

                return await ApiResultSuccess<SahandSignEncResult>.Create(new SahandSignEncResult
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
                logger.LogError("ErroInSahandSign", ex.Message);
                return await ApiResultFailed<SahandSignEncResult>.Create(ex.Message);
            }
        }

        private static string SignData(string text, string key)
        {
            var provider = new RSACryptoServiceProvider();
            provider.FromXmlString(key);
            var signature = provider.SignHash(text.ToHashText(), CryptoConfig.MapNameToOID("SHA1"));
            return signature.Aggregate("", (s, e) => s + $"{e:x2}", s => s.ToUpper());
        }

        private static string GenerateBasicAuth(string sharedSecret, string SahandUserName)
        {
            var unixTimestamp = ((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString(CultureInfo.InvariantCulture);

            var password = "v1," + unixTimestamp + "," + unixTimestamp.ToHMAC_SHA256(sharedSecret);
            var authorization = $"Basic {Convert.ToBase64String((SahandUserName + ":" + password).ConvertToBytes())}";
            return authorization;
        }
        private static string GetCanonicalString(List<string> input)
        {
            return input.Aggregate((a, b) => a + "\n" + b);
        }

    }
}
