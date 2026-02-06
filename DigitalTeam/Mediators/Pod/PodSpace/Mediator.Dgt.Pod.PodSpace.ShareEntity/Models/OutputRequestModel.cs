using Mediator.Dgt.Pod.PodSpace.ShareEntity.Helpers;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models;

public class OutputRequest
{
    public static Dictionary<string, string> Create(InputRequest inputRequest, long expertion)
    {

        if (inputRequest == null)
            return null;

        var dictionary = new Dictionary<string, string>
        {
            { "expiration", expertion.ToString() }
        };

        CommonHelper.AddOnNotNull(dictionary, "access", inputRequest.Access);

        CommonHelper.AddOnNotNullOrEmpty(dictionary, "identityType", inputRequest.IdentityType);

        return dictionary;

    }
}