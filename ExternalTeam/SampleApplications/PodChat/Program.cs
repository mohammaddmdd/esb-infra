using Newtonsoft.Json;
using POD_Async.Base;
using POD_Async.Model;
using POD_Chat;
using POD_Chat.Base;
using POD_Chat.Base.Enum;
using POD_Chat.Model.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PodChat
{
    public class Program
    {
        static void Main(string[] args)
        {


            var firstWrapper = new OutputRequestFirstWrapper
            {
                Type = 1,
                TrackerId = "firstWrapperTrackerId",
                Content = JsonConvert.SerializeObject(new OutputRequestSecondWrapper
                {
                    PeerName = "chat-server",
                    Ttl = 600000,
                    Content = JsonConvert.SerializeObject(new OutputRequestThirdWrapper
                    {
                        Token = "2dbe1738ab844e01bf9558526777b8b0",
                        TokenIssuer = 1,
                        Type = 1,
                        TypeCode = "default",
                        UniqueId = "469da17c-b279-498e-903f-3683407c7f93",
                        Content = JsonConvert.SerializeObject(new OutputRequestFourthWrapper
                        {
                            Type = 0,
                            Invitees = new List<Invite>
                            {
                                new Invite{Id="09127235099",IdType=3 }
                            },
                            Message = new Message
                            {
                                Text = "test",
                                UniqueId = "1331",
                                MessageType = 3
                            }
                        })
                    })
                })
            };

            var a = JsonConvert.SerializeObject(firstWrapper);

            var asyncConfig = AsyncConfig.ConcreteBuilder
                    .SetQueueUrl(new List<QueueUrl>
                                  {
                                           QueueUrl.ConcreteBuilder.SetIp("localhost").SetPort(12810).Build()
                                  })
                             .SetQueueUsername("root")
                             .SetQueuePassword("royLhAvLRdG1lObqPcprODFwm")
                             .SetQueueReceive("queue-out-PodNotifChat")
                             .SetQueueSend("queue-in-PodNotifChat")
                             .SetQueueConnectionTimeout(20000)
                             .SetServerName("chat-server")
                             .SetFileServer("https://core.pod.ir")
                             .SetPlatformHost("https://sandbox.pod.ir:8043/srv/basic-platform")
                             .SetSsoHost("https://accounts.pod.ir")
                             .Build();

            var chatConfig = new ChatConfig(asyncConfig, "2dbe1738ab844e01bf9558526777b8b0");

            var serviceLocator = new ServiceLocator(chatConfig);


            var createThreadRequest = CreateThreadRequest.ConcreteBuilder
                .SetType(ThreadType.NORMAL)
                .SetInvitees(new List<InviteVo>()
                {
                        InviteVo.ConcreteBuilder.SetId("09127235099").SetIdType(InviteType.TO_BE_USER_CELLPHONE_NUMBER).Build()
                })
                .SetTypeCode("typeeeeeeeee")
                //.SetUniqueId("UniqueId")                                
                //.SetTitle("{Put your Title}")
                //.SetUniqueName("{Put your UniqueName}")
                //.SetDescription("{Put your Description}")
                //.SetImage("{Put your Image}")
                //.SetMetadata("Put your Metadata")                   
                //.SetTypeCode("default")
                .Build();

            var a1 = InviteType.TO_BE_USER_SSO_ID;
            var a2 = InviteType.TO_BE_USER_CONTACT_ID;
            var a3 = InviteType.TO_BE_USER_CELLPHONE_NUMBER;
            var a4 = InviteType.TO_BE_USER_USERNAME;
            var a5 = InviteType.TO_BE_USER_ID;
            var a6 = InviteType.TO_BE_CORE_USER_ID;
            
            var uniqueId = ServiceLocator.ChatService.CreateThread(createThreadRequest);


            //var sendTextMessageRequest = SendTextMessageRequest.ConcreteBuilder
            //    .SetTextMessage("test")
            //    .SetThreadId(10000)
            //    .SetMessageType(MessageType.TEXT)
            //    //.SetSystemMetadata("{Put your SystemMetadata}")
            //   .SetMetadata("{Put your Metadata}")
            //    //.SetTypeCode("default")
            //    .Build();

            //var uniqueId1 = ServiceLocator.ChatService.SendTextMessage(sendTextMessageRequest);

            var createThreadMessageInput = CreateThreadMessageInput.
                ConcreteBuilder.SetText("test").
                SetMessageType(MessageType.TEXT).
                SetSystemMetadata("SetSystemMetadata").
                Build();


            CreateThreadWithMessageRequest CreateThreadWithMessageRequest = CreateThreadWithMessageRequest.ConcreteBuilder
                .SetCreateThreadInput(createThreadRequest)
                .SetMessageInput(createThreadMessageInput)
                .Build();

            var uniqueId2 = ServiceLocator.ChatService.CreateThreadWithMessage(CreateThreadWithMessageRequest);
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
        public List<Invite> Invitees { get; set; }

        [JsonProperty("message")]
        public Message Message { get; set; }       
    }

    public class Invite
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        public static Invite Set(string invite, int inviteIdType)
        {
            if (string.IsNullOrWhiteSpace(invite))
                return null;

            return new Invite
            {
                Id = invite,
                IdType = inviteIdType
            };
        }

        public static List<Invite> Set(List<string> inviteList, int inviteIdType)
        {
            if (inviteList == null || !inviteList.Any())
                return null;

            return inviteList.Select(s => Set(s, inviteIdType)).ToList();
        }
    }

    public class Message
    {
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

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("messageType")]
        public int MessageType { get; set; }

        public static Message Set()
        {
            return new Message
            {
            };
        }
    }
}


