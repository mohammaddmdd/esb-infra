using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models.ResponseModels;

public class ResponseCustomer
{
    [JsonProperty("businessName")]
    public string BusinessName { get; set; }

    [JsonProperty("daily_limit")]
    public long? DailyLimit { get; set; }
}