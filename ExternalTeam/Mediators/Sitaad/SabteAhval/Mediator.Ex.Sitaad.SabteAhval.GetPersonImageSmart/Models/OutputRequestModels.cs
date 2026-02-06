using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models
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

        [JsonProperty("arg5")]
        public string Arg5 { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string userName, string password, string keyhanUserId, string keyhanSerialKey)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {
                Arg0 = userName,
                Arg1 = password,
                Arg2 = keyhanUserId,
                Arg3 = keyhanSerialKey,
                Arg4 = inputRequest.NationalId,
                Arg5 = $"{inputRequest.CardSerial}".ToUpper().Replace(" ", string.Empty)
            };
        }
    }
}
