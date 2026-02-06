using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetStandardReport.Models
{
    public class OutputRequest
    {
        public string RequestTrackingToken { get; set; }       

        public static Dictionary<string, string> Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var dictionary = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.RequestTrackingToken))
                dictionary.Add(nameof(RequestTrackingToken), inputRequest.RequestTrackingToken);

            return dictionary;
        }
    }
}
