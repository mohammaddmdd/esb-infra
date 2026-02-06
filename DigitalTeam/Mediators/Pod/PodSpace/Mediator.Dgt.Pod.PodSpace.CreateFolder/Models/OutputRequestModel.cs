using Mediator.Dgt.Pod.PodSpace.CreateFolder.Helpers;

namespace Mediator.Dgt.Pod.PodSpace.CreateFolder.Models;

public class OutputRequest
{
    public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
    {

        if (inputRequest == null)
            return null;

        var urlEncodedParams = new List<KeyValuePair<string, string>>();
        urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("name", inputRequest.Name)
            });

        CommonHelper.AddOnNotNull(urlEncodedParams, "uniqueName", inputRequest.UniqueName);
        CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "parentHash", inputRequest.ParentHash);

        return urlEncodedParams;

    }
}
