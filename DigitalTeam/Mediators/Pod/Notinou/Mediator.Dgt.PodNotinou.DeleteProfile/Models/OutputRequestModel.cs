using Mediator.Dgt.PodNotinou.DeleteProfile.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.DeleteProfile.Models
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

            return queryString;
        }
    }
}
