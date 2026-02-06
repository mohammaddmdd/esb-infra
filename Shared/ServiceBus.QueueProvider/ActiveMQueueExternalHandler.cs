using Apache.NMS;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Serilog.Core;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider
{
    public class ActiveMQueueExternalHandler : IActiveMQExternalHandler
    {
        private readonly ILogger<ActiveMQueueExternalHandler> _logger;
        private readonly IActiveMqExternalCommon _externalActiveMq;
        private readonly IMemoryCache _memoryCache;
        private readonly IActiveMqDynamicHandler _dynamicHandler;
        public ActiveMQueueExternalHandler(ILogger<ActiveMQueueExternalHandler> logger,
                                           IActiveMqExternalCommon externalActiveMq,
                                           IMemoryCache memoryCache,
                                           IActiveMqDynamicHandler dynamicHandler)
        {
            _logger = logger;
            _externalActiveMq = externalActiveMq;
            _memoryCache = memoryCache;
            _dynamicHandler = dynamicHandler;
        }

        public bool SendToQueueSync(IQueueSendExternalMessage model, SmallExternalRequestModel smallModel = null)
        {
            _logger.LogInformation($"Start Send Sync To E Q Wait Res.");
            (ExternalNmsConnection Connection, IExternalNmsFactory nmsFactory) queue = (null, null);
            var watcher = new Stopwatch();
            watcher.Start();
            try
            {
                queue = _externalActiveMq.GetFactory(model, _memoryCache, smallModel);
                SetCorrelationId(model);

                var request = BuildRequestModel(model, queue);
                SetPropertieseForSendSync(model, request, queue.nmsFactory);

                _logger.LogInformation($@"uri: {model.ConnectionName} -- {model.ConnectionUriString} 
                                                 CID: {model.CorrelationId}
                                                 QW: {model.WriteQueue}
                                                 QR: {model.ReadQueue}
                                                 TimeOut: {model.RequestTimeout} ");

                queue.nmsFactory.NmsProducer.Producer.Send(request);
                watcher.Stop();
                _logger.LogInformation($"End Send To E Q Wait Res. totalTime: {watcher.ElapsedMilliseconds}");
                return true;
            }
            catch (ExternalException ex)
            {
                watcher.Stop();
                _logger.LogError(ex, $@"Exception E Q uri: {model.ConnectionUriString} ** Q: {model.WriteQueue}. totalTime: {watcher.ElapsedMilliseconds}. ReqId:{model.RequestId}");
                return false;
            }
            catch (Exception ex)
            {
                DisposeConnection(model, queue.Connection);

                watcher.Stop();
                _logger.LogError(ex, $@"Exception E Q uri: {model.ConnectionUriString} ** Q: {model.WriteQueue}. totalTime: {watcher.ElapsedMilliseconds}. ReqId:{model.RequestId}");
                return false;
            }
        }

        public bool SendToQueueAsync(IQueueSendExternalMessage model)
        {
            _logger.LogInformation($"Start Send Async To E Q.");
            (ExternalNmsConnection Connection, IExternalNmsFactory nmsFactory) queue = (null, null);
            try
            {
                queue = _externalActiveMq.GetFactory(model, _memoryCache);

                SetCorrelationId(model);

                var request = BuildRequestModel(model, queue);

                if (model.RequestTimeout != TimeSpan.Zero && model.EnableTtl)
                    request.NMSTimeToLive = model.RequestTimeout;

                if (model.properties != null && model.properties.Any())
                {
                    foreach (var item in model.properties)
                        switch (item.Item1)
                        {
                            case ActiveMqPropertyType.String:
                                request.Properties.SetString(item.Item2, item.Item3.ToString());
                                break;
                            case ActiveMqPropertyType.Bool:
                                request.Properties.SetBool(item.Item2, Convert.ToBoolean(item.Item3));
                                break;
                            case ActiveMqPropertyType.Int:
                                request.Properties.SetInt(item.Item2, Convert.ToInt32(item.Item3));
                                break;
                            default:
                                break;
                        }
                }

                _logger.LogInformation($@"uri: {model.ConnectionName} -- {model.ConnectionUriString} 
                                                 CID: {model.CorrelationId}
                                                 QW: {model.WriteQueue}
                                                 QR: {model.ReadQueue}
                                                 TimeOut: {model.RequestTimeout} ");

                queue.nmsFactory.NmsProducer.Producer.Send(request);

                _logger.LogInformation($"End Send Sync To E Q.");
                return true;
            }
            catch (ExternalException ex)
            {
                _logger.LogError(ex, $@"Exception E Q uri: {model.ConnectionUriString} * Q: {model.WriteQueue}");
                return false;
            }
            catch (Exception ex)
            {
                DisposeConnection(model, queue.Connection);

                _logger.LogError(ex, $@"Exception E Q uri: {model.ConnectionUriString} * Q: {model.WriteQueue}");
                return false;
            }
        }

        public async Task SendFaileResponse(IQueueSendExternalMessage message, SmallExternalRequestModel smallModel = null)
        {
            message.CorrelationId = message.CorrelationId.Replace("_EsbSyncReq", "");
            string responseBody;

            responseBody = new ResponseMessage
            {
                IsSuccessStatusCode = false,
                HttpStatusCode = (int)HttpStatusCode.ServiceUnavailable
            }.ToSafeJson();


            if (smallModel != null && smallModel.UseDirectCall && ApiGateway.Core.Business.Mediator.ExtensionMethods.GetCorrelationIdFirsPart(smallModel.EnableMultiWorkerProcess) == ApiGateway.Core.Business.Mediator.ExtensionMethods.GetQueueNameByRefNumber(message.CorrelationId))
            {
                var asyncMessageHelper = GetMemoryCache<IAsyncMessageHelper>(message.CorrelationId, _logger, _memoryCache);
                if (asyncMessageHelper != null)
                {
                    _memoryCache.Remove(message.CorrelationId);
                    asyncMessageHelper.Message = _dynamicHandler.GetSession(ApiGateway.Core.Business.Mediator.ExtensionMethods.GetQueueNameByRefNumber(message.CorrelationId)).CreateTextMessage(responseBody);
                    asyncMessageHelper.Trigger.Release();
                }
            }
            else
            {
                IQueueReplyMessage replyModel = new QueueReplyMessage
                {
                    NMSReplyTo = _dynamicHandler.GetDestination(ApiGateway.Core.Business.Mediator.ExtensionMethods.GetQueueNameByRefNumber(message.CorrelationId)),
                    DeliveryMode = MsgDeliveryMode.NonPersistent,
                    NMSCorrelationID = message.CorrelationId,
                    RequestId = message.CorrelationId.SplitString("-").Last(),
                    ReplyMessage = responseBody
                };

                _logger.LogInformation($@"Listen Sync CID:{message.CorrelationId}");

                await _dynamicHandler.ReplyToQueue(replyModel);
            }
        }

        #region PrivateMethods

        private static T GetMemoryCache<T>(string key, ILogger logger, IMemoryCache memCache)
        {
            try
            {
                return memCache.Get<T>(key);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
            }

            return default(T);
        }

        private void DisposeConnection(IQueueSendExternalMessage model, ExternalNmsConnection connection)
        {
            if (connection != null)
                _externalActiveMq.RemoveAndDisposeConnection(model);
        }

        private void SetPropertieseForSendSync(IQueueSendExternalMessage model, IMessage request, IExternalNmsFactory nmsFactory)
        {
            if (model.EnableTtl)
                request.NMSTimeToLive = model.RequestTimeout;

            if (model.SendNmsReplyTo)
                request.NMSReplyTo = model.ReadQueue.ToLowerInvariant() == "temp" ? nmsFactory.NmsConsumer.TemporaryQueue : nmsFactory.NmsConsumer.Destination;

            if (model.properties != null && model.properties.Any())
            {
                foreach (var item in model.properties)
                    switch (item.Item1)
                    {
                        case ActiveMqPropertyType.String:
                            request.Properties.SetString(item.Item2, item.Item3.ToString());
                            break;
                        case ActiveMqPropertyType.Bool:
                            request.Properties.SetBool(item.Item2, Convert.ToBoolean(item.Item3));
                            break;
                        case ActiveMqPropertyType.Int:
                            request.Properties.SetInt(item.Item2, Convert.ToInt32(item.Item3));
                            break;
                        default:
                            break;
                    }
            }
        }

        private IMessage BuildRequestModel(IQueueSendExternalMessage model, (ExternalNmsConnection Connection, IExternalNmsFactory nmsFactory) queue)
        {
            IMessage request;

            switch (model.ReadWriteMode)
            {
                case QueueRequestReadWrite.ByteMessage:
                    {
                        if (!string.IsNullOrEmpty(model.ExtraData) && model.ExtraData.Contains("IsPod"))
                            model.ByteContent = model.ByteContent.ConvertToString().Replace("***###uId***###", model.CorrelationId).ConvertToBytes();

                        request = queue.nmsFactory.NmsProducer.Session.CreateBytesMessage(model.ByteContent);
                        break;
                    }
                case QueueRequestReadWrite.TextMessage:
                    {
                        request = queue.nmsFactory.NmsProducer.Session.CreateTextMessage(model.TextContent);
                        break;
                    }
                case QueueRequestReadWrite.ObjectMessage:
                    {
                        request = queue.nmsFactory.NmsProducer.Session.CreateObjectMessage(model.ObjectContent);
                        break;
                    }
                default:
                    throw new ArgumentOutOfRangeException();
            }

            request.NMSCorrelationID = model.CorrelationId;
            request.NMSPriority = model.Priority;
            request.NMSRedelivered = true;
            request.NMSDeliveryMode = model.DeliveryMode;
            return request;
        }

        private static void SetCorrelationId(IQueueSendExternalMessage model)
        {
            if (!model.IsAsync)
                model.CorrelationId += "_EsbSyncReq";
        }

        #endregion
    }
}
