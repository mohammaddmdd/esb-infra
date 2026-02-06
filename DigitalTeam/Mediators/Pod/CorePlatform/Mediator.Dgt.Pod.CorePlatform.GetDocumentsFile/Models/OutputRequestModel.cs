using Mediator.Dgt.Pod.CorePlatform.GetDocumentsFile.Helpers;
using Mediator.Dgt.Pod.CorePlatform.GetDocumentsFile.Shared;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.GetDocumentsFile.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "workingDate" , inputRequest.WorkingDate.ReplaceRegex(ConstVariables.DateSeparator,"", logger)},
            };
           
            return queryString;
        }
    }
}
