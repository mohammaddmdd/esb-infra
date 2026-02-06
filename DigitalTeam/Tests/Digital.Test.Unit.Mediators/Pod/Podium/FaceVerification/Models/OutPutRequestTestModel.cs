using Digital.Test.Unit.Shared.Helpers;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification.Models
{
    public class OutputRequestTest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequestTest inputRequest, string scProductId, string scApiKey, string callbackUrl, string businessId)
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

            CommonHelper.AddOnNotNull(outputParams, "videoHash", inputRequest.VideoHash);

            return outputParams;
        }
    }
}
