using Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Helpers;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models
{
    internal class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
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
            CommonHelper.AddOnNotNull(queryString, "offset", inputRequest.Offset);
            CommonHelper.AddOnNotNull(queryString, "size", inputRequest.Size);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "eventName", inputRequest.EventName);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "eventCategoryName", inputRequest.EventCategoryName);
            CommonHelper.AddOnNotNull(queryString, "withContactInfo", inputRequest.WithContactInfo);

            return queryString;
        }
    }
}