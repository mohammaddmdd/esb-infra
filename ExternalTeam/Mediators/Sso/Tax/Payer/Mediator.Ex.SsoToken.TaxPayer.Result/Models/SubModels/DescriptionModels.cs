using Newtonsoft.Json;

namespace Mediator.Ex.SsoToken.TaxPayer.Result.Models.SubModels
{
    public class Description
    {
        [JsonProperty("msg")]
        public string Message { get; set; }

        [JsonProperty("mid")]
        public long? MessageId { get; set; }

        public static Description Set(string message, long? messageId)
        {
            if (!messageId.HasValue || string.IsNullOrWhiteSpace(message))
                return null;
            return new Description
            {
                Message = message,
                MessageId = messageId
            };
        }
    }
}
