using Digital.Test.Unit.Shared.Helpers;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models
{
    internal class OutputRequestTest
    {
        public static Dictionary<string, string> Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();
            CommonHelper.AddOnNotNull(queryString, "owner", inputRequest.Owner);
            CommonHelper.AddOnNotNull(queryString, "primaryId", inputRequest.PrimaryId);
            CommonHelper.AddOnNotNull(queryString, "primaryIdType", inputRequest.PrimaryIdType);
            CommonHelper.AddOnNotNull(queryString, "secondaryId", inputRequest.SecondaryId);
            CommonHelper.AddOnNotNull(queryString, "secondaryIdType", inputRequest.SecondaryIdType);
            CommonHelper.AddOnNotNull(queryString, "offset", inputRequest.Offset);
            CommonHelper.AddOnNotNull(queryString, "size", inputRequest.Size);
            CommonHelper.AddOnNotNull(queryString, "eventName", inputRequest.EventName);
            CommonHelper.AddOnNotNull(queryString, "eventCategoryName", inputRequest.EventCategoryName);
            CommonHelper.AddOnNotNull(queryString, "businessActivation", inputRequest.BusinessActivation);
            CommonHelper.AddOnNotNull(queryString, "withContactInfo", inputRequest.WithContactInfo);

            return queryString;
        }
    }
}
