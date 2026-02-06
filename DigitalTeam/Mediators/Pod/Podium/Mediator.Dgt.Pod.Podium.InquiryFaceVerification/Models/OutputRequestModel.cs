using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.InquiryFaceVerification.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string scProductId, string scApiKey, string businessId)
        {
            var outputParams = new List<KeyValuePair<string, string>>();

            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("scProductId", scProductId),
                                        new KeyValuePair<string, string>("scApiKey", scApiKey),
                                        new KeyValuePair<string, string>("tracker", inputRequest.Tracker),
                                        new KeyValuePair<string, string>("businessId", businessId)
                                    });

            return outputParams;
        }
    }
}
