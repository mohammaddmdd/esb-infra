using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Switch.PaymentReport
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;Length(16:16)=>1114")]
        public string CardNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string Type { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;PDateTime(yyyyMMdd)=>1194")]
        public string DateFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyyMMdd)=>1194")]
        public string DateTo { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HHmmss)=>1194")]
        public string TimeFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HHmmss)=>1194")]
        public string TimeTo { get; set; }
        private string SetSwitchType()
        {
            switch (Type)
            {
                case "1002":
                    return "19";
                case "1011":
                    return "32";
                case "1001":
                    return "11";
                default:
                    return Type;
            }
        }

        internal string SetSwitchRequest()
        {
            return new
            {
                cardNO = CardNumber,
                type = SetSwitchType(),
                dateFrom = DateFrom,
                dateTo = DateTo,
                timeFrom = TimeFrom,
                timeTo = TimeTo
            }.ToJson();
        }
    }
}
