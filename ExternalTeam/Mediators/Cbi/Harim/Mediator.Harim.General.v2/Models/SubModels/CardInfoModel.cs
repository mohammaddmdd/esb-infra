using Newtonsoft.Json;

namespace Mediator.Harim.General.v2.Models.SubModels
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
            if (inputRequest == null) return null;
            return new CardInfo
            {
                Pan = inputRequest.CardNumber,
                Cvv2 = string.Empty,
                ExpireDate = string.Empty,
                SecondPin = string.Empty
            };
        }
    }
}
