using System.Collections.Generic;

namespace Mediator.Ex.Topup.Ebtekar.PackageListQuery.Models
{
    public class OutputRequest
    {
        public string Operator { get; set; }

        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null) 
                return null;

            var outputDictionary = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.Operator))
                outputDictionary.Add(nameof(Operator), inputRequest.Operator);

            return outputDictionary;
        }

    }
}
