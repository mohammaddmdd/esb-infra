using System.Collections.Generic;

namespace Mediator.Ex.Bpi.Insurance.Token.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(string grantType, string scope)
        {
            if (string.IsNullOrWhiteSpace(grantType) || string.IsNullOrWhiteSpace(scope))
                return null;

            var urlEncodeParams = new List<KeyValuePair<string, string>> {
                new KeyValuePair<string, string>("grant_type", grantType),
                new KeyValuePair<string, string>("scope", scope)                
            };

            return urlEncodeParams;
        }
    }
}
