using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models.OutputRequestModel
{
    public class OutputExtraInfo
    {        
        [JsonProperty("events" ,NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEvent> Events { get; set; }

        [JsonProperty("secondaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryIdType { get; set; }

        [JsonProperty("mobile" ,NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Mobile { get; set; }

        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }

        internal static List<OutputExtraInfo> Create(List<InputExtraInfo> data, ILogger logger)
        {
            if (data == null)
                return null;

            if (!data.Any())
                return new List<OutputExtraInfo>();
            
            return data.Select(e => new OutputExtraInfo()
            {
                Email = e.Email,
                SecondaryIdType = e.SecondaryIdType,
                SecondaryId = e.SecondaryId,
                Mobile = (e.Mobile == null || e.Mobile.Count == 0) ? null : e.Mobile,
                Events = OutputEvent.Create(e.Events, logger),
            }).ToList();
        }
    }
}
