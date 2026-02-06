using Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Models
{
    internal class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "owner", inputRequest.Owner.ToSafeString() },
            };
            CommonHelper.AddOnNotNullOrEmpty(queryString, "primaryId", inputRequest.PrimaryId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "primaryIdType", inputRequest.PrimaryIdType);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "secondaryId", inputRequest.SecondaryId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "secondaryIdType", inputRequest.SecondaryIdType);

            return queryString;
        }
    }
}
