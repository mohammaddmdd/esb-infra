using Newtonsoft.Json;

namespace Mediator.Pol.PolAuthorizeRequest.Models
{
    public class Result
    {
        [JsonProperty("statusCode")]
        public int StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        public static Result Create(int sourceCode, string message)
        {
            if (message is null)
                return null;

            return new Result 
            { 
                StatusCode = sourceCode,
                Message = message 
            };

        }
    }
}
