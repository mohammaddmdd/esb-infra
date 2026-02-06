using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Switch.PaymentReportWithCardAuth
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1675;Length(16:16)=>1675;")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1038;")]
        public string Pin2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1038;")]
        public string CVV2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1038;")]
        public string ClientIp { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1111;Length(2:2)=>1111;")]
        public string ExpireMonth { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1112;Length(2:2)=>1112;")]
        public string ExpireYear { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptynumericstring=>2114;WhiteList(1002,1011,1001,1005,1013)=>2114;")]
        public string Type { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptynumericstring=>1130;pdatetime(yyyyMMdd)=>1130;Range(09000101::16000102)=>1130;")]
        public string DateFrom { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyyMMdd)=>1131;Range(09000101::16000102)=>1131;")]
        public string DateTo { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HHmmss)=>1652;")]
        public string TimeFrom { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HHmmss)=>1652;")]
        public string TimeTo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1038;")]
        public string Terminal { get; set; }
    }
}
