using Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models;

public class OutputRequest
{
    public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string productId, string apiKey, ILogger logger)
    {
        if (inputRequest == null)
            return null;

        var urlEncodedParams = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("text", inputRequest.Text),
            new KeyValuePair<string, string>("scProductId", productId),
            new KeyValuePair<string, string>("scApiKey", apiKey)
        };


        CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "uniqueName", inputRequest.UniqueName);
        CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "isSync", inputRequest.IsSync.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "isPublic", inputRequest.IsPublic.ToSafeString());
        CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "folderHash", inputRequest.FolderHash);
        CommonHelper.AddOnNotNullOrEmpty(urlEncodedParams, "cachePolicy", inputRequest.CachePolicy.ToSafeString());

        return urlEncodedParams;
    }
}
