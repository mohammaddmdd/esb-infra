using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.BankInheritance.Models.SubModels
{
    public class FailedMessageResponse
    {
        [JsonProperty("code")]
        public int? Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class FailedMessageResult
    {
        public int? Code { get; set; }

        public string Message { get; set; }

        public static FailedMessageResult Set(FailedMessageResponse failedMessage)
        {
            if(failedMessage is null)
                return null;
            return new FailedMessageResult
            {
                Code = failedMessage.Code,
                Message = failedMessage.Message
            };
        }
    }
}
