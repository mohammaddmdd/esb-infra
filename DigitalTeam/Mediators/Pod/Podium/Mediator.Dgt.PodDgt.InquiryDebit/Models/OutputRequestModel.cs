using System.Collections.Generic;
namespace Mediator.Dgt.PodDgt.InquiryDebit.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Set(InputRequest inputRequest, string productId, string apiKey)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>();
            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                                    {
                                        new KeyValuePair<string, string>("scProductId", productId),
                                        new KeyValuePair<string, string>("scApiKey", apiKey),
                                        new KeyValuePair<string, string>("Mobile", inputRequest.Mobile),
                                        new KeyValuePair<string, string>("type", inputRequest.Type)
                                    }
                                 );

            return outputParams;
        }
    }
}
