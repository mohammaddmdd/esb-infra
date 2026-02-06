using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Pichak.FollowUpInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("apiCode")]
        public int ApiCode { get; set; }

        [JsonProperty("apiIdentity")]
        public string ApiIdentity { get; set; }

        [JsonProperty("callerTerminalName")]
        public string CallerTerminalName { get; set; }

        [JsonProperty("trackId")]
        public string TrackId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                TrackId = inputRequest.TrackId,
                ApiCode = inputRequest.ApiCode,
                ApiIdentity = inputRequest.ApiIdentity,
                CallerTerminalName = inputRequest.CallerTerminalName
            };
        }

    }
}
