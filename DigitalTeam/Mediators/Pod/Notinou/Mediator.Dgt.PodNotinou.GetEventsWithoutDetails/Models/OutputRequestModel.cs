using Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models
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
            CommonHelper.AddOnNotNull(queryString, "businessActivation", inputRequest.BusinessActivation);
            CommonHelper.AddOnNotNull(queryString, "withContactInfo", inputRequest.WithContactInfo);
            CommonHelper.AddOnNotNull(queryString, "categoryActivation", inputRequest.CategoryActivation);

            return queryString;
        }
    }
}
