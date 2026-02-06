using Mediator.Dgt.Pod.CorePlatform.MakeUnCommercialPodDeposit.Helpers;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.MakeUnCommercialPodDeposit.Models
{
    internal class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "sheba" , inputRequest.Iban.RemoveIBansIR(logger)}
            };

            return queryString;
        }
    }
}