using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.RequestModels
{
    public static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string scProductId, string scApiKey)
        {
            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("scProductId", scProductId),
                new KeyValuePair<string, string>("scApiKey", scApiKey),
                new KeyValuePair<string, string>("country", inputRequest.Country),
                new KeyValuePair<string, string>("state", inputRequest.State)
            });

            return urlEncodedParams;
        }
    }
}
