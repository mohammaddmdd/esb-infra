using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Pol.PolSyntaxError
{
    public class RequestModel
    {
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        //public string MsgSts { get; set; }

        //public string ErrorMsg { get; set; }

        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        //public string OrgnlMsg { get; set; }

        [JsonProperty("messageStatus", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string MessageStatus { get; set; }

        [JsonProperty("rejectCode")]
        public string RejectCode { get; set; }

        [JsonProperty("originalMessage")]
        public string OriginalMessage { get; set; }

        [JsonProperty("rejectDescription")]
        public string RejectDescription { get; set; }

        [JsonProperty("originalMessageType")]
        public string OriginalMessageType { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("traceId")]
        public string TraceId { get; set; }
    }
}
