using Apache.NMS;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace ServiceBus.QueueProvider.Exceptions
{
    [Serializable]
    public class RecoveryTimeExceededException : NMSException
    {
        public RecoveryTimeExceededException()
        {
        }

        public RecoveryTimeExceededException(string message)
            : base(message)
        {
        }

        public RecoveryTimeExceededException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        protected RecoveryTimeExceededException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
