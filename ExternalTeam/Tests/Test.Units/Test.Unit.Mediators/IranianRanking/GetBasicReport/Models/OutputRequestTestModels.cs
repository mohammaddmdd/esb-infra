
using System.Collections.Generic;

namespace Test.Unit.Mediators.IranianRanking.GetBasicReport.Models
{
    public class OutputRequestTest
    {
        public string RequestTrackingToken { get; set; }


        public static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputDictionary = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.RequestTrackingToken))
                outputDictionary.Add(nameof(RequestTrackingToken), inputRequest.RequestTrackingToken);

            return outputDictionary;
        }
    }
}
