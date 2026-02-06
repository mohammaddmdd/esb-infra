using Newtonsoft.Json;
using System;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models
{
    public class ResponseTest
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("registrationDate")]
        public long? RegistrationDate { get; set; }

        [JsonProperty("deliveryChannels")]
        public DeliveryChannelTestResponse[] DeliveryChannels { get; set; }

        [JsonProperty("errors")]
        public ErrorTestResponse[] Errors { get; set; }
    }

}
