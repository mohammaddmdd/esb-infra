using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.VirtualBillReceipt.Models.ResponseModels
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Set(InputRequest inputRequest, string productId, string scApiKey)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>();
            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("scProductId", productId),
                                        new KeyValuePair<string, string>("scApiKey", scApiKey),
                                        new KeyValuePair<string, string>("payDate", inputRequest.PayDate),
                                        new KeyValuePair<string, string>("billId", inputRequest.BillId),
                                        new KeyValuePair<string, string>("paymentId", inputRequest.PayId),
                                        new KeyValuePair<string, string>("refCode", inputRequest.RefId),
                                        new KeyValuePair<string, string>("sendDate", inputRequest.SendDate)
                                    }
                                 );
            return outputParams;
        }
    }
}
