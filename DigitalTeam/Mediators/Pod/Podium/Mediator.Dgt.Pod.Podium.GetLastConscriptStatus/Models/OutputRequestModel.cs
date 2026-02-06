using Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models.OutputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models;

public class OutputRequest
{
    [JsonProperty("providerParameters")]
    public OutputProviderParameter ProviderParameter { get; set; }

    [JsonProperty("productEntityId")]
    public string ProductEntityId { get; set; }


    [JsonProperty("apiKey")]
    public string ApiKey { get; set; }


    public static OutputRequest Create(InputRequest inputRequest, string productId, string apiKey)
    {
        if (inputRequest == null)
            return null;

        return new OutputRequest
        {
            ProviderParameter = OutputProviderParameter.Create(inputRequest),
            ApiKey = apiKey,
            ProductEntityId = productId
        };
    }

}

