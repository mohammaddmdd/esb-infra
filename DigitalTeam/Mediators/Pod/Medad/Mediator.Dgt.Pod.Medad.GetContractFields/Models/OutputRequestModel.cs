using Mediator.Dgt.Pod.Medad.GetContractFields.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Medad.GetContractFields.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();
            CommonHelper.AddOnNotNull(queryString, "identifier", inputRequest.Identifier);
            CommonHelper.AddOnNotNull(queryString, "nested", inputRequest.Nested);
            CommonHelper.AddOnNotNull(queryString, "innerFields", inputRequest.InnerFields);

            return queryString;
        }
    }
}
