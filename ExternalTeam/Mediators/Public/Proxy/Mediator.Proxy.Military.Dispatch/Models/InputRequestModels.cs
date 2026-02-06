using Mediator.Proxy.Military.Dispatch.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Proxy.Military.Dispatch.Models
{
    public interface IRequestBody { }
    public class InputRequest : IRequestBody
    {
        [JsonProperty("payload")]
        public Payload Payload { get; set; }

        [JsonProperty("payloadClass")]
        public string PayloadClass { get; set; }

        [JsonProperty("senderId")]
        public string SenderId { get; set; }

        [JsonProperty("plainId")]
        public string PlainId { get; set; }

        [JsonProperty("encryptedId")]
        public string EncryptedId { get; set; }

        [JsonProperty("receiverId")]
        public string ReceiverId { get; set; }

        [JsonProperty("service")]
        public string Service { get; set; }

        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Payload?.NationalId))
                throw new MediatorException("PayloadNationalIdIsnull", (int)RsCodeType.UnknownError);
        }
    }

    public class Payload
    {
        [JsonProperty("nationalId")]
        public string NationalId { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }
    }
}
