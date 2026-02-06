using Digital.Test.Unit.Infrastructure;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.MakeUnCommercialPodDeposit.Models
{
    internal class OutputRequestTest
    {
        internal static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "sheba" , inputRequest.Iban.RemoveIBansIR()}
            };

            return queryString;
        }
    }
}