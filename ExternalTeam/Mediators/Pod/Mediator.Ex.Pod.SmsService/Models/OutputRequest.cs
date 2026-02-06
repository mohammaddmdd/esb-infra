

using Mediator.Ex.Pod.SmsService.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Pod.SmsService.Models
{
    public class OutputRequest
    {
        [JsonProperty("content")]
        public ContentOutputRequest Content { get; set; }

        [JsonProperty("serviceName")]
        public string ServiceName { get; set; }

        [JsonProperty("smsTypeId")]
        public long? SmsTypeId { get; set; }

        [JsonProperty("generationTimestamp")]
        public long? GenerationTimestamp { get; set; }

        [JsonProperty("expirationTimestamp")]
        public long? ExpirationTimestamp { get; set; }

        [JsonProperty("trackerId")]
        public string TrackerId { get; set; }


        public static OutputRequest Create(InputRequest inputRequest, string trackerId, long smsTypeId)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Content = ContentOutputRequest.Create(inputRequest),
                TrackerId = trackerId,
                SmsTypeId = smsTypeId
            };
        }

    }


}

