using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeRevoke.Models.SubModels;

namespace Mediator.Ex.Chakad.ChequeRevoke.Models
{
    public class OutputRequest
    {        
        [JsonProperty("revokeCheque")]
        public RevokeChequeOutputRequest RevokeCheque { get; set; }

        [JsonProperty("sign")]
        public SignOutputRequest Sign { get; set; }

        internal static OutputRequest Create(InputRequest input)
        { 
            if(input == null) return null;
            return new OutputRequest
            {
                RevokeCheque = RevokeChequeOutputRequest.Create(input.RevokeCheque),
                Sign = SignOutputRequest.Create(input.Sign), 
            };
        }
    }
}
