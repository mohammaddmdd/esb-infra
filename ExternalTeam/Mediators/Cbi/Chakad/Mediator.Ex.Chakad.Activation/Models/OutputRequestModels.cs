using Mediator.Ex.Chakad.Activation.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.Activation.Models
{
    public class OutputRequest
    {
        [JsonProperty("customerActivation")]
        public CustomerActivationOutputRequest CustomerActivation { get; set; }

        [JsonProperty("sign")]
        public SignOutputRequest Sign { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                CustomerActivation = CustomerActivationOutputRequest.Set(inputRequest),
                Sign = SignOutputRequest.Set(inputRequest.Sign)
            };
        }
    }
}
