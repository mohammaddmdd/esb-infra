
using Newtonsoft.Json;

namespace Mediator.Ex.Sahab.File.CardRecognition.Models.SubModels
{
    public class DataObjectResponse
    {
        public CardNumberResponse CardNumber { get; set; }

        public LogoResponse Logo { get; set; }

        public ExpirationDateResponse ExpirationDate { get; set; }

        public Cvv2Response Cvv2 { get; set; }
    }

    public class DataObjectResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public CardNumberResult CardNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public LogoResult Logo { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ExpirationDateResult ExpirationDate { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Cvv2Result Cvv2 { get; set; }

        public static DataObjectResult Set(DataObjectResponse model)
        {
            if (model is null) return null;

            return new DataObjectResult
            {
                CardNumber = CardNumberResult.Set(model.CardNumber),
                Cvv2 = Cvv2Result.Set(model.Cvv2),
                ExpirationDate = ExpirationDateResult.Set(model.ExpirationDate),
                Logo = LogoResult.Set(model.Logo)
            };
        }
    }
}
