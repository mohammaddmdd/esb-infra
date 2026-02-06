using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload.Models
{
    public class OutputRequest
    {
        [JsonProperty("username")]
        public string UserName { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public static OutputRequest Create(string userName, string password)
        {
            return new OutputRequest
            {
                UserName = userName,
                Password = password
            };
        }
    }
}
