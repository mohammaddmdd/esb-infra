using Newtonsoft.Json;

namespace Mediator.Shaparak.CardHolderInquirySyncAcquirer.Models.SubModels
{
    public class ShaparakError
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [JsonProperty("referenceName")]
        public string ReferenceName { get; set; }

        [JsonProperty("originalValue")]
        public string OriginalValue { get; set; }

        [JsonProperty("extraData")]
        public string ExtraData { get; set; }
    }
}
