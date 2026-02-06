using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.CancelShaparakIssueDocument.Models
{
    internal class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, string transactionId)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                {"transactionReferenceId" , transactionId},
            };

            return queryString;
        }
    }
}
