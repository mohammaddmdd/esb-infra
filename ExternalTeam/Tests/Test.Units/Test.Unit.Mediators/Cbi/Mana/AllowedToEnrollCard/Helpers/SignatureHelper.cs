using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Helpers
{
    public class SignatureHelper
    {
        public static Dictionary<string, string[]> SetHarimSignature(DispatcherMessage dispatcherMessage, byte[] secondaryBodyBytes, string privateKeyXml, ILogger logger, string queryString = null, string[] exceptionHeaders = null)
        {
            var expectedHeaders = new Dictionary<string, string[]>();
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

            IEnumerable<KeyValuePair<string, string[]>> filteredHeaders = dispatcherMessage.RequestHeaders;
            if (exceptionHeaders != null && exceptionHeaders.Any())
                filteredHeaders = dispatcherMessage.RequestHeaders
                    .Where(a => !exceptionHeaders.Contains(a.Key));

            if (filteredHeaders.Any())
                canonicalHeaders = filteredHeaders
                                        .Select(a => new { Key = a.Key.ToLower(), Value = a.Value.First().ToString().Trim().Replace(" ", "").Replace("  ", "").Replace("\t", "") })
                                        .OrderBy(a => a.Key)
                                        .Select(a => a.Key + ":" + a.Value)
                                        .Aggregate((a, b) => a + "\n" + b) + "\n";

            var signedHeaders = filteredHeaders.Select(a => a.Key.ToLower())
                .OrderBy(a => a)
                .Aggregate((a, b) => a + ";" + b);

            var canonicalRequestParams = new[] {
                dispatcherMessage.HttpMethod.ToString().ToUpper(),
                dispatcherMessage.EndPointModel.MethodName,
                requestParameters,
                canonicalHeaders,
                signedHeaders,
                secondaryBodyBytes.ConvertToString().ToSha256()
            };

            var canonicalRequestString = canonicalRequestParams.Aggregate((a, b) => a + "\n" + b);
            logger.LogInformation($"canonicalRequestString: {canonicalRequestString}");

            var canonicalRequestHash = canonicalRequestString.ToSha256();

            logger.LogInformation($"canonicalRequestHash: {canonicalRequestHash}");
            var signedCanonicalReq = canonicalRequestHash.SignWithRsa(privateKeyXml);
            //var signedCanonicalReq2 = canonicalRequestHash.Verify(signedCanonicalReq, _options.MediatorOptions.First(a => a.Key == "HarimPublicKey").Value);
            logger.LogInformation($"signedCanonicalReq: {signedCanonicalReq}");

            expectedHeaders.Add("Signature", new[] { signedCanonicalReq });
            expectedHeaders.Add("SignedHeaders", new[] { signedHeaders });

            return expectedHeaders;
        }
    }
}
