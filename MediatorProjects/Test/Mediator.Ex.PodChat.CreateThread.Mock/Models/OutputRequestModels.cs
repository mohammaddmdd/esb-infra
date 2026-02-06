using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.PodChat.CreateThread.Mock.Models
{
    public class OutputRequrst
    {
        public static object Create(            
            InputRequest inputRequest,           
            int firstWrapperType,
            string secondWrapperPeerName,
            long secondWrapperQueueTTL,            
            int thirdWrapperTokenIssuer,
            int thirdWrapperTypeCreateThread,            
            int fourtWrapperType)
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
                        Type = thirdWrapperTypeCreateThread,
                        TypeCode = inputRequest.ContactType,
                        UniqueId = $@"***###uId***###",
                        Content = new OutputRequestFourthWrapper
                        {
                            Type = fourtWrapperType,
                            Invitees = OutputRequestInvite.Set(inputRequest.Identities, inputRequest.IdentityType),                            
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
}
