using System.Collections.Generic;
using Mediator.Ex.Hovita.Barat.GetToken.Shared;

namespace Mediator.Ex.Hovita.Barat.GetToken.Models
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
