using Mediator.Ex.Chakad.Activation.Callback.Shares;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Chakad.Activation.Callback.Models.SubModels
{
    public class ActivationData
    {
        public ActivationInputRequest ActivationInputRequest { get; set; }
        public Dictionary<string, string> RequestHeaders { get; set; }

        public void Validate()
        {
            if (ActivationInputRequest?.Sign == null)
                throw new MediatorException("ActivationSignDataIsNull", (int)RsCodeType.UnknownError);

            if (RequestHeaders == null || !RequestHeaders.Any())
                throw new MediatorException("ActivationRequestHeadersIsNull", (int)RsCodeType.UnknownError);
        }
    }
}
