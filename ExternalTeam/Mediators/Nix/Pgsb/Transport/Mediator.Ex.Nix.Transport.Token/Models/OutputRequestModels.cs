using Mediator.Ex.Nix.Transport.Token.Shares;

namespace Mediator.Ex.Nix.Transport.Token.Models;

public class OutputRequest
{
    public static List<KeyValuePair<string, string>> Create(string username, string password, string grantType)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(grantType))
            return null;

        var UrlEncodeParams = new List<KeyValuePair<string, string>> {
            new(MediatorConst.UsernameKey, username),
            new(MediatorConst.PasswordKey, password),
            new(MediatorConst.GrantTypeKey, grantType)
        };

        return UrlEncodeParams; 
    }
}
