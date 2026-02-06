using Mediator.Dgt.Pod.SSO.EditCalendar.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.EditCalendar.Models
{
    internal static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>());

            CommonHelper.AddNoneNullData(urlEncodedParams, "calendarName", inputRequest.CalendarName);
            CommonHelper.AddNoneNullData(urlEncodedParams, "description", inputRequest.Description);
            CommonHelper.AddNoneNullData(urlEncodedParams, "latitude", inputRequest.Latitude);
            CommonHelper.AddNoneNullData(urlEncodedParams, "longitude", inputRequest.Longitude);
            CommonHelper.AddNoneNullData(urlEncodedParams, "timeZone", inputRequest.TimeZone);
            CommonHelper.AddNoneNullData(urlEncodedParams, "accessLevel", inputRequest.AccessLevel);
            CommonHelper.AddNoneNullData(urlEncodedParams, "color", inputRequest.Color);
            CommonHelper.AddNotNull(urlEncodedParams, "tags", inputRequest.Tags);

            return urlEncodedParams;
        }
    }
}
