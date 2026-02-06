using Mediator.Ex.Chakad.ChequeUnBlock.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.ChequeUnBlock.Models
{
    public class OutputRequest
    {
        [JsonProperty("sign")]
        public SignOutputRequest Sign { get; set; }

        [JsonProperty("unblockCheque")]
        public UnblockChequeOutputRequest UnblockCheque { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                Sign = SignOutputRequest.Set(inputRequest.Sign),
                UnblockCheque = UnblockChequeOutputRequest.Set(inputRequest.UnblockCheque)
            };
        }
    }
}
