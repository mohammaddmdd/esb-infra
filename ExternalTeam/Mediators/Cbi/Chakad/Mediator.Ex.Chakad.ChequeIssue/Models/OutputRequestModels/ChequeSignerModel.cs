using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.OutputRequestModels
{
    public class OutputChequeSigner
    {
        [JsonProperty("signer")]
        public OutputRealSigner Signer { get; set; }

        [JsonProperty("signGrantor")]
        public OutputSignGrantor SignGrantor { get; set; }

        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }

        internal static OutputChequeSigner Set(InputChequeSigner inputChequeSigner)
        {
            if (inputChequeSigner == null)
                return null;

            return new OutputChequeSigner
            {
                Signer = OutputRealSigner.Set(inputChequeSigner.Signer),
                SignGrantor = OutputSignGrantor.Set(inputChequeSigner.SignGrantor),
                LegalStamp = inputChequeSigner.LegalStamp
            };
        }
    }
}
