using System.Collections.Generic;

namespace Mediator.Pol.CalculateFeeAmount.Models
{
    public class OutputRequest
    {
        internal static Dictionary<string, string> Create(string serviceName, string userName, string password, InputRequest request)
        {
            if (request == null)
                return null;

            return new Dictionary<string, string>
            {
                {"serviceName", serviceName},
                {"userName", userName},
                {"password", password},
                { "amount", request.Amount.ToString() },
                { "customerNumber", request.CustomerNumber ?? string.Empty }                
            };
        }
    }
}
