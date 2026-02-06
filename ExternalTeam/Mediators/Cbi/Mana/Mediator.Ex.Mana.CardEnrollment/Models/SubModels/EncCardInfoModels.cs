using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Mana.CardEnrollment.Models.SubModels
{
    public class EncCardInfo
    {
        [JsonProperty("pan")]
        public string Pan { get; set; }

        public static EncCardInfo Set(string pan)
        {
            if(string.IsNullOrWhiteSpace(pan)) return null;  

            return new EncCardInfo
            {
                Pan = pan,
            };
        }
    }
}
