using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.PodIpg.AccessTokenByCode.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Set(InputRequest inputRequest, string productId, string grantType, string clientId, string clientSecret, string scApiKey)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>();
            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("scProductId", productId),
                                        new KeyValuePair<string, string>("grant_type", grantType),
                                        new KeyValuePair<string, string>("code", inputRequest.Code),
                                        new KeyValuePair<string, string>("client_id", clientId),
                                        new KeyValuePair<string, string>("client_secret", clientSecret),
                                        new KeyValuePair<string, string>("scApiKey", scApiKey)
                                    }
                                 );

            if (!string.IsNullOrWhiteSpace(inputRequest.RedirectUri))
                outputParams.Add(new KeyValuePair<string, string>("redirect_uri", inputRequest.RedirectUri));

            return outputParams;
        }
    }
}
