using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.ConvertNameToEnglish.Models
{
    internal class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string scProductId, string scApiKey)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("scProductId", scProductId),
                new KeyValuePair<string, string>("scApiKey", scApiKey),
                new KeyValuePair<string, string>("FirstName", inputRequest.FirstName),
                new KeyValuePair<string, string>("LastName", inputRequest.LastName),
                new KeyValuePair<string, string>("Pishvand", inputRequest.Prefix),
                new KeyValuePair<string, string>("Pasvand", inputRequest.Postfix),
            });

            return urlEncodedParams;
        }
    }
}
