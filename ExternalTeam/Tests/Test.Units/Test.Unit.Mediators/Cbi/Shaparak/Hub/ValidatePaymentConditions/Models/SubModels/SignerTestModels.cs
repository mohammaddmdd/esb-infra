
using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels
{
    public class SignerInputRequestTest
    {
        public string SignerPersonType { get; set; }

        public string SignerNationalId { get; set; }
    }

    public class SignerOutputRequestTest
    {
        [JsonProperty("signerPersonType")]
        public string SignerPersonType { get; set; }

        [JsonProperty("signerNationalId")]
        public string SignerNationalId { get; set; }

        public static SignerOutputRequestTest Set(SignerInputRequestTest signersItemInput)
        {
            if (signersItemInput == null) return null;

            return new SignerOutputRequestTest
            {
                SignerNationalId = signersItemInput.SignerNationalId,
                SignerPersonType = signersItemInput.SignerPersonType
            };
        }
    }
}
