using Mediator.Dgt.PodNotinou.UpdateProfileInfo.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.UpdateProfileInfo.Models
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
                { "primaryId", inputRequest.PrimaryId.ToSafeString() },
                { "primaryIdType", inputRequest.PrimaryIdType.ToSafeString() }
            };

            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "secondaryId", inputRequest.SecondaryId);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "secondaryIdType", inputRequest.SecondaryIdType);

            return queryString;
        }
    }
}

