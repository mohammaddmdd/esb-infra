using System.Collections.Generic;

namespace Mediator.Ex.IranianRanking.GetBasicReport.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// کد پیگیری و دریافت استعلام
        /// </summary>
        public string RequestTrackingToken { get; set; }

        public static Dictionary<string, string> Create(InputRequest inputRequest)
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
