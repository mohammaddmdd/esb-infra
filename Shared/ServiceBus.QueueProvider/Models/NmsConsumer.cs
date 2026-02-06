using Apache.NMS;
using Apache.NMS.Util;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models.CustomModels;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider.Models
{
    public class NmsConsumer : INmsConsumer
    {
        public ITemporaryQueue TemporaryQueue { get; set; }
        public IDestination Destination { get; set; }
        public ISession Session { get; set; }
        public IMessageConsumer Consumer { get; set; }

        public static INmsConsumer CreateNmsConsumer(IConnection connection, IQueueSendExternalMessage model, IActiveMqDynamicHandler activeMqHandler, ILogger logger, IMemoryCache memCache = null, SmallExternalRequestModel smallModel = null)
        {
            logger.LogInformation($"Create Consumer Start. QR: {model.ReadQueue}");

            ITemporaryQueue temporaryQueue = null;
            IDestination consumerDestination = null;
            IMessageConsumer consumer = null;
            var session = connection.CreateSession(model.AcknowledgementMode);

            if (model.ReadQueue.ToLowerInvariant() == "temp")
            {
                temporaryQueue = session.CreateTemporaryQueue();
                consumer = session.CreateConsumer(temporaryQueue);
            }
            else
            {
                consumerDestination = SessionUtil.GetDestination(session, model.ReadQueue);
                consumer = session.CreateConsumer(consumerDestination);
            }

            consumer.Listener += delegate (IMessage message)
            {
                string RId = smallModel != null && smallModel.UseDirectCall ? "ReqId" : "JobId";

                using (LogContext.Push(new InProcessRequestIdAmqEnricher(RId, message?.NMSCorrelationID?.Split('-').LastOrDefault().Replace("_EsbSyncReq", "_QReq"))))
                {
                    try
                    {
                        logger.LogInformation($"Listen From Q {model.ReadQueue} Cid:{message?.NMSCorrelationID} -- model: {message}");
                        message.Acknowledge();
                        string messageBody = string.Empty;

                        switch (message)
                        {
                            case ITextMessage textMessage:
                                {
                                    messageBody = textMessage?.Text;
                                    logger.LogInformation($"Listen E Q IText From Q {model.ReadQueue} Cid:{message?.NMSCorrelationID} -- Msg:{messageBody} -- model: {message}");
                                    break;
                                }
                            case IObjectMessage objectMessage:
                                {
                                    messageBody = objectMessage?.Body.ToSafeJson();
                                    logger.LogInformation($"Listen E Q IObject From Q {model.ReadQueue} Cid:{message?.NMSCorrelationID} -- Msg:{messageBody} -- model: {message}");
                                    break;
                                }
                            case IBytesMessage byteMessage:
                                {
                                    messageBody = byteMessage?.Content?.ConvertToString();
                                    logger.LogInformation($"Listen E Q IBytes From Q {model.ReadQueue} Cid:{message?.NMSCorrelationID} -- Msg:{messageBody} -- model: {message}");
                                    break;
                                }
                            default:
                                logger.LogInformation($@"Listen E Q From Q {model.ReadQueue} Not Find ReadType Cid:{message?.NMSCorrelationID} -- model: {message}");
                                break;
                        }
                        if (string.IsNullOrEmpty(message?.NMSCorrelationID))
                        {
                            try
                            {
                                var firstWrapper = JsonConvert.DeserializeObject<PodAsyncMessageBasic>(messageBody)?.Content;
                                if (!string.IsNullOrEmpty(firstWrapper))
                                    message.NMSCorrelationID = JsonConvert.DeserializeObject<PodContentWrapper>(firstWrapper)?.UniqueId;
                            }
                            catch (Exception)
                            {
                            }
                        }

                        if (!string.IsNullOrEmpty(message?.NMSCorrelationID) && message.NMSCorrelationID.EndsWith("_EsbSyncReq"))
                        {
                            message.NMSCorrelationID = message.NMSCorrelationID.Replace("_EsbSyncReq", "");

                            string responseBody;

                            if (!string.IsNullOrEmpty(messageBody))
                            {
                                responseBody = new ResponseMessage
                                {
                                    IsSuccessStatusCode = true,
                                    Content = messageBody,
                                    HttpStatusCode = (int)HttpStatusCode.OK
                                }.ToSafeJson();
                            }
                            else
                            {
                                responseBody = new ResponseMessage
                                {
                                    IsSuccessStatusCode = false,
                                    HttpStatusCode = (int)HttpStatusCode.ServiceUnavailable
                                }.ToSafeJson();
                            }

                            if (smallModel != null && smallModel.UseDirectCall && ApiGateway.Core.Business.Mediator.ExtensionMethods.GetCorrelationIdFirsPart(smallModel.EnableMultiWorkerProcess) == ApiGateway.Core.Business.Mediator.ExtensionMethods.GetQueueNameByRefNumber(message.NMSCorrelationID))
                            {
                                var asyncMessageHelper = GetMemoryCache<IAsyncMessageHelper>(message.NMSCorrelationID, logger, memCache);
                                if (asyncMessageHelper != null)
                                {
                                    memCache.Remove(message.NMSCorrelationID);
                                    asyncMessageHelper.Message = session.CreateTextMessage(responseBody);
                                    asyncMessageHelper.Trigger.Release();
                                }
                            }
                            else
                            {
                                IQueueReplyMessage replyModel = new QueueReplyMessage
                                {
                                    NMSReplyTo = GetDestinationReply(activeMqHandler, ApiGateway.Core.Business.Mediator.ExtensionMethods.GetQueueNameByRefNumber(message.NMSCorrelationID)),
                                    DeliveryMode = MsgDeliveryMode.NonPersistent,
                                    NMSCorrelationID = message.NMSCorrelationID,
                                    RequestId = message.NMSCorrelationID.SplitString("-").Last(),
                                    ReplyMessage = responseBody
                                };

                                logger.LogInformation($@"Listen Sync CID:{message.NMSCorrelationID}");

                                Task.Run(() =>
                                {
                                    activeMqHandler.ReplyToQueue(replyModel);

                                }).ConfigureAwait(false);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, $@"Listen Sync From Q {model.ReadQueue} Cid:{message?.NMSCorrelationID} -- ex: {ex.Message} -- model: {message}");
                    }
                }
            };

            var nmsFactory = new NmsConsumer
            {
                Session = session,
                Consumer = consumer,
                Destination = consumerDestination,
                TemporaryQueue = temporaryQueue
            };

            logger.LogInformation($"Create Consumer End. QR: {model.ReadQueue}.");

            return nmsFactory;
        }

        private static IDestination GetDestinationReply(IActiveMqDynamicHandler activeMqHandler, string queueName)
        {
            return activeMqHandler.GetDestination(queueName);
        }

        private static T GetMemoryCache<T>(string key, ILogger logger, IMemoryCache memCache)
        {
            try
            {
                return memCache.Get<T>(key);
            }
            catch (Exception ex)
            {
                logger.LogInformation(ex.Message);
            }

            return default(T);
        }
    }
}
