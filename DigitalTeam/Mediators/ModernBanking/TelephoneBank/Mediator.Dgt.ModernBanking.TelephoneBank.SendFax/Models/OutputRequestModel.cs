using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.SendFax.Models
{
    internal class OutputRequest
    {
        [JsonProperty("destPhoneNumber")]
        public string DestinationPhoneNumber { get; set; }

        [JsonProperty("faxContent")]
        public string FaxContent { get; set; }

        public static OutputRequest Create(InputRequest data)
        {
            if (data == null)
                return null;

            return new OutputRequest
            {
                DestinationPhoneNumber = data.DestinationPhoneNumber,
                FaxContent = data.FaxContent
            };
        }
    }
}