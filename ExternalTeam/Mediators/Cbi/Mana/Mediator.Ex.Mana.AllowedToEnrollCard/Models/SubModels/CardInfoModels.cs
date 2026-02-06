using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Mediator.Ex.Mana.AllowedToEnrollCard.Models.SubModels
{
    public class CardInfoResponse
    {
        [JsonPropertyName("last4DigitIban")]
        public string Last4DigitIban { get; set; }

        [JsonPropertyName("last4DigitPans")]
        public List<string> Last4DigitPans { get; set; }
    }

    public class CardInfoResultData
    {
        public string Last4DigitIban { get; set; }

        public List<string> Last4DigitPans { get; set; }

        public static CardInfoResultData Set(CardInfoResponse response)
        { 
            if(response is null)
                return null;

            return new CardInfoResultData 
            {
                Last4DigitIban = response.Last4DigitIban,
                Last4DigitPans = response.Last4DigitPans
            };        
        }
    }
}
