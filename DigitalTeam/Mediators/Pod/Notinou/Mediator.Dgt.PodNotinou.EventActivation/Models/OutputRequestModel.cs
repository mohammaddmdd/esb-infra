using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.EventActivation.Models
{
    public class OutputRequest
    {
        [JsonProperty("active", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Active { get; set; }

        [JsonProperty("eventId", NullValueHandling = NullValueHandling.Ignore)]
        public long? EventId { get; set; }

        [JsonProperty("primaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryIdType { get; set; }

        [JsonProperty("secondaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryIdType { get; set; }

        [JsonProperty("owner", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Owner { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Active = inputRequest.Active,
                EventId = inputRequest.EventId,
                PrimaryId = inputRequest.PrimaryId,
                PrimaryIdType = inputRequest.PrimaryIdType,
                SecondaryId = inputRequest.SecondaryId,
                SecondaryIdType = inputRequest.SecondaryIdType,
                Owner = inputRequest.Owner
            };
        }
    }
}
