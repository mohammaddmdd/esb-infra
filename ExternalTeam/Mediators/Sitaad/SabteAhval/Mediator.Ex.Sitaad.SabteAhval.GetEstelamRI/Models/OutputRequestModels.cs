using Mediator.Ex.Sitaad.GetEstelamRI.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI.Models
{
    public class OutputRequest
    {
        [JsonProperty("arg0")]
        public string Arg0 { get; set; }

        [JsonProperty("arg1")]
        public string Arg1 { get; set; }

        [JsonProperty("arg2")]
        public string Arg2 { get; set; }

        [JsonProperty("arg3")]
        public string Arg3 { get; set; }

        [JsonProperty("arg4")]
        public string Arg4 { get; set; }

        public static OutputRequest Create(string apiUsername, string apiPassword, string keyhanUserName, string keyhanSerial, InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {
                Arg0 = apiUsername,
                Arg1 = apiPassword,
                Arg2 = keyhanUserName,
                Arg3 = keyhanSerial,
                Arg4 = inputRequest.ConversationId
            };
        }
    }
}
