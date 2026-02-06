using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Exception.Handler.V19.Models
{
    public class Result
    {

        [JsonProperty("messageId")]
        public int MessageId { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("dtl")]
        public List<string> Dtl { get; set; }

        public static Result Create(int messageId, string message)
        {
            return new Result
            {
                MessageId = messageId,
                Message = message,
                Dtl = new List<string>(),
            };
        }
    }
}
