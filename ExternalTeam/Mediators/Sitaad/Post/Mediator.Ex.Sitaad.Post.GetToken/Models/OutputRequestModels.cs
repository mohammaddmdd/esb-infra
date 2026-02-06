using Mediator.Ex.Sitaad.Post.GetToken.Shared;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Post.GetToken.Models
{
    public class OutputRequest
    {
        [JsonProperty(MediatorConst.Username)]
        public string UserName { get; set; }

        [JsonProperty(MediatorConst.Password)]
        public string Password { get; set; }

        [JsonProperty(MediatorConst.GrantType)]
        public string GrantType { get; set; }

        public static OutputRequest Create(string userName, string password, string grantType)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(grantType))
                return null;

            return new OutputRequest
            {
                UserName = userName,
                Password = password,
                GrantType = grantType
            };
        }
    }
}
