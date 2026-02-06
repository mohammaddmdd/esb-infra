using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.GenerateQRCode.Models
{
    internal static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string scProductId, string scApiKey, string jOutputJson)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("scProductId", scProductId),
                new KeyValuePair<string, string>("scApiKey", scApiKey),
                new KeyValuePair<string, string>("data", jOutputJson)
            });

            return urlEncodedParams;
        }
    }
}