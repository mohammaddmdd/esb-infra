using Mediator.Dgt.Pod.PodSpace.SearchDocument.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "formType", inputRequest.FormType }
            };

            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "branchName", inputRequest.BranchName);
            CommonHelper.AddOnNotNull(queryString, "fromDate", inputRequest.FromDate);
            CommonHelper.AddOnNotNull(queryString, "toDate", inputRequest.ToDate);
            CommonHelper.AddOnNotNull(queryString, "size", inputRequest.Size);
            CommonHelper.AddOnNotNull(queryString, "start", inputRequest.Start);

            return queryString;
        }
    }
}