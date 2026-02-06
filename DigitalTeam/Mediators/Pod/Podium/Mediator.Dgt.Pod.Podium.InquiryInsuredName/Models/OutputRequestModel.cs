using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models
{
    internal static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string scProductId, string scApiKey)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("scProductId", scProductId),
                                        new KeyValuePair<string, string>("scApiKey", scApiKey),
                                        new KeyValuePair<string, string>("ShenasehGhabz", inputRequest.BillId),
                                        new KeyValuePair<string, string>("ShenasehPardakht", inputRequest.PaymentId)
                                    };

            return outputParams;
        }
    }
}