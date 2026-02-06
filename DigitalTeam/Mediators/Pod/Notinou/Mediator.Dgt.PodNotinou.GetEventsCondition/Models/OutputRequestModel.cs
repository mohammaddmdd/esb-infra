using System.Collections.Generic;
using Mediator.Dgt.PodNotinou.GetEventsCondition.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.PodNotinou.GetEventsCondition.Models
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
            CommonHelper.AddOnNotNull(queryString, "withSecondaries", inputRequest.WithSecondaries);

            return queryString;
        }
    }
}
