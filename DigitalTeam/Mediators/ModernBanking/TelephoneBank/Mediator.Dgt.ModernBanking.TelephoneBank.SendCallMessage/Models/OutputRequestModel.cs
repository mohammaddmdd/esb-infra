using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.SendCallMessage.Models
{
    internal class OutputRequest
    {
        [JsonProperty("destPhoneNumber")]

        public string DestinationPhoneNumber { get; set; }

        [JsonProperty("streamType")]
        public int StreamType { get; set; }

        public static OutputRequest Create(InputRequest data)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                DestinationPhoneNumber = data.DestinationPhoneNumber,
                StreamType = data.StreamType
            };
        }
    }
}
