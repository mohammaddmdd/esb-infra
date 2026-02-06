using Mediator.Dgt.Pod.Podium.FaceVerification.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.FaceVerification.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string scProductId, string scApiKey, string callbackUrl, string businessId)
        {
            var outputParams = new List<KeyValuePair<string, string>>();
            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("scProductId", scProductId),
                                        new KeyValuePair<string, string>("scApiKey", scApiKey),
                                        new KeyValuePair<string, string>("imageHash", inputRequest.ImageHash),
                                        new KeyValuePair<string, string>("callbackTracker", inputRequest.Tracker),
                                        new KeyValuePair<string, string>("callbackUrl", callbackUrl),
                                        new KeyValuePair<string, string>("businessId", businessId)
                                    });

            CommonHelper.AddOnNotNullOrWhiteSpace(outputParams, "videoHash", inputRequest.VideoHash);

            return outputParams;
        }
    }
}
