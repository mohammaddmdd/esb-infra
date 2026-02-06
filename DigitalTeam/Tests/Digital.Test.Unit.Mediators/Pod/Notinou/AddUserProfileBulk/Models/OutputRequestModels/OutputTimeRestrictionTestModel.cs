using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputTimeRestrictionTest
    {
        [JsonProperty("sendTime", NullValueHandling = NullValueHandling.Ignore)]
        public string SendTime { get; set; }

        [JsonProperty("from", NullValueHandling = NullValueHandling.Ignore)]
        public string From { get; set; }

        [JsonProperty("to", NullValueHandling = NullValueHandling.Ignore)]
        public string To { get; set; }

        public static OutputTimeRestrictionTest Create(InputTimeRestrictionTest data)
        {
            if (data == null)
                return null;

            return new OutputTimeRestrictionTest
            {
                SendTime = data.SendTime,
                From = data.From,   
                To = data.To
            };
        }
    }
}
