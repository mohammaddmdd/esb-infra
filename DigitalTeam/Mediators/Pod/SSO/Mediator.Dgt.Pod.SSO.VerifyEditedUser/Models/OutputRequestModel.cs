
using Mediator.Dgt.Pod.SSO.VerifyEditedUser.Helpers;

namespace Mediator.Dgt.Pod.SSO.VerifyEditedUser.Models;

public class OutputRequest
{
    public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
    {
        if (inputRequest == null)
            return null;

        var urlEncodedParams = new List<KeyValuePair<string, string>>
        {
           new KeyValuePair<string, string> ("code", inputRequest.Code)
        };

        CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "identity", inputRequest.Identity);
        CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "identityType", inputRequest.IdentityType);

        return urlEncodedParams;
    }
}
