using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>
            {
                { "primaryId", inputRequest.PrimaryId },
                { "primaryIdType", inputRequest.PrimaryIdType }
            };

            CommonHelper.CheckNotNull(queryString, inputRequest.Owner, "owner");
            CommonHelper.CheckNotNull(queryString, inputRequest.SecondaryId, "secondaryId");
            CommonHelper.CheckNotNull(queryString, inputRequest.SecondaryIdType, "secondaryIdType");
            CommonHelper.CheckNotNull(queryString, inputRequest.WithSecondaries, "withSecondaries");

            return queryString;
        }
    }
}
