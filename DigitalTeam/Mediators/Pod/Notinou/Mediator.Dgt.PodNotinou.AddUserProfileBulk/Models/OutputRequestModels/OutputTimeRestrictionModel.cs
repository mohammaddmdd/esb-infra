using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputTimeRestriction
    {
        [JsonProperty("sendTime", NullValueHandling = NullValueHandling.Ignore)]
        public string SendTime { get; set; }

        [JsonProperty("from", NullValueHandling = NullValueHandling.Ignore)]
        public string From { get; set; }

        [JsonProperty("to", NullValueHandling = NullValueHandling.Ignore)]
        public string To { get; set; }

        public static OutputTimeRestriction Create(InputTimeRestriction data)
        {
            if (data == null)
                return null;

            return new OutputTimeRestriction
            {
                SendTime = data.SendTime,
                From = data.From,   
                To = data.To
            };
        }
    }
}
