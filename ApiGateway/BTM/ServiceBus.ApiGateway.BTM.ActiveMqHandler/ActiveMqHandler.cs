using Apache.NMS;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler
{

    public class ActiveMqHandler : IActiveMqHandler
    {
        #region properties & constructors
        private readonly ILogger<ActiveMqHandler> _logger;
        private readonly QueueConfiguration _queueConfig;
        //private readonly IActiveMQInternalHandler _activeMqInternalHandler;
        private readonly IActiveMqDynamicHandler _activeMqDynamicHandler;

        public ActiveMqHandler(ILogger<ActiveMqHandler> logger, QueueConfiguration queueConfig,
            IActiveMqDynamicHandler activeMqDynamicHandler)//IActiveMQInternalHandler activeMqInternalHandler,
        {
            _logger = logger;
            _queueConfig = queueConfig;
            _activeMqDynamicHandler = activeMqDynamicHandler;
            //_activeMqInternalHandler = activeMqInternalHandler;
        }
        #endregion

        public async Task<ResponseMessage> SendingToQueueWaitForResponse(IQueueSendProxyMessage model)
        {
            using var activity = ObservabilityHelper.AddToTrace("Sending To queue SyncHttpReq", ActivityKind.Producer, ActivityPriority.Medium);

            _logger.LogInformation($"start Sending To Q SyncHttpReq. reqId: {model.QueueMessage.RequestId}");

            ResponseMessage responseMessage;
            var queueResponse = new QueueProvider.Models.QueueResponse();

            try
            {
                var createDateTime = model.QueueMessage.CreateDateTime == DateTime.MinValue ? DateTime.Now : model.QueueMessage.CreateDateTime;

                queueResponse = await _activeMqDynamicHandler.SendSync(new QueueMessage
                {
                    ClientId = model.QueueMessage.ClientId,
                    CoRelationId = model.QueueMessage.RequestId,
                    CreateDateTime = createDateTime,
                    DataKind = model.QueueMessage.DataKind,
                    DataKindName = model.QueueMessage.DataKindName,
                    ExtraData = model.QueueMessage.ExtraData,
                    MessageBody = model.QueueMessage.MessageBody,
                    MsgPriority = model.Priority,
                    QueueName = model.QueueName.QueueName,
                    TimeOut = model.TimeOut,
                    TimeToLive = model.TimeToLive,
                    RequestId = model.QueueMessage.RequestId,

                    Properties = new List<ActiveMqProperty>()
                    {
                         new ActiveMqProperty(){Name= "BtsCall", Value= model.QueueMessage.BtsCall , Type = ActiveMqPropertyType.Bool},
                         new ActiveMqProperty(){Name= "WaitForResponse", Value= true , Type = ActiveMqPropertyType.Bool},
                         new ActiveMqProperty(){Name= "RequestId", Value= model.QueueMessage.RequestId , Type = ActiveMqPropertyType.String},
                         new ActiveMqProperty(){Name= "ClientId", Value= model.QueueMessage.ClientId , Type = ActiveMqPropertyType.Int},
                         new ActiveMqProperty(){Name= "DataKind", Value= model.QueueMessage.DataKindName , Type = ActiveMqPropertyType.String},
                         new ActiveMqProperty(){Name= "ExtraData", Value= model.QueueMessage.ExtraData , Type = ActiveMqPropertyType.String},
                         new ActiveMqProperty(){Name= "CreateDateTime", Value= createDateTime.ToString("MM/dd/yyyy HH:mm:ss.fff"), Type = ActiveMqPropertyType.String },
                    }

                },Core.Infra.Log.LogState.Debug);
                responseMessage = !string.IsNullOrWhiteSpace(queueResponse.Response) ?
                                    queueResponse.Response.JsonDeserialize<ResponseMessage>()
                                    : new ResponseMessage
                                    {
                                        IsSuccessStatusCode = false,
                                        HttpStatusCode = (int)HttpStatusCode.RequestTimeout
                                    };

                responseMessage.EsbResponseTime = queueResponse.ResponseTime;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Except Sending To Q SyncHttpReq. reqId: {model.QueueMessage.RequestId}");

                responseMessage = new ResponseMessage
                {
                    IsSuccessStatusCode = false,
                    HttpStatusCode = (int)HttpStatusCode.InternalServerError,
                    EsbResponseTime = queueResponse.ResponseTime
                };
            }

            _logger.LogInformation($"End Sending To Q SyncHttpReqwith reqId: {model.QueueMessage.RequestId}");

            return responseMessage;

        }

        public async Task<bool> SendToQueue(BatchTransaction batchTransaction, QueueExecutorZone queueName)
        {
			var queueResult = false;
            using (LogContext.PushProperty("JobId", $"{batchTransaction.RequestId}"))
            {
                try
                {
                    queueResult = await _activeMqDynamicHandler.SendAsync(new QueueMessage
                    {
                        ClientId = batchTransaction.ClientId,
                        CreateDateTime = DateTime.Now,
                        MessageBody = batchTransaction.ToSafeJson(),
                        QueueName = queueName.QueueName,
                        RequestId = batchTransaction.RequestId,
                        MsgPriority = MsgPriority.Normal,
                        //todo: request.NMSRedelivered = true;//it was in retry - not in send to pool
                        //CoRelationId = string.IsNullOrWhiteSpace(batchTransaction.NMSCorrelationID) ? 
                        //                $"{Guid.NewGuid().ToString().Replace("-", "")}-{batchTransaction.RequestId}" 
                        //                : batchTransaction.NMSCorrelationID,
                        Properties = new List<ActiveMqProperty>()
                            {
                                new ActiveMqProperty(){Name= "WaitForResponse", Value= false , Type = ActiveMqPropertyType.Bool},
                                new ActiveMqProperty(){Name= "RequestId", Value= batchTransaction.RequestId , Type = ActiveMqPropertyType.String},
                                new ActiveMqProperty(){Name= "ClientId", Value= batchTransaction.ClientId , Type = ActiveMqPropertyType.Int},
                                new ActiveMqProperty(){Name= "Zone", Value= batchTransaction.Zone , Type = ActiveMqPropertyType.Int},
                                new ActiveMqProperty(){Name= "RetryCount", Value= batchTransaction.RetryCount , Type = ActiveMqPropertyType.Int},
                                new ActiveMqProperty(){Name= "AMQ_SCHEDULED_DELAY", Value= batchTransaction.Delay , Type = ActiveMqPropertyType.Long},
                            }
                    });
                    return queueResult;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Exception SendToQueue : {queueName} - reqId : {batchTransaction.RequestId} - Msg: {ex.Message}");
                }
            }
            return queueResult;
        }

        public async Task<bool> SendToQueue(SmallQueueMessage message)
        {
			var queueResult = false;
            try
            {
                var createDateTime = DateTime.Now;
                queueResult = await _activeMqDynamicHandler.SendAsync(new QueueMessage
                {
                    ClientId = message.ClientId,
                    CoRelationId = string.IsNullOrWhiteSpace(message.CoRelationId) ? $"{Guid.NewGuid().ToString().Replace("-", "")}-{message.RequestId}" : message.CoRelationId,
                    CreateDateTime = createDateTime,
                    MessageBody = message.MessageBody,
                    MsgPriority = message.MsgPriority,
                    QueueName = message.QueueName.ToString(),
                    TimeOut = message.TimeOut,
                    TimeToLive = message.TimeToLive,
                    RequestId = message.RequestId,
                    ExtraData = message.ExtraData,
                    DataKind = message.DataKind,
                    DataKindName = message.DataKindName,
                    Properties = new List<ActiveMqProperty>()
                    {
                        new ActiveMqProperty(){Name= "WaitForResponse", Value= false , Type = ActiveMqPropertyType.Bool},
                        new ActiveMqProperty(){Name= "RequestId", Value= message.RequestId , Type = ActiveMqPropertyType.String},
                        new ActiveMqProperty(){Name= "ClientId", Value= message.ClientId , Type = ActiveMqPropertyType.Int},
                        new ActiveMqProperty(){Name= "RetryCount", Value= message.RetryCount , Type = ActiveMqPropertyType.Int},
                        new ActiveMqProperty(){Name= "DataKind", Value= message.DataKindName , Type = ActiveMqPropertyType.String},
                        new ActiveMqProperty(){Name= "ExtraData", Value= message.ExtraData , Type = ActiveMqPropertyType.String},
                        new ActiveMqProperty(){Name= "CreateDateTime", Value= createDateTime.ToString("MM/dd/yyyy HH:mm:ss.fff"), Type = ActiveMqPropertyType.String },
                    }
                });
                return queueResult;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"RId: {message.RequestId} - Exception SendingToQ. Msg: {ex.Message}");
            }
            return queueResult;
        }

        public async Task<bool> ReplyResponseToQueue(QueueResponse responseModel)
        {
			//if (!_dynamicHandler.MessageDestinations.TryGetValue(queueName, out var destination))
			//    return _dynamicHandler.CreateDestination(queueName);

			//return destination;

			_logger.LogInformation($@"Start Call Reply Res To Q");
            try
            {
                var model = new QueueReplyMessage
                {
                    //DeliveryMode = responseModel.DeliveryMode,
                    ReplyMessage = responseModel.Responsebody,
                    RequestId = responseModel.RequestId,
                    NMSCorrelationID = responseModel.NMSCorrelationID,
                    NMSReplyTo = GetDestinationReply(GetQueueNameByRefNumber(responseModel.NMSCorrelationID)),
                    //RepolyToName = responseModel.ReplyToName
                };

				return await _activeMqDynamicHandler.ReplyToQueue(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $@"ReplyResponseToQ");
                throw;
            }
        }

        private string GetQueueNameByRefNumber(string coRelationId)
        {
            return coRelationId.SplitString(":").FirstOrDefault();

        }

        public IDestination GetDestinationReply(string queueName)
        {
            if (!_activeMqDynamicHandler.MessageDestinations.TryGetValue(queueName, out var destination))
            {
                return _activeMqDynamicHandler.CreateDestination(queueName);
            }

            return destination;
        }

        public IQueueSendProxyMessage CreateActiveMqProxyMessage(string reqId, QueueExecutorZone queueName, string model)
        {
            var message = new ActiveMqProxyMessage
            {
                RequestId = string.IsNullOrEmpty(reqId) ? Guid.NewGuid().ToString().Replace("-", "") : reqId,
                MessageBody = model,
                DataKind = (int)ProxyReqKind.HttpRequest,
                DataKindName = ProxyReqKind.HttpRequest.ToString()
            };
            queueName.QueueName = queueName.QueueName.AppendAppVersion();
            return ActiveMqSendProxyMessage.Create(message, queueName, TimeSpan.FromMilliseconds(_queueConfig.TimeToLiveMilliSec));
        }

        //public async Task<bool> RetrySendingToQueue(ITextMessage message, ActiveMqQueueName queueName, string reqId = "", long delay = 0)
        //{
        //    var queueResult = false;
        //    using (LogContext.PushProperty("JobId", $"{reqId}"))
        //    {
        //        try
        //        {
        //            queueResult = await _activeMqInternalHandler.RetrySendToQueue(message, queueName, reqId, delay);
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(ex,$"Exception SendingToQ Msg: {ex.Message}");
        //        }
        //    }
        //    return queueResult;
        //}
        //public async Task<bool> SendToQueue(string message, ActiveMqQueueName queueName, string requestId, int retryCount = 0)
        //{
        //    var queueResult = false;
        //    using (LogContext.PushProperty("JobId", $"reqId : {requestId}"))
        //    {
        //        try
        //        {
        //            queueResult = await _activeMqInternalHandler.SendToQueue(message, queueName, requestId, retryCount);
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogError(ex, $"Exception SendToQueue : {queueName} - reqId : {requestId} - Msg: {ex.Message}");
        //        }
        //    }
        //    return queueResult;
        //}
    }
}
