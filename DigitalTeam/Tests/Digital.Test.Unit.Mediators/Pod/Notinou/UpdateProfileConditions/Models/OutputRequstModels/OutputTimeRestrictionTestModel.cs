using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileConditions.Models.OutputRequstModels
{
    public class OutputTimeRestrictionTest
    {
        [JsonProperty("from", NullValueHandling = NullValueHandling.Ignore)]
        public string From { get; set; }

        [JsonProperty("to", NullValueHandling = NullValueHandling.Ignore)]
        public string To { get; set; }

        [JsonProperty("sendTime", NullValueHandling = NullValueHandling.Ignore)]
        public string SendTime { get; set; }

        public static OutputTimeRestrictionTest Create(InputTimeRestrictionTest data)
        {
            if (data == null)
                return null;

            return new OutputTimeRestrictionTest
            {
                From = data.From,
                To = data.To,
                SendTime = data.SendTime
            };
        }
    }
}