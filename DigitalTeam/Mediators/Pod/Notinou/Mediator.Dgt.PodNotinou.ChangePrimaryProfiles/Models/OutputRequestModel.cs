using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.PodNotinou.ChangePrimaryProfiles.Models
{
    internal class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "secondaryId", inputRequest.SecondaryId },
                { "secondaryIdType", inputRequest.SecondaryIdType },
                { "owner", inputRequest.Owner.ToSafeString() },
            };

            return queryString;
        }
    }
}

