using Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.OutputRequestModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest, string productId, string apiKey)
        {
            if (inputRequest == null)
                return null;

          var urlEncodedParams= new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string> ("body", OutputRequestBody.Create(inputRequest).ToSafeJson()),
                new KeyValuePair<string, string>("scProductId", productId),
                new KeyValuePair<string, string>("scApiKey", apiKey)
            };

            return urlEncodedParams;
        }
    }
}
