using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Mediator.Ex.Chakad.ChequeIssue.Models.OutputRequestModels
{
    public class OutputRequest
    {
        [JsonProperty("cheque")]
        public OutputCheque Cheque { get; set; }

        [JsonProperty("sign")]
        public OutputSign Sign { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Cheque = OutputCheque.Set(inputRequest.Cheque),
                Sign = OutputSign.Set(inputRequest.Sign)
            };
        }
    }
}
