using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.InputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.OutputRequstModels
{
    public class OutputRequest
    {
        [JsonProperty("conditions", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputRequestCondition> Conditions { get; set; }

        [JsonProperty("eventId", NullValueHandling = NullValueHandling.Ignore)]
        public long? EventId { get; set; }

        [JsonProperty("owner", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Owner { get; set; }

        [JsonProperty("primaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryIdType { get; set; }

        [JsonProperty("secondaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryIdType { get; set; }

        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }

        [JsonProperty("mobile", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Mobile { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Conditions = OutputRequestCondition.Set(inputRequest.Conditions,logger),  
                EventId = inputRequest.EventId,
                Owner = inputRequest.Owner,
                PrimaryId = inputRequest.PrimaryId,
                PrimaryIdType = inputRequest.PrimaryIdType,
                SecondaryId = inputRequest.SecondaryId,
                SecondaryIdType = inputRequest.SecondaryIdType,
                Email = inputRequest.Email,
                Mobile = inputRequest.Mobile
            };
        }
    }
}
