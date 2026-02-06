using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.SmartTurn.ConfirmBooking.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            var outputDictionary = new Dictionary<string, string>
            {
                { "centerId", inputRequest.CenterId },
                { "dateId", inputRequest.DateId.ToSafeString() },
                { "mobile", inputRequest.Mobile },
                { "qCode", inputRequest.QCode.ToSafeString() }
            };
            return outputDictionary;
        }
    }
}
