using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.AccessTokenByRefreshToken.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Set(InputRequest inputRequest, string productId, string grantType, string clientId, string clientSecret)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>();

            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("scProductId", productId),
                                        new KeyValuePair<string, string>("grant_type", grantType),
                                        new KeyValuePair<string, string>("refresh_token", inputRequest.RefreshToken),
                                        new KeyValuePair<string, string>("client_id", clientId),
                                        new KeyValuePair<string, string>("client_secret", clientSecret)
                                    }
                                 );

            if (!string.IsNullOrWhiteSpace(inputRequest.RedirectUri))
                outputParams.Add(new KeyValuePair<string, string>("redirect_uri", inputRequest.RedirectUri));

            return outputParams;
        }
    }
}
