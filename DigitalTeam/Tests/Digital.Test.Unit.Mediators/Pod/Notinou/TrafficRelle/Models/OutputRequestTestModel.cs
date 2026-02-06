using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.TrafficRelle.Models
{
    public class OutputRequestTest
    {
        public static Dictionary<string, string> Create(InputRequestTest inputRequest)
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
