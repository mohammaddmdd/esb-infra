using Digital.Test.Unit.Shared.Helpers;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.ProfileEventsActivation.Models
{
    internal class OutputRequestTest
    {
        internal static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();

            CommonHelper.AddOnNotNull(queryString, "primaryId", inputRequest.PrimaryId);
            CommonHelper.AddOnNotNull(queryString, "primaryIdType", inputRequest.PrimaryIdType);
            CommonHelper.AddOnNotNull(queryString, "secondaryId", inputRequest.SecondaryId);
            CommonHelper.AddOnNotNull(queryString, "secondaryIdType", inputRequest.SecondaryIdType);
            CommonHelper.AddOnNotNull(queryString, "owner", inputRequest.Owner);
            CommonHelper.AddOnNotNull(queryString, "eventId", inputRequest.EventId);
            CommonHelper.AddOnNotNull(queryString, "eventCategoryName", inputRequest.EventCategoryName);

            return queryString;
        }
    }
}
