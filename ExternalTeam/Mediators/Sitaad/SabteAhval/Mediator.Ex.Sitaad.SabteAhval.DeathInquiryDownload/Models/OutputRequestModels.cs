
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.DeathInquiryDownload.Models
{
    public class OutputRequest
    {
        [JsonProperty("string")]
        public string Username { get; set; }

        [JsonProperty("string0")]
        public string Password { get; set; }

        public static OutputRequest Create(string username, string password)
        {
            return new OutputRequest 
            { 
                Username = username, 
                Password = password
            };
        }
    }
}
