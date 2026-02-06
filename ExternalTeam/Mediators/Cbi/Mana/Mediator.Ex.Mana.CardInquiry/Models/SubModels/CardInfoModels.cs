using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Mana.CardInquiry.Models.SubModels
{
    public class CardInfoOutputRequest
    {
        [JsonProperty("pan")]
        public string Pan { get; set; }

        public static CardInfoOutputRequest Set(string pan)
        {
            if (string.IsNullOrWhiteSpace(pan)) return null;

            return new CardInfoOutputRequest()
            {
                Pan = pan
            };
        }
    }
}
