using Newtonsoft.Json;

namespace Mediator.Harim.General.v2.Models.SubModels
{
    public class CardData
    {
        [JsonProperty("cardInfo")]
        public CardInfo CardInfo { get; set; }

        [JsonProperty("payeeCard")]
        public string PayeeCard { get; set; }

        public static CardData Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;
            return new CardData
            {
                CardInfo = CardInfo.Create(inputRequest),
                PayeeCard = !string.IsNullOrWhiteSpace(inputRequest.PayeeCard) ? inputRequest.PayeeCard : null
            };
        }
    }


    public class TaavonTosanCard
    {
        [JsonProperty("cardInfo")]
        public CardInfo CardInfo { get; set; }

        [JsonProperty("activationCode")]
        public string ActivationCode { get; set; }

        [JsonProperty("payeeCard")]
        public string PayeeCard { get; set; }

        public static TaavonTosanCard Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;
            return new TaavonTosanCard
            {
                ActivationCode = string.Empty,
                PayeeCard = string.IsNullOrWhiteSpace(inputRequest.PayeeCard) ? null : inputRequest.PayeeCard,
                CardInfo = CardInfo.Create(inputRequest)
            };
        }

    }
}
