using System.Collections.Generic;

namespace Mediator.Ex.SmartTurn.GetCenterInfo.Models
{
    public class OutputRequest
    {        
        public string id { get; set; }
        
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var outputDictionary = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.CenterId))
                outputDictionary.Add(nameof(id), inputRequest.CenterId);           

            return outputDictionary;
        }
    }
}
