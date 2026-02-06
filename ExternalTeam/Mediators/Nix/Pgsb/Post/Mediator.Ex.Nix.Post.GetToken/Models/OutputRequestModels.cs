using Mediator.Ex.Nix.Post.GetToken.Shared;

namespace Mediator.Ex.Nix.Post.GetToken.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(string userName, string password, string grantType)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(grantType))
                return null;

            var output = new List<KeyValuePair<string, string>>
                            {
                               new KeyValuePair<string, string>( MediatorConst.Username, userName ),
                               new KeyValuePair<string, string>( MediatorConst.Password, password ),
                               new KeyValuePair<string, string>( MediatorConst.GrantType, grantType ),
                            };
            return output;
        }
    }
}
