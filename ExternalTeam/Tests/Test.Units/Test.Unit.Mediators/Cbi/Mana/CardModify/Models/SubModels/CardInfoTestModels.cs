using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify.Models.SubModels
{
    public class CardInfoTest
    {
        [JsonProperty("pan")]
        public string Pan { get; set; }
        internal static CardInfoTest Create(string pan)
        {
            return !string.IsNullOrWhiteSpace(pan) ? new CardInfoTest { Pan = pan } : null;
        }
    }
}
