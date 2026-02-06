using Newtonsoft.Json;

namespace Mediator.ExceptionHandler.V21.Models;

public class EsbResult
{
    [JsonProperty("statusCode")]
    public int StatusCode { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; }

    public static EsbResult Create(int rsCode, string message)
    {
        return new EsbResult
        {
            StatusCode = rsCode,
            Message = message
        };
    }
}
