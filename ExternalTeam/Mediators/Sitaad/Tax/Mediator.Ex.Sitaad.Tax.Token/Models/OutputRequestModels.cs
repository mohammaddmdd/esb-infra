
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.Tax.Token.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(string username, string password, string grantType)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(grantType))
                return null;

            var UrlEncodeParams = new List<KeyValuePair<string, string>> {
                new KeyValuePair<string, string>("username", username),
                new KeyValuePair<string, string>("password", password),
                new KeyValuePair<string, string>("grant_type", grantType)
            };

            return UrlEncodeParams; 
        }
    }
}
