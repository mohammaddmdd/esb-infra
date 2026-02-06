using Mediator.Dgt.Pod.SSO.CreateCalendar.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.CreateCalendar.Models
{
    public static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("calendarName", inputRequest.CalendarName),
                new KeyValuePair<string, string>("latitude", inputRequest.Latitude),
                new KeyValuePair<string, string>("longitude", inputRequest.Longitude),
            });


            CommonHelper.AddOnNotNull(urlEncodedParams, "description", inputRequest.Description);
            CommonHelper.AddOnNotNull(urlEncodedParams, "timeZone", inputRequest.TimeZone);
            CommonHelper.AddOnNotNull(urlEncodedParams, "accessLevel", inputRequest.AccessLevel);
            CommonHelper.AddOnNotNull(urlEncodedParams, "color", inputRequest.Color);
            CommonHelper.AddOnNotNull(urlEncodedParams, "tags", inputRequest.Tags);

            return urlEncodedParams;
        }
    }
}