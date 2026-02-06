using Newtonsoft.Json;

namespace Mediator.Pol.PolPain007.Models
{
    public class Result
    {
        [JsonProperty("statusCode")]
        public int StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        public static Result Create(int rsCode, string message)
        {
            return new Result { Message = message, StatusCode = rsCode };
        }
    }
}
