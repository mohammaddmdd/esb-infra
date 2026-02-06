using Newtonsoft.Json;

namespace Mediator.Harim.General.Models.SubModels
{
    public class CardInfo
    {
        [JsonProperty("pan")]
        public string Pan { get; set; }

        [JsonProperty("expireDate")]
        public string ExpireDate { get; set; }

        [JsonProperty("cvv2")]
        public string Cvv2 { get; set; }

        [JsonProperty("secondPin")]
        public string SecondPin { get; set; }

        public static CardInfo Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;
            return new CardInfo()
            {
                Cvv2 = string.Empty,
                ExpireDate = string.Empty,
                Pan = inputRequest.CardNumber,
                SecondPin = string.Empty
            };
        }


    }
}
