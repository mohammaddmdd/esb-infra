using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.OutputRequstModels
{
    public class OutputRequestTimeRestriction
    {
        [JsonProperty("from", NullValueHandling = NullValueHandling.Ignore)]
        public string From { get; set; }

        [JsonProperty("sendTime", NullValueHandling = NullValueHandling.Ignore)]
        public string SendTime { get; set; }

        [JsonProperty("to", NullValueHandling = NullValueHandling.Ignore)]
        public string To { get; set; }

        internal static OutputRequestTimeRestriction Set(InputTimeRestriction data)
        {
            if (data == null)
                return null;

            return new OutputRequestTimeRestriction
            {
                From = data.From,
                SendTime = data.SendTime,
                To = data.To

            };
        }
    }
}
