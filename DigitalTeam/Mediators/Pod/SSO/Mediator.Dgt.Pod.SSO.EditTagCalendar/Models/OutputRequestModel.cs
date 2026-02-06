using Mediator.Dgt.Pod.SSO.EditTagCalendar.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.EditTagCalendar.Models
{
    internal class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>();

            CommonHelper.AddNoneNullData(outputParams, "tagName", inputRequest.TagName);
            CommonHelper.AddNoneNullData(outputParams, "color", inputRequest.Color);

            return outputParams;
        }
    }
}