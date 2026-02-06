using Apache.NMS;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace ServiceBus.QueueProvider.Exceptions
{
    [Serializable]
    public class SharedConnectionNotInitializedException : NMSException
    {
        public SharedConnectionNotInitializedException()
        {
        }
        public SharedConnectionNotInitializedException(string message) : base(message)
        {
        }
        public SharedConnectionNotInitializedException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
        protected SharedConnectionNotInitializedException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
