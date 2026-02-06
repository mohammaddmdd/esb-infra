using Mediator.Dgt.PodNotinou.InsertProfileContacts.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.InsertProfileContacts.Models
{
    internal class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "primaryId", inputRequest.PrimaryId },
                { "primaryIdType", inputRequest.PrimaryIdType },
                { "owner", inputRequest.Owner.ToSafeString() }
            };

            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "secondaryId", inputRequest.SecondaryId);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "secondaryIdType", inputRequest.SecondaryIdType);
            CommonHelper.AddOnNotNull(queryString, "eventId", inputRequest.EventId);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "eventCategoryName", inputRequest.EventCategoryName);

            return queryString;
        }
    }
}
