using Apache.NMS.ActiveMQ.Commands;
using Newtonsoft.Json;
using System.Collections.Generic;
using EsbDescription = Mediator.Exception.Handler.V14.Models.Description;

namespace Mediator.Exception.Handler.V14.Models
{
    public class Result
    {

        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("exp")]
        public decimal? ExpireIn { get; set; }

        [JsonProperty("st")]
        public long? Status { get; set; }

        [JsonProperty("dcs")]
        public List<EsbDescription> Description { get; set; }
        public static Result Create(long MessageId, string message)
        {
            return new Result
            {
                Status = 0,
                Token = null,
                ExpireIn = null,
                Description = new List<EsbDescription> { EsbDescription.Set(message, MessageId) }
            };
        }
    }
}
