using ServiceBus.ApiGateway.Core.Business.Interfaces.KafkaRequest;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class KafkaRequestModel : IKafkaRequestModel
    {
        #region Constructor

        public KafkaRequestModel()
        {
        }

        public KafkaRequestModel(KafkaRequestBody body, string topicName, string serverAddress, string username, string password, string clientId, bool useSchemaRegistry = true)
        {
            Body = body;
            TopicName = topicName;
            ServerAddress = serverAddress;
            Username = username;
            Password = password;
            ClientId = clientId;
            UseSchemaRegistry = useSchemaRegistry;
        }

        #endregion

        public KafkaRequestBody Body { get; set; }
        public string TopicName { get; set; }
        public string ServerAddress { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ClientId { get; set; }
        public bool UseSchemaRegistry { get; set; }
        public ExtraInfo ExtraInfo { get; set; }

        public static KafkaRequestModel Create(KafkaRequestBody body, string topicName, string serverAddress, string username, string password, string clientId, bool useSchemaRegistry = true)
            => new KafkaRequestModel(body, topicName, serverAddress, username, password, clientId, useSchemaRegistry);

        public override string ToString() => $"KafkaReq BootstrapServer:{ServerAddress} - TopicName:{TopicName}";
    }

    public class KafkaRequestBody
    {
        public KafkaRequestBody(Dictionary<string, string> headers, object content, string producerCode, decimal version, string eventUid, string dateTime)
        {
            Headers = headers;
            Content = content;
            ProducerCode = producerCode;
            Version = version;
            EventUid = eventUid;
            DateTime = dateTime;
        }

        public Dictionary<string, string> Headers { get; set; }
        public object Content { get; set; }
        public string ProducerCode { get; set; }
        public decimal Version { get; set; }
        public string EventUid { get; set; }
        public string DateTime { get; set; }

        public static KafkaRequestBody Create(Dictionary<string, string> headers, object content, string producerCode, decimal version, string eventUid, string dateTime)
            => new KafkaRequestBody(headers, content, producerCode, version, eventUid, dateTime);
    }
}
