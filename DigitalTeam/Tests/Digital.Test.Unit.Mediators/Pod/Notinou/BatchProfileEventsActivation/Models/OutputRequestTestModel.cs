using Digital.Test.Unit.Shared.Helpers;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models
{
    internal class OutputRequestTest
    {
        public static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();

            CommonHelper.AddOnNotNull(queryString, "owner", inputRequest.Owner);

            return queryString;
        }
    }
}