using Newtonsoft.Json;

namespace Mediator.Ex.Mana.CardModify.Models.SubModels
{
    public class CardInfoOutputRequest
    {
        [JsonProperty("pan")]
        public string Pan { get; set; }

        internal static CardInfoOutputRequest Create(string pan)
        {
            return !string.IsNullOrWhiteSpace(pan) ? new CardInfoOutputRequest { Pan = pan } : null;
        }
    }
}
