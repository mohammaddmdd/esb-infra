using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models.SubModels
{
    public class ResponseErrorTest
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
