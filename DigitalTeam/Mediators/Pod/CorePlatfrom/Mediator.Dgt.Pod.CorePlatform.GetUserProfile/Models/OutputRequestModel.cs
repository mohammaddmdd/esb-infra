using Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Helpers;
using System.Collections.Generic;
namespace Mediator.Dgt.Pod.CorePlatform.GetUserProfile.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();
            CommonHelper.CheckNotNull(queryString, "client_id", inputRequest.ClientId);
            CommonHelper.CheckNotNull(queryString, "client_secret", inputRequest.ClientSecret);

            return queryString;
        }
    }
}
