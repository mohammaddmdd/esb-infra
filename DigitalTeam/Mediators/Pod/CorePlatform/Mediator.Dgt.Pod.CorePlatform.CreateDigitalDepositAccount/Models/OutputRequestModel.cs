using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Models
{
    public class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "userId" , inputRequest.UserId }
            };

            return queryString;
        }
    }
}