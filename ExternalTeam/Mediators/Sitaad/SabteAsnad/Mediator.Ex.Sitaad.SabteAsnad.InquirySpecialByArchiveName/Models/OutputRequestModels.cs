using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquirySpecialByArchiveName.Models
{
    public class OutputRequest
    {
        [JsonProperty("UserName")]
        public string Username { get; set; }

        [JsonProperty("PassWord")]
        public string Password { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest, string userName, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password)) 
                return null;

            return new OutputRequest()
            {
                Username = userName,
                Password = password,
                Name = inputRequest.Name
            };
        }
    }
}
