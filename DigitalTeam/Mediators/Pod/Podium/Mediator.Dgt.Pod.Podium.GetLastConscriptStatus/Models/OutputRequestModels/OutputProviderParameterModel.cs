

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models.OutputRequestModels;

public class OutputProviderParameter
{
    [JsonProperty("body")]
    public OutputRequestBody OutputRequestBody { get; set; }


    public static OutputProviderParameter Create(InputRequest inputRequest)
    {
        if (inputRequest == null)
            return null;

        return new OutputProviderParameter
        {
            OutputRequestBody = OutputRequestBody.Create(inputRequest)
        };
    }

}
