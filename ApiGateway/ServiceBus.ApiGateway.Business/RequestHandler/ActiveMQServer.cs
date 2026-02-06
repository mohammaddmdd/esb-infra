//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;
//using Apache.NMS;

//using Apache.NMS.Util;
//using ServiceBus.ApiGateway.Core.Business.MessageQueue;
//using IDispatcher = ServiceBus.ApiGateway.Core.Business.MessageQueue.IDispatcher;

//namespace ServiceBus.ApiGateway.Business.RequestHandler
//{
//    public class ActiveMQServer
//    {
//        private string uri, destinationQueue;
//        private readonly ISession _session;
//        private readonly IMessageProducer _replyProducer;
//        private readonly IDispatcher _dispatcher;

//        public ActiveMQServer(string uri, string destinationQueue, IDispatcher dispatcher)
//        {
//            this.uri = uri;
//            this.destinationQueue = destinationQueue;
//            _dispatcher = dispatcher;
//            var connectionFactory = new NMSConnectionFactory(uri);
//            var connection = connectionFactory.CreateConnection();
//            connection.Start();
//            _session = connection.CreateSession(AcknowledgementMode.AutoAcknowledge);
//            var queue = SessionUtil.GetDestination(_session,destinationQueue);
//            _replyProducer = _session.CreateProducer();
//            _replyProducer.DeliveryMode = MsgDeliveryMode.NonPersistent;
//            var consumer = _session.CreateConsumer(queue);
//            consumer.Listener += consumer_Listener;
//        }

//        /// <summary>
//        /// This method is fired upon receipt of a message from the client queue.  It will print the received message to the console and then
//        /// send a response message back to the client.
//        /// </summary>
//        void consumer_Listener(IMessage message)
//        {
//            try
//            {
//                IMessage responseMessage;
//                switch (message)
//                {
//                    case ITextMessage _:
//                        responseMessage = _session.CreateTextMessage($"Answer to message: {((ITextMessage)message).Text}");
//                        break;
//                    case IObjectMessage _:
//                        IObjectMessage requestMessage = _session.CreateObjectMessage(((IObjectMessage)message).Body);
//                        DispatcherMessage dispatcherMessage = (DispatcherMessage)requestMessage.Body;
//                        ResponseMessage response = SendRequestToEndpoint(dispatcherMessage).Result;
//                        responseMessage = _session.CreateObjectMessage(response);
//                        break;
//                    default:
//                        responseMessage = _session.CreateTextMessage($"Unknown Message Type!!!");
//                        break;
//                }

//                responseMessage.NMSCorrelationID = message.NMSCorrelationID;
//                _replyProducer.Send(message.NMSReplyTo, responseMessage);
//            }
//            catch (Exception exception)
//            {
//                switch (exception)
//                {
//                    case Apache.NMS.InvalidDestinationException _:
//                        break;
//                    default:
//                        break;
//                }
//            }
//        }


//        private async Task<ResponseMessage> SendRequestToEndpoint(DispatcherMessage dispatcherMessage)
//        {
//            var responseMessage = await _dispatcher.SendRequestToEndpointAsync(dispatcherMessage);
//            return responseMessage;
//        }
//    }
//}
