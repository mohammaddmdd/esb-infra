using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.SmartTurn.CancelBooking.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var outputDictionary = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(inputRequest.QueueDate))
                outputDictionary.Add("QueueDate", inputRequest.QueueDate);

            if (!string.IsNullOrWhiteSpace(inputRequest.CenterId))
                outputDictionary.Add("centerId", inputRequest.CenterId);

            if (!string.IsNullOrWhiteSpace(inputRequest.Mobile))
                outputDictionary.Add("mobile", inputRequest.Mobile);

            outputDictionary.Add("qCode", inputRequest.QCode.ToSafeString());

            return outputDictionary;
        }
    }
}
