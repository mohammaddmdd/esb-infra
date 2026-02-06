using Mediator.Dgt.Pod.SSO.CreateTagCalendar.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.CreateTagCalendar.Models
{
    internal class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("tagName", inputRequest.TagName)
            };

            CommonHelper.AddNonNullData(outputParams, "color", inputRequest.Color);

            return outputParams;
        }
    }
}
