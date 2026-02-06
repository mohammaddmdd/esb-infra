using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.ChallengeCode.Result.Models.SubModels
{
    public class ActivationData
    {
        public Activation ActivationInputRequest { get; set; }
        public Dictionary<string, string> RequestHeaders { get; set; }
        public static ActivationData Create(Activation activationInputRequest, Dictionary<string, string> headers)
        {
            if (activationInputRequest == null || headers == null || !headers.Any()) return null;
            return new ActivationData
            {
                ActivationInputRequest = activationInputRequest,
                RequestHeaders = headers
            };
        }
    }
}
