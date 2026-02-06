using Mediator.Dgt.Pod.SSO.SignNamadByUserId.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.SignNamadByUserId.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("payload", inputRequest.Payload)
            });

            CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "algorithm", inputRequest.Algorithm);

            return urlEncodedParams;
        }
    }
}