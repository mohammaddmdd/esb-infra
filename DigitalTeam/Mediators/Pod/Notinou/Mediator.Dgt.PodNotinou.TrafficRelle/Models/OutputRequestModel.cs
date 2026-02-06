using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.TrafficRelle.Models
{
    internal class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "to", inputRequest.To },
                { "from", inputRequest.From },
                { "text", inputRequest.Text },
            };

            return queryString;
        }
    }
}
