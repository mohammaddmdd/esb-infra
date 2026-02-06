using Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string type, bool isTemplate)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "type", type},
                { "isTemplate", isTemplate.ToSafeString() }
            };

            CommonHelper.AddOnNotNull(queryString, "offset", inputRequest.Offset);
            CommonHelper.AddOnNotNull(queryString, "size", inputRequest.Size);
            CommonHelper.AddOnNotNull(queryString, "parentId", inputRequest.ParentId);

            return queryString;
        }
    }
}