using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.InquiryChequeInfo.Models.SubModels
{
    public class SignerResponse
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("legalStamp")]
        public int? LegalStamp { get; set; }
    }

    public class SignerResult
    {        
        public string Name { get; set; }
     
        public int? LegalStamp { get; set; }

        public static SignerResult Set(SignerResponse signerResponse)
        {
            if(signerResponse == null) return null;

            return new SignerResult
            {
                LegalStamp = signerResponse.LegalStamp,
                Name = signerResponse.Name
            };
        }
    }
}
