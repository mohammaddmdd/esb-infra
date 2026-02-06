using Mediator.Dgt.PodNotinou.InquiryEventActions.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models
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

            CommonHelper.AddOnNotNull(queryString, "size", inputRequest.Size);
            CommonHelper.AddOnNotNull(queryString, "offset", inputRequest.Offset);
            CommonHelper.AddOnNotNull(queryString, "showAllActions", inputRequest.ShowAllActions);

            return queryString;
        }
    }
}
