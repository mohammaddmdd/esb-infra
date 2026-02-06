using System;
using System.Collections.Generic;
using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ExternalQueueRequestModel : IQueueSendExternalMessage
    {
        #region Constructor

        public ExternalQueueRequestModel()
        {
        }

        public ExternalQueueRequestModel(string requestId, string connectionName, string connectionUriString,
            object content, string writeQueue, string readQueue, bool isAsync, TimeSpan requestTimeout,
            bool consumerListenerIsActive = false, QueueRequestReadWrite readWriteMode = QueueRequestReadWrite.TextMessage,
            AcknowledgementMode acknowledgementMode = AcknowledgementMode.AutoAcknowledge,
            string username = "admin", string password = "admin", string extraData = null,
            MsgPriority priority = MsgPriority.VeryHigh, bool sendNmsReplyTo = false, int consumerConcurrentCount = 1, bool enableTtl = true,
            MsgDeliveryMode deliveryMode = MsgDeliveryMode.NonPersistent)
        {
            switch (readWriteMode)
            {
                case QueueRequestReadWrite.ByteMessage:
                    {
                        ByteContent = content as byte[];
                        Content = ByteContent.ConvertToString();
                        break;
                    }
                case QueueRequestReadWrite.TextMessage:
                    {
                        TextContent = content as string;
                        Content = TextContent;
                        break;
                    }
                case QueueRequestReadWrite.ObjectMessage:
                    {
                        ObjectContent = content;
                        Content = ObjectContent.ToSafeJson();
                        break;
                    }
                default:
                    throw new ArgumentOutOfRangeException(nameof(readWriteMode), readWriteMode, null);
            }

            Fill(requestId, connectionName, connectionUriString, writeQueue, readQueue, isAsync, requestTimeout, consumerListenerIsActive, readWriteMode, acknowledgementMode, username, password, extraData, priority, sendNmsReplyTo, consumerConcurrentCount, enableTtl, deliveryMode);
        }

        #endregion

        public string Content { get; set; }
        public string CorrelationId { get; set; }
        private string _connectionName;
        public string ConnectionName
        {
            get { return _connectionName + ReadQueue + WriteQueue; }
            set { _connectionName = value; }
        }
        public string ConnectionUriString { get; set; }
        public string WriteQueue { get; set; }
        public string ReadQueue { get; set; }// set value to temp for ITemporaryQueue
        public string TextContent { get; set; }
        public byte[] ByteContent { get; set; }
        public object ObjectContent { get; set; }
        public bool IsAsync { get; set; }
        public TimeSpan RequestTimeout { get; set; }
        public string ExtraData { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public MsgPriority Priority { get; set; }
        public string RequestId { get; set; }
        public bool ConsumerListenerIsActive { get; set; }
        public QueueRequestReadWrite ReadWriteMode { get; set; }
        public AcknowledgementMode AcknowledgementMode { get; set; }
        public List<Tuple<ActiveMqPropertyType, string, object>> properties { get; set; }
        public bool SendNmsReplyTo { get; set; }
        public int ConsumerConcurrentCount { get; set; }
        public ExtraInfo ExtraInfo { get; set; }
        public bool EnableTtl { get; set; }
        public MsgDeliveryMode DeliveryMode { get; set; }

        public static ExternalQueueRequestModel Create(string requestId, string connectionName, string connectionUriString, object content,
            string writeQueue, string readQueue = null, bool isAsync = true, TimeSpan? requestTimeout = null, bool consumerListenerIsActive = false,
            QueueRequestReadWrite readWriteMode = QueueRequestReadWrite.TextMessage, AcknowledgementMode acknowledgementMode = AcknowledgementMode.AutoAcknowledge,
            string username = "admin", string password = "admin", string extraData = null, MsgPriority priority = MsgPriority.VeryHigh, bool sendNmsReplyTo = false, int consumerConcurrentCount = 1,
            bool enableTtl = true, MsgDeliveryMode deliveryMode=MsgDeliveryMode.NonPersistent)
        {
            return new ExternalQueueRequestModel(
                requestId,
                connectionName,
                connectionUriString,
                content,
                writeQueue,
                readQueue,
                isAsync,
                requestTimeout ?? TimeSpan.Zero,
                consumerListenerIsActive,
                readWriteMode,
                acknowledgementMode,
                username,
                password,
                extraData,
                priority,
                sendNmsReplyTo,
                consumerConcurrentCount,
                enableTtl,
                deliveryMode);
        }

        private void Fill(string requestId, string connectionName, string connectionUriString, string writeQueue, string readQueue, bool isAsync, TimeSpan requestTimeout, bool consumerListenerIsActive = false, QueueRequestReadWrite readWriteMode = QueueRequestReadWrite.TextMessage, AcknowledgementMode acknowledgementMode = AcknowledgementMode.AutoAcknowledge, string username = "admin", string password = "admin", string extraData = null, MsgPriority priority = MsgPriority.VeryHigh, bool sendReplyTo = false, int consumerConcurrentCount = 1, bool enableTtl = true, MsgDeliveryMode deliveryMode = MsgDeliveryMode.NonPersistent)
        {
            RequestId = requestId;
            ConnectionUriString = connectionUriString.TrimEnd('/').ToLowerInvariant();
            WriteQueue = writeQueue;
            ReadQueue = readQueue;
            IsAsync = isAsync;
            Priority = priority;
            UserName = username;
            Password = password;
            RequestTimeout = requestTimeout;
            ExtraData = extraData;
            ConsumerListenerIsActive = consumerListenerIsActive;
            AcknowledgementMode = acknowledgementMode;
            ReadWriteMode = readWriteMode;
            SendNmsReplyTo = sendReplyTo;
            ConsumerConcurrentCount = consumerConcurrentCount;
            if (string.IsNullOrEmpty(connectionName))
            {
                var commaIndex = ConnectionUriString.IndexOf(",", StringComparison.CurrentCultureIgnoreCase);
                var tcpIndex = ConnectionUriString.IndexOf("tcp", StringComparison.CurrentCultureIgnoreCase);
                ConnectionName = ConnectionUriString.Substring(tcpIndex, commaIndex > 0 ? commaIndex - tcpIndex : ConnectionUriString.Length - tcpIndex);
            }
            else
                ConnectionName = connectionName;

            EnableTtl = enableTtl;
            DeliveryMode= deliveryMode;
        }

        public override string ToString()
        {
            return $"QueueReq WriteQueue:{WriteQueue} - ReadQueue:{ReadQueue} - IsAsync:{IsAsync}{(!string.IsNullOrEmpty(ExtraData) ? $" - ExtraData:{ExtraData}" : "")}";
        }
    }
}
