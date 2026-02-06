using Mediator.Dgt.PodNotinou.GetProfileActions.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetProfileActions.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            var queryString = new Dictionary<string, string>
            {
                { "eventId", inputRequest.EventId.ToSafeString() },
                { "primaryId", inputRequest.PrimaryId },
                { "primaryIdType", inputRequest.PrimaryIdType }
            };
            CommonHelper.CheckNotNull(queryString, inputRequest.Owner, "owner");
            CommonHelper.CheckNotNull(queryString, inputRequest.SecondaryId, "secondaryId");
            CommonHelper.CheckNotNull(queryString, inputRequest.SecondaryIdType, "secondaryIdType");

            return queryString;
        }
    }
}
