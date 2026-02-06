using ServiceBus.ApiGateway.Core.Business.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class IBMQueue
    {
        public IBMQueue()
        {
            if (string.IsNullOrEmpty(Id))
                Id = Guid.NewGuid().ToString();

            IBMMQueueNodes = new List<IBMQueueNode>();
        }

        public string Id { get; set; }
        public bool Enabled { get; set; }
        public string CorrellationName { get; set; }
        public IBMAcknowledgeMode AcknowledgementMode { get; set; } = IBMAcknowledgeMode.ClientAcknowledge;
        public int ConcurrentConsumerCount { get; set; }
        public int MaxIncomingRequestCount { get; set; }
        public int MaxIncomingRequestCheckingInterval { get; set; }
        public bool IsBatch { get; set; }
        public int MaxCount { get; set; }
        public int MaxTime { get; set; }
        public AcknowledgementStrategy AcknowledgementStrategy { get; set; } = AcknowledgementStrategy.After;
        public DateTime LastModifiedDate { get; set; }
        public virtual List<IBMQueueNode> IBMMQueueNodes { get; set; }

        public string DefaultMethod { get; set; }
        public string DefaultRoute { get; set; }
        public string DefaultAcceptVersion { get; set; }
        public string DefaultContentType { get; set; }

        public bool EnableCheckingDuplicateMsg { get; set; }
        public int DuplicateMsgCheckingInterval { get; set; }

        #region InQueue

        public string InEndPointAddress { get; set; }
        public string InBondQueueName { get; set; }
        public IBMTransportProperty InTransportProperty { get; set; } = IBMTransportProperty.TRANSPORT_MQSERIES;
        public int InClientReconnectTimeout { get; set; } = 1800; // defult
        public IBMAsyncExceptions InAsyncExceptions { get; set; } = IBMAsyncExceptions.ASYNC_EXCEPTIONS_ALL;
        public int InMaxReconnectionRetryCount { get; set; } = 5;
        public bool InClientReconnect { get; set; } = true;
        public string InCipherSuite { get; set; }
        public string InKeyRepository { get; set; }
        public IBMBindingOptions In_CONNECT_OPTIONS_PROPERTY { get; set; } = IBMBindingOptions.MQCNO_STANDARD_BINDING;
        public IBMDeliveryMode In_MQIA_DEF_PERSISTENCE { get; set; } = IBMDeliveryMode.Persistent;
        public IBM_MQIA_Q_Type In_MQIA_Q_Type { get; set; } = IBM_MQIA_Q_Type.MQQT_LOCAL;

        [NotMapped]
        public string InUserName { get; set; }

        [NotMapped]
        public string InPassword { get; set; }

        [NotMapped]
        public string InQueueManager { get; set; }

        [NotMapped]
        public string InChannel { get; set; }

        //public string InCCDT { get; set; }
        //public string InFILEPREFIX { get; set; }
        //public bool InTransactioned { get; set; }
        //public bool InIsManaged { get; set; } = true;

        #endregion
        #region OutQueu

        public string OutEndPointAddress { get; set; }
        public string OutBondQueueName { get; set; }
        public string OutCipherSuite { get; set; }
        public string OutKeyRepository { get; set; }
        public int OutClientReconnectTimeout { get; set; } = 1800; // defult
        public IBMTransportProperty OutTransportProperty { get; set; } = IBMTransportProperty.TRANSPORT_MQSERIES;
        public IBMAsyncExceptions OutAsyncExceptions { get; set; } = IBMAsyncExceptions.ASYNC_EXCEPTIONS_ALL;
        public int OutMaxReconnectionRetryCount { get; set; } = 5;
        public bool OutClientReconnect { get; set; } = true;
        public IBMBindingOptions Out_CONNECT_OPTIONS_PROPERTY { get; set; } = IBMBindingOptions.MQCNO_STANDARD_BINDING;
        public IBMDeliveryMode Out_MQIA_DEF_PERSISTENCE { get; set; } = IBMDeliveryMode.Persistent;
        public IBM_MQIA_Q_Type Out_MQIA_Q_Type { get; set; } = IBM_MQIA_Q_Type.MQQT_LOCAL;

        [NotMapped]
        public string OutUserName { get; set; }

        [NotMapped]
        public string OutPassword { get; set; }

        [NotMapped]
        public string OutQueueManager { get; set; }

        [NotMapped]
        public string OutChannel { get; set; }

        //public string OutCCDT { get; set; }
        //public string OutFILEPREFIX { get; set; }
        //public bool OutTransactioned { get; set; }
        //public bool OutIsManaged { get; set; } = true;
        #endregion

    }

    public class IBMQueueNode
    {
        public string IBMQueueId { get; set; }
        public int NodeId { get; set; }
        public IBMQueue IBMMQueue { get; set; }
        public Node Node { get; set; }
    }
}
