using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels
{
    public class SignerInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(1:1)=>1114")]
        public string SignerPersonType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string SignerNationalId { get; set; }
    }

    public class SignerOutputRequest
    {
        [JsonProperty("signerPersonType")]
        public string SignerPersonType { get; set; }

        [JsonProperty("signerNationalId")]
        public string SignerNationalId { get; set; }

        public static SignerOutputRequest Set(SignerInputRequest signersItemInput)
        {
            if (signersItemInput == null) return null;

            return new SignerOutputRequest
            {
                SignerNationalId = signersItemInput.SignerNationalId,
                SignerPersonType = signersItemInput.SignerPersonType
            };
        }
    }
}
