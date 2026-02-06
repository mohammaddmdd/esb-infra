
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Pol.PolPain001.Models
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
