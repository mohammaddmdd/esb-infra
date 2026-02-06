using Mediator.Shaparak.Hub.RequestOtp.Models.SubModels;
using Newtonsoft.Json;
using System;

namespace Mediator.Shaparak.Hub.RequestOtp.Models
{
    public class Response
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
        public DeliveryChannelResponse[] DeliveryChannels { get; set; }

        [JsonProperty("errors")]
        public Error[] Errors { get; set; }
    }
}
