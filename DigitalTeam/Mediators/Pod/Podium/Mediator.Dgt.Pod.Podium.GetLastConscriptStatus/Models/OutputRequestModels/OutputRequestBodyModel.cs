using Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetLastConscriptStatus.Models.OutputRequestModels;

public class OutputRequestBody
{
    [JsonProperty("nationalCode")]
    public string NationalCode { get; set; }

    [JsonProperty("birthDate")]
    public string BirthDate { get; set; }

    public static OutputRequestBody Create(InputRequest inputRequest)
    {
        if (inputRequest == null)
            return null;

        return new OutputRequestBody()
        {
            NationalCode = inputRequest.NationalCode,
            BirthDate = inputRequest.BirthDate
        };
    }

}

