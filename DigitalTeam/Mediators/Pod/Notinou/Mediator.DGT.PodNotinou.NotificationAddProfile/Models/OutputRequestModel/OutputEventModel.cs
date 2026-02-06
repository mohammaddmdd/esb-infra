using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models.OutputRequestModel
{
    public class OutputEvent
    {
        [JsonProperty("eventId", NullValueHandling = NullValueHandling.Ignore)]
        public long EventId { get; set; }

        [JsonProperty("businessActivation", NullValueHandling = NullValueHandling.Ignore)]
        public bool BusinessActivation { get; set; }

        [JsonProperty("conditions",  NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputCondition> Conditions { get; set; }

        internal static List<OutputEvent> Create(List<InputEvent> data,ILogger logger)
        {
            if (data == null)
                return null;

            if (!data.Any())
                return new List<OutputEvent>();

            return data.Select(e => new OutputEvent()
            {
                EventId = e.EventId,
                BusinessActivation = e.BusinessActivation,
                Conditions = OutputCondition.Create(e.Conditions, logger)
            }).ToList();
        }        
    }
}
