using Mediator.Ex.Sitaad.Gomrok.Token.Shared;

namespace Mediator.Ex.Sitaad.Gomrok.Token.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Set(string grantType, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(grantType) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var urlEncodeParams = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>(MediatorConst.GrantTypeKey, grantType),
                new KeyValuePair<string, string>(MediatorConst.UsernameKey, username),               
                new KeyValuePair<string, string>(MediatorConst.PasswordKey, password),               
            };

            return urlEncodeParams;
        }
    }
}
