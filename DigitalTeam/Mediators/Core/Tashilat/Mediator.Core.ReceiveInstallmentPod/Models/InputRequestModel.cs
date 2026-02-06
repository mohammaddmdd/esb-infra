using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Core.ReceiveInstallmentPod.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string FileNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string GlEntity { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Type { get; set; } //DEPOSIT / ACCOUNT

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string EffectiveDate { get; set; }

        public List<string> AssuranceSerial { get; set; }

        public List<long> DeltaUsedCost { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionId { get; set; }

        public string Location { get; set; }

        public string InterestGlEntity { get; set; }
    }

}