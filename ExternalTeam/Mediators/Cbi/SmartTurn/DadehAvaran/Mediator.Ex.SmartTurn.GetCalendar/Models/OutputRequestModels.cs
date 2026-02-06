using System.Collections.Generic;

namespace Mediator.Ex.SmartTurn.GetCalendar.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            var outputDictionary = new Dictionary<string, string>
            {
                { "centerId", inputRequest.CenterId },
                { "serviceId", inputRequest.ServiceId }
            };
            return outputDictionary;
        }
    }    
}
