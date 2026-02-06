using Mediator.Dgt.PodNotinou.ReissueInvoice.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.ReissueInvoice.Models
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
                { "primaryId", inputRequest.PrimaryId },
                { "primaryIdType", inputRequest.PrimaryIdType },
            };

            return queryString;
        }
    }
}
