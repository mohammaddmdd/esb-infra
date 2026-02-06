using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Edgham.TosanAuthenticate.Models
{
    public class OutputRequest
    {
        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("channelId")]
        public long? ChannelId { get; set; }

        public static OutputRequest Set(InputRequest request, long? ChannelId)
        {
            return new OutputRequest
            {
                Username = request.Username,
                Password = request.Password,
                ChannelId = ChannelId
            };
        }      
    }
}