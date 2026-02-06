using Newtonsoft.Json;

namespace Mediator.Proxy.Military.Dispatch.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }

        public string Birthdate { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest?.Payload?.NationalId is null)
                return null;

            return new OutputRequest
            {
                NationalCode = inputRequest.Payload.NationalId,
                Birthdate = inputRequest.Payload.BirthDate,
            };
        }
    }

    public class MilitaryOutputRequest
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

        public static MilitaryOutputRequest Create(InputRequest inputRequest) 
        {
            if(inputRequest is null)
                return null;

            return new MilitaryOutputRequest
            {
                Payload = inputRequest.Payload,
                PayloadClass = inputRequest.PayloadClass,
                SenderId = inputRequest.SenderId,
                PlainId = inputRequest.PlainId,
                EncryptedId = inputRequest.EncryptedId,
                Service = inputRequest.Service,
                Action = inputRequest.Action,
                Version = inputRequest.Version,
                ReceiverId = inputRequest.ReceiverId
            };
        }

    }
}
