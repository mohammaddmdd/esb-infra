using System;
using System.Collections.Generic;
using System.Threading;
using Apache.NMS;
using Apache.NMS.Util;

namespace ServiceBus.ApiGateway.Business.RequestHandler
{
    public class ActiveMQClient
    {
        private readonly string _uri;
        private readonly IMessageProducer _producer;
        private readonly Dictionary<string, AsyncMessageHelper> _responseBuffer;
        private readonly ITemporaryQueue _temporaryQueue;
        private readonly ISession _session;
        private readonly IConnection _connection;

        public ActiveMQClient(string uri, string destinationQueue)
        {
            _uri = uri;
            _responseBuffer = new Dictionary<string, AsyncMessageHelper>();
            var connectionFactory = new NMSConnectionFactory(_uri);
            try
            {
                _connection = connectionFactory.CreateConnection();
                _connection.Start();
                _session = _connection.CreateSession(AcknowledgementMode.AutoAcknowledge);
                var queue = SessionUtil.GetDestination(_session, destinationQueue);
                _producer = _session.CreateProducer(queue);
                _producer.DeliveryMode = MsgDeliveryMode.NonPersistent;
                _temporaryQueue = _session.CreateTemporaryQueue();
                var responseConsumer = _session.CreateConsumer(_temporaryQueue);
                responseConsumer.Listener += responseConsumer_Listener;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        public void Stop()
        {
            try
            {
                _connection.Dispose();
            }
            catch (Exception)
            {
            }
        }

        public IMessage SendMessage(IMessage message, int timeout = 100000)
        {
            var correlationID = Guid.NewGuid().ToString();
            message.NMSCorrelationID = correlationID;
            message.NMSReplyTo = _temporaryQueue;
            using (var asyncMessageHelper = new AsyncMessageHelper())
            {
                lock (_responseBuffer)
                    _responseBuffer[correlationID] = asyncMessageHelper;
                _producer.Send(message);
                asyncMessageHelper.Trigger.WaitOne(timeout, true);
                IMessage responseMessage;
                try
                {
                    if (asyncMessageHelper.Message == null)
                        throw new TimeoutException("Timed out while waiting for a response.");
                    responseMessage = asyncMessageHelper.Message;
                }
                finally
                {
                    lock (_responseBuffer)
                        _responseBuffer.Remove(correlationID);
                }
                return responseMessage;
            }
        }

        public ITextMessage CreateTextMessage(string text = null)
        {
            return text == null
                ? _session.CreateTextMessage()
                : _session.CreateTextMessage(text);
        }
        public IObjectMessage CreateObjectMessage(object message = null)
        {
            return message == null ? _session.CreateObjectMessage(null) : _session.CreateObjectMessage(message);
        }

        #region Event Handlers

        void responseConsumer_Listener(IMessage message)
        {
            AsyncMessageHelper asyncMessageHelper;
            lock (_responseBuffer)
            {
                if (!_responseBuffer.TryGetValue(message.NMSCorrelationID, out asyncMessageHelper))
                    return;
            }

            asyncMessageHelper.Message = message;
            asyncMessageHelper.Trigger.Set();
        }

        #endregion

        #region Nested Classes

        private class AsyncMessageHelper : IDisposable
        {
            public IMessage Message { get; set; }
            public AutoResetEvent Trigger { get; private set; }

            public AsyncMessageHelper()
            {
                Trigger = new AutoResetEvent(false);
            }

            #region IDisposable Members

            public void Dispose()
            {
                Trigger.Dispose();
                Message = null;
            }

            #endregion
        }

        #endregion
    }
}
