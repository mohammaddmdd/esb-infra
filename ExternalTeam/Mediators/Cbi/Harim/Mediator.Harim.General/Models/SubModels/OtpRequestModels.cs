using Newtonsoft.Json;

namespace Mediator.Harim.General.Models.SubModels
{
    public class OtpRequest
    {
        [JsonProperty("cardInfo")]
        public CardInfo CardInfo { get; set; }

        [JsonProperty("activationCode")]
        public string ActivationCode { get; set; }

        public static object Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;
            return new OtpRequest()
            {
                CardInfo = CardInfo.Create(inputRequest),
                ActivationCode = string.Empty
            };
        }
    }
}
