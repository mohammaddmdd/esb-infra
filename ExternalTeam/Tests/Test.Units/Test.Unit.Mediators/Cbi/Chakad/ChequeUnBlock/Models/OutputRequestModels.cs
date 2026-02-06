using Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models.SubModels;
using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeUnBlock.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("sign")]
        public SignOutputRequestTest Sign { get; set; }

        [JsonProperty("unBlockCheque")]
        public UnblockChequeOutputRequestTest UnblockCheque { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                Sign = SignOutputRequestTest.Set(inputRequest.Sign),
                UnblockCheque = UnblockChequeOutputRequestTest.Set(inputRequest.UnblockCheque)
            };
        }
    }
}
