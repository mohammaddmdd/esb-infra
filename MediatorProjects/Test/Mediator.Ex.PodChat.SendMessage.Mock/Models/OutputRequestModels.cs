using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.PodChat.SendMessage.Mock.Models
{
    public class OutputRequrst
    {
        public static object Create(
            bool isEncMessage,
            string reqId,
            InputRequest inputRequest,
            string encMessage,
            int firstWrapperType,
            string secondWrapperPeerName,
            long secondWrapperQueueTTL,
            int thirdWrapperTokenIssuer,
            int thirdWrapperTypeSendMessage,
            int thirdWrapperMessageType)
        {
            var output = new OutputRequestFirstWrapper
            {
                Type = firstWrapperType,
                Content = new OutputRequestSecondWrapper
                {
                    PeerName = secondWrapperPeerName,
                    Ttl = secondWrapperQueueTTL,
                    Content = new OutputRequestThirdWrapper
                    {
                        Token = inputRequest.BotId,
                        TokenIssuer = thirdWrapperTokenIssuer,
                        Type = thirdWrapperTypeSendMessage,
                        TypeCode = inputRequest.ContactType,
                        UniqueId = reqId,
                        Content = encMessage,
                        ForwardedUniqueIds = inputRequest.ForwardedUniqueIds,
                        ForwardedMessageIds = inputRequest.ForwardedMessageIds,
                        SubjectId = inputRequest.SubjectId,
                        SystemMetadata = isEncMessage ? OutputRequestsyStemMetadata.Set(inputRequest.KeyId).ToSafeJson() : string.Empty,
                        MessageType = thirdWrapperMessageType,                        
                    }.ToSafeJson()
                }.ToSafeJson()
            };
            return output;
        }
    }

    public class OutputRequestFirstWrapper
    {
        [JsonProperty("type")]
        public int Type { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("trackerId")]
        public string TrackerId { get; set; }
    }

    public class OutputRequestSecondWrapper
    {
        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("peerName")]
        public string PeerName { get; set; }

        [JsonProperty("ttl")]
        public long Ttl { get; set; }
    }

    public class OutputRequestThirdWrapper
    {
        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("typeCode")]
        public string TypeCode { get; set; }

        [JsonProperty("tokenIssuer")]
        public int TokenIssuer { get; set; }

        [JsonProperty("type")]
        public int Type { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("messageType")]
        public int MessageType { get; set; }

        [JsonProperty("subjectId")]
        public ulong SubjectId { get; set; }

        [JsonProperty("systemMetadata")]
        public string SystemMetadata { get; set; }

        [JsonProperty("forwardedMessageIds")]
        public string ForwardedMessageIds { get; set; }

        [JsonProperty("forwardedUniqueIds")]
        public string ForwardedUniqueIds { get; set; }
    }

    public class OutputRequestsyStemMetadata
    {
        public string KeyId { get; set; }

        public static OutputRequestsyStemMetadata Set(string keyId)
        {
            if (string.IsNullOrEmpty(keyId)) return null;

            return new OutputRequestsyStemMetadata { KeyId = keyId };
        }
    }
}
