using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.AcceptOtp.Models.ResponseModels
{
    public class CodeResponse
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("device_uid")]
        public string DeviceUid { get; set; }
    }
}
