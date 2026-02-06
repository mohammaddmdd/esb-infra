using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models.OutputRequestModel
{
    public class OutputTimeRestriction
    {
        [JsonProperty("from", NullValueHandling = NullValueHandling.Ignore)]
        public string From { get; set; }

        [JsonProperty("sendTime", NullValueHandling = NullValueHandling.Ignore)]
        public string SendTime { get; set; }

        [JsonProperty("to", NullValueHandling = NullValueHandling.Ignore)]        
        public string To { get; set; }

        internal static OutputTimeRestriction Create(TimeRestriction data)
        {
            if (data == null)
                return null;
            return new OutputTimeRestriction()
            {
                From = data.From.ToSafeString(),
                SendTime = data.SendTime.ToSafeString(),
                To = data.To.ToSafeString(),
            };
        }
    }
}
