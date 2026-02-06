using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Models.SubModels
{
    public class MessageResponse
    {
        [JsonProperty("mid")]
        public long? MessageId { get; set; }

        [JsonProperty("msg")]
        public string Message { get; set; }
    }

    public class MessageResult
    {
        public long? MessageId { get; set; }

        public string Message { get; set; }

        public static MessageResult Create(MessageResponse messageResponse)
        {
            if (messageResponse is null)
                return null;

            return new MessageResult
            {
                Message = messageResponse.Message,
                MessageId = messageResponse.MessageId
            };
        }
    }
}
