using Mediator.Dgt.PodNotinou.UpdateProfileConditions.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.UpdateProfileConditions.Models.OutputRequstModels
{
    internal class OutputTimeRestriction
    {
        [JsonProperty("from", NullValueHandling = NullValueHandling.Ignore)]
        public string From { get; set; }

        [JsonProperty("to", NullValueHandling = NullValueHandling.Ignore)]
        public string To { get; set; }

        [JsonProperty("sendTime", NullValueHandling = NullValueHandling.Ignore)]
        public string SendTime { get; set; }

        public static OutputTimeRestriction Create(InputTimeRestriction data)
        {
            if (data == null)
                return null;

            return new OutputTimeRestriction
            {
                From = data.From,
                To = data.To,
                SendTime = data.SendTime
            };
        }
    }
}