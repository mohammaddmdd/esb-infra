using System.Collections.Generic;
using Mediator.Ex.SaftehV3Hovita.Token.Shared;

namespace Mediator.Ex.SaftehV3Hovita.Token.Models
{
    public class OutputRequest
    {        
        public static List<KeyValuePair<string, string>> Set(string grantType, string clientId, string clientSecret)
        {
            if (string.IsNullOrWhiteSpace(grantType) || string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
                return null;

            var urlEncodeParams = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>(MediatorConst.GrantTypeKey, grantType),
                new KeyValuePair<string, string>(MediatorConst.ClientIdKey, clientId),
                new KeyValuePair<string, string>(MediatorConst.ClientSecretKey, clientSecret)
            };
            
            return urlEncodeParams;
        }
    }
}
