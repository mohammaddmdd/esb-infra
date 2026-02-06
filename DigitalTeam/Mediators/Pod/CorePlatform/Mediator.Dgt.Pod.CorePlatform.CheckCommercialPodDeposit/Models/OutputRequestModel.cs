using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.CheckCommercialPodDeposit.Models
{
    internal class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "sheba" , inputRequest.Iban}
            };

            return queryString;
        }
    }
}
