
using System.Collections.Generic;

namespace Mediator.Ex.SmartTurn.AddBooking.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            var outputDictionary = new Dictionary<string, string>()
            {
                { "dateId", inputRequest.DateId.ToString() }
            };

            if (!string.IsNullOrWhiteSpace(inputRequest.CenterId))
                outputDictionary.Add("centerId", inputRequest.CenterId);

            if (!string.IsNullOrWhiteSpace(inputRequest.Mobile))
                outputDictionary.Add("mobile", inputRequest.Mobile);

            return outputDictionary;

        }
    }
}
