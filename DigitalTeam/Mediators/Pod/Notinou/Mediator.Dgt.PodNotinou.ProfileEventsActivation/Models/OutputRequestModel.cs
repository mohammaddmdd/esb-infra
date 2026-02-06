using Mediator.Dgt.PodNotinou.ProfileEventsActivation.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.ProfileEventsActivation.Models
{
    internal class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "owner", inputRequest.Owner.ToSafeString() }
            };

            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "primaryId", inputRequest.PrimaryId);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "primaryIdType", inputRequest.PrimaryIdType);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "secondaryId", inputRequest.SecondaryId);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "secondaryIdType", inputRequest.SecondaryIdType);
            CommonHelper.AddOnNotNull(queryString, "eventId", inputRequest.EventId);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "eventCategoryName", inputRequest.EventCategoryName);

            return queryString;
        }
    }
}
