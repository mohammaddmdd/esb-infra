using System.Collections.Generic;

namespace Mediator.Ex.Topup.Ebtekar.Sale.Models
{
    public class OutputRequest
    {
        public string SaleID { get; set; }
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null) 
                return null;

            var outputDictionary = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(inputRequest.SaleId))
                outputDictionary.Add(nameof(SaleID), inputRequest.SaleId);
            return outputDictionary;
        }

    }
}
