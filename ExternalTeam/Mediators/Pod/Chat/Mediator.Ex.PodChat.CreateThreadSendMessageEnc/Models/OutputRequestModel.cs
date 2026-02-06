using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.PodChat.CreateThreadSendMessageEnc.Models
{
    public class OutputRequrst
    {
        public static object Create(
            string reqId,
            InputRequest inputRequest,            
            string encMessage,            
            int firstWrapperType,
            string secondWrapperPeerName,
            long secondWrapperQueueTTL,  
            string botId,
            int thirdWrapperTokenIssuer,
            int thirdWrapperType,
            string thirdWrapperTypeCode,
            int fourtWrapperType,            
            int fourtWrapperMessageType)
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
                        Token = botId,
                        TokenIssuer = thirdWrapperTokenIssuer,
                        Type = thirdWrapperType,
                        TypeCode = thirdWrapperTypeCode,
                        UniqueId = reqId,
                        Content = new OutputRequestFourthWrapper
                        {
                            Type = fourtWrapperType,
                            Invitees = OutputRequestInvite.Set(inputRequest.Identities, inputRequest.IdentityType),
                            Message = OutputRequestMessage.Set(reqId, fourtWrapperMessageType, encMessage, inputRequest.KeyId)                            
                        }.ToSafeJson()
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
    }

    public class OutputRequestFourthWrapper
    {
        [JsonProperty("type")]
        public int Type { get; set; }

        [JsonProperty("invitees")]
        public List<OutputRequestInvite> Invitees { get; set; }

        [JsonProperty("message")]
        public OutputRequestMessage Message { get; set; }
    }

    public class OutputRequestInvite
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static OutputRequestInvite Set(string invite, int inviteIdType)
        {
            if (string.IsNullOrWhiteSpace(invite))
                return null;

            return new OutputRequestInvite
            {
                Id = invite,
                IdType = inviteIdType
            };
        }

        public static List<OutputRequestInvite> Set(List<string> inviteList, int inviteIdType)
        {
            if (inviteList == null || !inviteList.Any())
                return null;

            return inviteList.Select(s => Set(s, inviteIdType)).ToList();
        }
    }

    public class OutputRequestMessage
    {
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("messageType")]
        public int MessageType { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("systemMetadata")]
        public string SystemMetadata { get; set; }

        [JsonProperty("metadata")]
        public string Metadata { get; set; }

        [JsonProperty("forwardedMessageIds")]
        public string ForwardedMessageIds { get; set; }

        [JsonProperty("forwardedUniqueIds")]
        public string ForwardedUniqueIds { get; set; }


        public static OutputRequestMessage Set(string uniqueId, int messageType, string messageBody, string keyId = null, string metadata = null, string forwardedMessageIds = null, string forwardedUniqueIds = null)
        {            
            return new OutputRequestMessage
            {
                UniqueId=uniqueId,
                MessageType=messageType,
                Text=messageBody,
                SystemMetadata= OutputRequestsyStemMetadata.Set(keyId).ToSafeJson(),
                Metadata=metadata,
                ForwardedMessageIds=forwardedMessageIds,
                ForwardedUniqueIds=forwardedUniqueIds
            };
        }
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
