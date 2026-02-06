using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels
{
    public class ResponseLegalInfo
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("dateEstablishing")]
        public long? DateEstablishing { get; set; }

    }
}
