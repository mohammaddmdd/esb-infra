using Mediator.Dgt.Pod.SSO.GetListKeys.Helpers;

namespace Mediator.Dgt.Pod.SSO.GetListKeys.Models;

public class OutputRequest
{
    public static Dictionary<string, string> Create(InputRequest inputRequest)
    {
        if (inputRequest == null)
            return null;

        var queryString = new Dictionary<string, string>();

        CommonHelper.AddOnNotNullOrEmpty(queryString, "keyFormat", inputRequest.KeyFormat);

        return queryString;
    }
}