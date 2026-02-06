using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Models
{
    internal class OutputRequestTest
    {
        internal static Dictionary<string, string> Create(InputRequestTest inputRequest)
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
