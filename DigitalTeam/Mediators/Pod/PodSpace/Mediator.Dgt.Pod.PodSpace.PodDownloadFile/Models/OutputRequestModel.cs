using Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();
            CommonHelper.CheckNotNull(queryString, "checkUserGroupAccess", inputRequest.CheckUserGroupAccess);
            CommonHelper.CheckNotNull(queryString, "password", inputRequest.Password);
            
            return queryString;
        }

    }
}
