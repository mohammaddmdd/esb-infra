using Apache.NMS;
using Apache.NMS.ActiveMQ;
using Apache.NMS.Util;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Extensions;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider
{
    public class ActiveMQueueInternalHandler : IActiveMQInternalHandler
    {
        private readonly ILogger<ActiveMQueueInternalHandler> _logger;
        private readonly QueueConfiguration _options;
        private readonly IActiveMqInternalCommon _internalActiveMq;
        private readonly IMemoryCache _memoryCache;

        public ActiveMQueueInternalHandler(
            ILogger<ActiveMQueueInternalHandler> logger,
            QueueConfiguration options,
            IActiveMqInternalCommon internalActiveMq,
            IMemoryCache memoryCache)
        {
            _logger = logger;
            _options = options;
            _internalActiveMq = internalActiveMq;
            _memoryCache = memoryCache;
            if (options.IsQueueEnable)
                InternalActiveMqInit();
            else
                _logger.LogWarning("ActiveMQ is Disable Check AppSetting.");
        }

        public async Task<(string Response, long ResponseTime)> SendToQueueSync(IQueueSendProxyMessage model)
        {
            _logger.LogInformation($"Start Send Sync To Q.");
            (string Response, long ResponseTime) queueResult = (string.Empty, 0);
            var (producer, session) = await GetMessageProducer(model.QueueName);
            var watcher = new Stopwatch();
            try
            {
                var request = session.CreateTextMessage(model.QueueMessage.MessageBody);

                request.NMSType = model.QueueMessage.DataKind.ToString();
                request.Properties.SetString("DataKind", model.QueueMessage.DataKindName);
                request.Properties.SetInt("ClientId", model.QueueMessage.ClientId);
                request.Properties.SetString("CreateDateTime", model.QueueMessage.CreateDateTime == DateTime.MinValue ? DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss.fff") : model.QueueMessage.CreateDateTime.ToString());
                request.Properties.SetString("RequestId", model.QueueMessage.RequestId);
                request.Properties.SetString("ExtraData", model.QueueMessage.ExtraData);
                request.Properties.SetBool("WaitForResponse", true);
                request.NMSCorrelationID = $"{Guid.NewGuid().ToString().Replace("-", "")}-{model.QueueMessage.RequestId}";
                request.NMSReplyTo = _internalActiveMq.TempQueue;
                request.NMSPriority = model.Priority;
                request.NMSType = model.QueueMessage.DataKind.ToString();
                request.NMSTimeToLive = model.TimeToLive;
                var totalTimeOut = model.TimeOut + TimeSpan.FromMilliseconds(_options.SenderCareTime);
                _logger.LogInformation($@"Q: {model.QueueName}
                                           Kind: {model.QueueMessage.DataKindName}
                                           CId: {request.NMSCorrelationID}
                                           TimeOut: {totalTimeOut} ");

                IMessage responseMessage = null;
                using (var asyncMessageHelper = new AsyncMessageHelper())
                {
                    await SetMemoryCache<IAsyncMessageHelper>(request.NMSCorrelationID, asyncMessageHelper, totalTimeOut);
                    watcher.Start();

                    producer.Send(request);
                    await asyncMessageHelper.Trigger.LockAsync(totalTimeOut);
                    _logger.LogTrace("SendToQtrriggerUnLocked");
                    watcher.Stop();
                    if (asyncMessageHelper.Message != null)
                        responseMessage = asyncMessageHelper.Message;
                    else
                        _logger.LogWarning("Timeout while waiting Res Q");
                }

                switch (responseMessage)
                {
                    case ITextMessage _model:
                        {
                            _logger.LogTrace($@"IText ResTime:{watcher.ElapsedMilliseconds}ms");
                            var queueObj = _model.Text;
                            queueResult.Response = queueObj;
                            break;
                        }
                    case IObjectMessage _model:
                        {
                            _logger.LogTrace($@"IObject ResTime:{watcher.ElapsedMilliseconds}ms");
                            var queueObj = _model.Body.ToString();
                            queueResult.Response = queueObj;

                            break;
                        }
                    default:
                        _logger.LogWarning($@"NotFind Message Q ResTime:{watcher.ElapsedMilliseconds}ms");
                        break;
                }

            }
            catch (Exception ex)
            {
                watcher.Stop();
                _logger.LogWarning($@"Except Q Name: {model.QueueName} ** Body: {model.QueueMessage.MessageBody} ** dataType: {model.QueueMessage.DataKindName}");
                _logger.LogError(ex, $@"Except when call Send To Q Wait ResTime:{watcher.ElapsedMilliseconds}ms ** {ex.Message}");
            }
            queueResult.ResponseTime = watcher.ElapsedMilliseconds;

            _logger.LogInformation($"End Send Sync To Q.");

            return queueResult;
        }

        public async Task<bool> SendToQueueAsync(IQueueSendProxyMessage model)
        {
            _logger.LogInformation($"Start Send Async To Q.");
            bool responseObject = true;
            var (producer, session) = await GetMessageProducer(model.QueueName);
            try
            {
                var request = session.CreateTextMessage(model.QueueMessage.MessageBody);
                request.NMSType = model.QueueMessage.DataKind.ToString();
                request.Properties.SetString("DataKind", model.QueueMessage.DataKindName);
                request.Properties.SetInt("ClientId", model.QueueMessage.ClientId);
                request.Properties.SetString("CreateDateTime", model.QueueMessage.CreateDateTime == DateTime.MinValue ? DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss.fff") : model.QueueMessage.CreateDateTime.ToString());
                request.Properties.SetString("RequestId", model.QueueMessage.RequestId);
                request.Properties.SetString("ExtraData", model.QueueMessage.ExtraData);
                request.Properties.SetBool("WaitForResponse", false);
                request.NMSCorrelationID = $"{SystemSettings.RequestManagerOptions.RefNumberPrefix}-{Guid.NewGuid().ToString().Replace("-", "")}-{model.QueueMessage.RequestId}";
                request.NMSPriority = model.Priority;
                request.NMSType = model.QueueMessage.DataKind.ToString();
                request.NMSTimeToLive = model.TimeToLive;

                var totalTimeOut = model.TimeOut + TimeSpan.FromMilliseconds(_options.SenderCareTime);
                _logger.LogInformation($@"Q: {model.QueueName}
                                           Kind: {model.QueueMessage.DataKindName}  
                                           CId: {request.NMSCorrelationID}
                                           TimeOut: {totalTimeOut} ");

                producer.Send(request);
            }
            catch (Exception ex)
            {
                responseObject = false;
                _logger.LogWarning($@"Except Q: {model.QueueName} ** Body: {model.QueueMessage.MessageBody} ** dataType: {model.QueueMessage.DataKindName}");
                _logger.LogError(ex, $@"Except when call Send Async To Q ** {ex.Message}");
            }

            _logger.LogInformation($"RId-{model.QueueMessage.RequestId} - End Send Sync To Q.");

            return responseObject;
        }

        public async Task<bool> ReplyToQueue(IQueueReplyMessage model)
        {
            _logger.LogInformation($@"Cid: {model.NMSCorrelationID} -- Start Reply To Q.");
            var responseObject = true;
            ITextMessage responseMessage = null;
            try
            {
                responseMessage = _internalActiveMq.SessionReply.CreateTextMessage(model.ReplyMessage);

                responseMessage.NMSCorrelationID = model.NMSCorrelationID;

                await Task.Run(() => _internalActiveMq.ProducerReply.Send(model.NMSReplyTo, responseMessage));

            }
            catch (Exception ex)
            {
                await SendToQueue(responseMessage, QueueExecutorZoneManager.Get(ActiveMqQueueName.ProxyException), model.RequestId);
                responseObject = false;
                _logger.LogError(ex, $@"Exception when call ReplyToQueue -- msg:{ex.Message}");
            }

            _logger.LogInformation($@"End Set Res To Temp Q.");

            return responseObject;
        }

        public async Task<bool> SendToQueue(ITextMessage message, QueueExecutorZone queueName, string reqId = "")
        {
            _logger.LogInformation($"Start Send To Q {queueName}");
            bool responseObject = true;
            var queue = await GetMessageProducer(queueName);
            try
            {
                queue.producer.Send(message);
            }
            catch (Exception ex)
            {
                responseObject = false;
                _logger.LogError(ex, $"Except Send To Q - {ex.Message}");
            }
            return responseObject;
        }

        public async Task<bool> SendTrxToQueue(IQueueSendTrxMessage model)
        {
            var rangeTrxMessage = new ActiveMqSendTrxMessageRange(new List<IQueueTrxMessage> { model.QueueMessage }, model.QueueName);
            return await SendRangeTrxToQueue(rangeTrxMessage, model.Priority);
        }

        public async Task<bool> SendRangeTrxToQueue(IQueueSendRangeTrxMessage model, MsgPriority Priority = MsgPriority.Normal)
        {
            _logger.LogInformation("Start Trx Range To Q.");
            try
            {
                var queue = await GetMessageProducer(model.QueueName);
                (string correlationId, ITextMessage request) = CreateRequest(model, queue, Priority);

                _logger.LogInformation($@"Add batch Trx To Q: {model.QueueName} -  CId: {correlationId}");
                queue.producer.Send(request);
                LogEndOfProcess();
                return true;
            }
            catch (Exception ex)
            {
                LogAsFailed(model, ex);
                LogEndOfProcess();
                return false;
            }
        }

        public async Task<bool> SendToQueue(BatchTransaction batchTransaction, QueueExecutorZone queueName, MsgPriority priority = MsgPriority.Normal)
        {
            _logger.LogInformation($"Start Send To {queueName}");
            var queue = await GetMessageProducer(queueName);
            try
            {
                var request = CreateRequest(batchTransaction, queue, priority);
                request.NMSRedelivered = true;//it was in retry - not in send to pool
                _logger.LogInformation($@"{queueName} :      
                                           Cid: {request.NMSCorrelationID}
                                           Rc: {request.Properties["RetryCount"]}
                                           Start Add Message To {queueName}.");

                queue.producer.Send(request);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Except Send To {queueName} - {ex.Message}");
                return false;
            }
        }

        public IDestination DestinationQueue(string queueName)
        {
            return SessionUtil.GetDestination(_internalActiveMq.SessionReply, queueName);
        }

        #region PrivateMethods

        private void InternalActiveMqInit()
        {
            var connectionFactory = new ConnectionFactory(_options.ConnectionUri)
            {
                CopyMessageOnSend = false,
                AsyncSend = true,
                UserName = _options.QueueUserName,
                Password = _options.QueuePassWord
            };
            _internalActiveMq.RecoveryInterval = TimeSpan.FromMilliseconds(_options.SleepInBetweenRecoveryConnection);
            _internalActiveMq.MaxRecoveryTime = TimeSpan.FromSeconds(_options.MaxRecoveryTimeConnection);
            _internalActiveMq.WaitOnExceptionRecoveryTime = _options.WaitOnExceptionRecoveryTime;
            _internalActiveMq.AckMode = (AcknowledgementMode)_options.AcknowledgementMode;
            _internalActiveMq.RequestInsertWaitTime = TimeSpan.FromSeconds(_options.InsertWaitTime);
            //_internalActiveMq.IsUseMemoryCache = _options.IsUseMemoryCache;
            _internalActiveMq.MemoryCache = _memoryCache;
            _internalActiveMq.Initialize(connectionFactory);
        }

        private Task<(IMessageProducer producer, ISession session)> GetMessageProducer(QueueExecutorZone queueName)
        {
            return Task.FromResult(_internalActiveMq.GetMessageProducersAndSession(queueName));

            //switch (queueName)
            //{
            //    case ActiveMqQueueName.Dmz:
            //        return Task.FromResult((_internalActiveMq..ProducerDmz, _internalActiveMq.SessionDmz));
            //    case ActiveMqQueueName.Mz:
            //        return Task.FromResult((_internalActiveMq.ProducerMz, _internalActiveMq.SessionMz));
            //    case ActiveMqQueueName.Transactions:
            //        return Task.FromResult((_internalActiveMq.ProducerTransactions, _internalActiveMq.SessionTransactions));
            //    case ActiveMqQueueName.ProxyException:
            //        return Task.FromResult((_internalActiveMq.ProducerProxyException, _internalActiveMq.SessionProxyException));
            //    case ActiveMqQueueName.BtmException:
            //        return Task.FromResult((_internalActiveMq.ProducerBtmException, _internalActiveMq.SessionBtmException));
            //    case ActiveMqQueueName.BtmExceptionPool:
            //        return Task.FromResult((_internalActiveMq.ProducerBtmExceptionPool, _internalActiveMq.SessionBtmExceptionPool));
            //    case ActiveMqQueueName.EsbAsyncRequest:
            //        return Task.FromResult((_internalActiveMq.ProducerEsbAsyncRequest, _internalActiveMq.SessionEsbAsyncRequest));
            //    case ActiveMqQueueName.ReverseTransactions:
            //        return Task.FromResult((_internalActiveMq.ProducerReverseTransactions, _internalActiveMq.SessionReverseTransactions));
            //    case ActiveMqQueueName.EndpointLogs:
            //        return Task.FromResult((_internalActiveMq.ProducerEndpointLogs, _internalActiveMq.SessionEndpointLogs));

            //    default:
            //        return Task.FromResult((_internalActiveMq.ProducerDmz, _internalActiveMq.SessionDmz));
            //}
        }

        private Task<bool> SetMemoryCache<T>(string key, T value, TimeSpan expire)
        {
            bool flag = true;
            try
            {
                _memoryCache.Set(key, value, expire);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex.Message);
                flag = false;
            }

            return Task.FromResult(flag);
        }

        #endregion

        #region transaction private methods

        private (string correlationId, ITextMessage request) CreateRequest(IQueueSendRangeTrxMessage model, (IMessageProducer producer, ISession session) queue, MsgPriority priority)
        {
            var batchTransaction = CreateBatchTransaction(model);
            ITextMessage request = CreateRequest(batchTransaction, queue, priority);
            return (batchTransaction.NMSCorrelationID, request);
        }

        private ITextMessage CreateRequest(BatchTransaction batchTransaction, (IMessageProducer producer, ISession session) queue, MsgPriority priority)
        {
            ITextMessage request = queue.session.CreateTextMessage(batchTransaction.ToSafeJson());
            request.Properties.SetString("RequestId", batchTransaction.RequestId);
            request.Properties.SetInt("RetryCount", batchTransaction.RetryCount);
            request.Properties.SetInt("ClientId", batchTransaction.ClientId);
            request.Properties.SetInt("Zone", batchTransaction.Zone);
            request.Properties.SetLong("AMQ_SCHEDULED_DELAY", batchTransaction.Delay);
            request.NMSPriority = priority;
            request.NMSCorrelationID = batchTransaction.NMSCorrelationID;

            return request;
        }

        private static string GenerateCollerationId(string requestId)
        {
            return $"BatchTransaction-{Guid.NewGuid().ToString("N")}-{requestId}";
        }

        private static BatchTransaction CreateBatchTransaction(IQueueSendRangeTrxMessage model)
        {
            var firstMessage = model.QueueMessages.FirstOrDefault();
            var correlationId = GenerateCollerationId(firstMessage.RequestId);
            var transactions = new List<SingleTransaction>();

            for (int i = 0; i < model.QueueMessages.Count; i++)
            {
                transactions.Add(new SingleTransaction
                {
                    ProcessId = i,
                    DataToProceed = model.QueueMessages[i].MessageBody,
                    DomainTransaction = new DomainTransaction
                    {
                        DataKind = model.QueueMessages[i].DataKind,
                        DataKindName = model.QueueMessages[i].DataKindName,
                        TransactionId = model.QueueMessages[i].TransactionId,
                        RequestId = model.QueueMessages[i].RequestId,
                        ClientId = model.QueueMessages[i].ClientId,
                        RequestZone = model.QueueMessages[i].RequestZone.Serialize(),
                        Index = model.QueueMessages[i].Index,
                        RsCode = model.QueueMessages[i].RsCode,
                        SkipFailedReverse = model.QueueMessages[i].SkipFailedReverse,
                        Irreversible = model.QueueMessages[i].Irreversible,
                        PaymentTimeout = model.QueueMessages[i].PaymentTimeout,
                        ExtraData = model.QueueMessages[i].ExtraData,
                        IsAllSubTrxSuccess = model.QueueMessages[i].IsAllSubTrxSuccess,
                        SenderNodeKey = model.QueueMessages[i].SenderNodeKey,

                        State = model.QueueMessages[i].State == null || model.QueueMessages[i].State == -1 ?
                            null : (TransactionState?)model.QueueMessages[i].State,

                        CreateDateTime = model.QueueMessages[i].CreateDateTime == DateTime.MinValue ?
                            DateTime.Parse(DateTime.Now.ToString("MM / dd / yyyy HH:mm: ss.fff")) :
                            model.QueueMessages[i].CreateDateTime
                    }
                });
            }

            return new BatchTransaction
            {
                NMSCorrelationID = correlationId,
                RequestId = firstMessage.RequestId,
                ToProcess = transactions
            };
        }

        private void LogEndOfProcess()
        {
            _logger.LogInformation("End Trx Range To Q.");
        }

        private void LogAsFailed(IQueueSendRangeTrxMessage model, Exception ex)
        {
            foreach (var item in model.QueueMessages)
            {
                _logger.LogInformation($@"Exception Q:{model.QueueName} ** Body:{item.MessageBody} ** DataKind:{item.DataKindName}");
            }
            _logger.LogError(ex, $"Exception when call SendRangeToQueue - {ex.Message}");
        }

        public Task<bool> SendToQueue(string message, QueueExecutorZone queueName, string requestId, int retryCount = 0, MsgPriority priority = MsgPriority.Normal)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}

//public async Task<bool> RetrySendToQueue(ITextMessage message, ActiveMqQueueName queueName, string reqId = "", long delay = 0)
//{
//    _logger.ManageQueueInfo($"Start Send To Q {queueName}");
//    var responseObject = true;
//    var queue = await GetMessageProducer(queueName);
//    try
//    {
//        var request = queue.session.CreateTextMessage(message.Text);
//        request.NMSPriority = message.NMSPriority;
//        request.NMSType = message.NMSType;
//        request.Properties.SetString("NMSGroupID", message.Properties["NMSGroupID"]?.ToString());
//        request.Properties.SetString("TransactionId", message.Properties["TransactionId"]?.ToString());
//        request.Properties.SetString("RequestId", message.Properties["RequestId"]?.ToString());
//        request.Properties.SetInt("ClientId", Convert.ToInt32(message.Properties["ClientId"]));
//        request.Properties.SetInt("Zone", Convert.ToInt32(message.Properties["Zone"]));
//        request.Properties.SetInt("Index", Convert.ToInt32(message.Properties["Index"]));
//        request.Properties.SetInt("RsCode", Convert.ToInt32(message.Properties["RsCode"]));
//        request.Properties.SetBool("SkipFailedReverse", Convert.ToBoolean(message.Properties["SkipFailedReverse"]));
//        request.Properties.SetBool("Irreversible", Convert.ToBoolean(message.Properties["Irreversible"]));
//        request.Properties.SetInt("PaymentTimeout", Convert.ToInt32(message.Properties["PaymentTimeout"]));
//        request.Properties.SetString("CreateDateTime", message.Properties["CreateDateTime"]?.ToString());
//        request.Properties.SetString("ExtraData", message.Properties["ExtraData"]?.ToString());
//        request.Properties.SetBool("IsAllSubTrxSuccess", Convert.ToBoolean(message.Properties["IsAllSubTrxSuccess"]));
//        request.Properties.SetLong("AMQ_SCHEDULED_DELAY", delay);
//        request.Properties.SetInt("RetryCount", message.Properties["RetryCount"] == null ? 0 : Convert.ToInt32(message.Properties["RetryCount"])+1);
//        request.NMSCorrelationID =message.NMSCorrelationID;
//        _logger.ManageQueueInfo($@"Q: {queueName} 
//                                   Kind: {request.Properties["NMSGroupID"]}  
//                                   TrxId: {request.Properties["TransactionId"] }     
//                                   Cid: {request.NMSCorrelationID}
//                                   Rc: {request.Properties["RetryCount"]}
//                                   Start Add Message To Q.");

//        queue.producer.Send(request);
//    }
//    catch (Exception ex)
//    {
//        responseObject = false;
//        _logger.ManageQueueException($"Except Send To Q - {ex.Message}", ex);
//    }
//    return responseObject;
//}
