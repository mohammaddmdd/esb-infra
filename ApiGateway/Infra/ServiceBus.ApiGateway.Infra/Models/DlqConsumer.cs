using Apache.NMS;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.QueueProvider.Interfaces;
using System;

namespace ServiceBus.ApiGateway.Infra.Models
{
    public class DlqConsumer
    {
        public static void Create(IActiveMqDynamicHandler activeMqDynamicHandler, ILogger logger)
        {
            activeMqDynamicHandler.CreateConsumer(Constants.DLQ, delegate (IMessage message)
            {
                try
                {
                    ITextMessage textMessage = message as ITextMessage;
                    Apache.NMS.ActiveMQ.Commands.Message amqMessage = message as Apache.NMS.ActiveMQ.Commands.Message;
                    var amqConn = (Apache.NMS.ActiveMQ.Commands.ActiveMQMessage)message;

                    logger.LogWarning($@"DlqConsumer.
                                                Path: {amqConn.Connection.BrokerUri.Authority}
                                                   Q: {amqMessage.OriginalDestination.PhysicalName}
                                                 Msg: {textMessage.Text}
                                               Props: {JsonConvert.SerializeObject(message.Properties)}
                                                 CId: {message.NMSCorrelationID}");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $"{Constants.DLQ} Exception occured");
                }
                finally
                {
                    message.Acknowledge();
                }
            });
        }
    }
}
