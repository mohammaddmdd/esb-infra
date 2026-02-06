using Mediator.Dgt.Pod.SSO.AddThings.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AddThings.Models
{
    public static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("name", inputRequest.Name),
                new KeyValuePair<string, string>("type", inputRequest.Type),
            });

            CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "title", inputRequest.Title);
            CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "description", inputRequest.Description);
            CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "metadata", inputRequest.Metadata);
            CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "owner", inputRequest.Owner);
            CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "ownerType", inputRequest.OwnerType);
            CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "creator", inputRequest.Creator);
            CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "creatorType", inputRequest.CreatorType);
            CommonHelper.AddOnNotNull(urlEncodedParams, "active", inputRequest.Active);
            CommonHelper.AddOnNotNull(urlEncodedParams, "shareUserIdentity", inputRequest.ShareUserIdentity);
            CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "shareUserIdentityType", inputRequest.ShareUserIdentityType);

            return urlEncodedParams;
        }
    }
}
