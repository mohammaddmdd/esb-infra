using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models.SubModels
{
    public class SignerResponseTest
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("legalStamp")]
        public int? LegalStamp { get; set; }
    }

    public class SignerResultTest
    {
        public string Name { get; set; }

        public int? LegalStamp { get; set; }

        public static SignerResultTest Set(SignerResponseTest signerResponse)
        {
            if (signerResponse == null) return null;

            return new SignerResultTest
            {
                LegalStamp = signerResponse.LegalStamp,
                Name = signerResponse.Name
            };
        }
    }
}
