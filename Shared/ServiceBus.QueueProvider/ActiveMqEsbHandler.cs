using Apache.NMS;
using Apache.NMS.ActiveMQ;
using Apache.NMS.Util;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Extensions;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider
{
    public class ActiveMqEsbHandler : IActiveMqEsbHandler
    {
        private readonly ILogger<ActiveMqEsbHandler> _logger;
        private readonly QueueConfiguration _options;
        private readonly IActiveMqInternalCommon _internalActiveMq;
        private readonly IActiveMqEsbResponseCommon _esbResponseCommon;
        private readonly IMemoryCache _memoryCache;

        public ActiveMqEsbHandler(ILogger<ActiveMqEsbHandler> logger, QueueConfiguration options, IActiveMqEsbResponseCommon esbResponseCommon, IActiveMqInternalCommon internalActiveMq, IMemoryCache memoryCache)
        {
            _logger = logger;
            _options = options;
            _internalActiveMq = internalActiveMq;
            _esbResponseCommon = esbResponseCommon;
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
                request.NMSCorrelationID = $"{Assembly.GetEntryAssembly().GetName().Name}-{Guid.NewGuid().ToString().Replace("-", "")}-{model.QueueMessage.RequestId}";
                //request.NMSReplyTo = SessionUtil.GetDestination(_esbResponseCommon.SessionResponse, "DmzResponse"); 
                request.NMSPriority = model.Priority;
                request.NMSType = model.QueueMessage.DataKind.ToString();
                request.NMSTimeToLive = model.TimeToLive;
                var totalTimeOut = model.TimeOut + TimeSpan.FromMilliseconds(_options.SenderCareTime);
                _logger.LogInformation($@"Q: {model.QueueName}
                                           Kind: { model.QueueMessage.DataKindName}
                                           CId: {request.NMSCorrelationID}
                                           TimeOut: {totalTimeOut} ");

                IMessage responseMessage = null;

                using (var asyncMessageHelper = new AsyncMessageHelper())
                {
                    await SetMemoryCache<IAsyncMessageHelper>(request.NMSCorrelationID, asyncMessageHelper, totalTimeOut);
                    watcher.Start();

                    producer.Send(request);
                    await asyncMessageHelper.Trigger.LockAsync(totalTimeOut);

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
                _logger.LogWarning($@"Except Q Name: { model.QueueName} ** Body: { model.QueueMessage.MessageBody} ** dataType: { model.QueueMessage.DataKindName}");
                _logger.LogError(ex,$@"Except when call Send To Q Wait ResTime:{watcher.ElapsedMilliseconds}ms ** {ex.Message}");                
            }
            queueResult.ResponseTime = watcher.ElapsedMilliseconds;

            _logger.LogInformation($"End Send Sync To Q.");

            return queueResult;
        }

        public async Task<bool> SendToQueueAsync(IQueueSendProxyMessage model)
        {
            throw new NotImplementedException();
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
        private Task<(IMessageProducer producer, ISession session)> GetMessageProducer(QueueExecutorZone queueName)
        {
            return Task.FromResult(_internalActiveMq.GetMessageProducersAndSession(queueName));
            //switch (queueName)
            //{
            //    case ActiveMqQueueName.Dmz:
            //        return Task.FromResult((_internalActiveMq.ProducerDmz, _internalActiveMq.SessionDmz));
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

        private void InternalActiveMqInit()
        {
            var connectionFactory = new ConnectionFactory(_options.ConnectionUri)
            {
                CopyMessageOnSend = false,
                AsyncSend = true,
                UserName = _options.QueueUserName,
                Password = _options.QueuePassWord
            };
            _esbResponseCommon.RecoveryInterval = TimeSpan.FromMilliseconds(_options.SleepInBetweenRecoveryConnection);
            _esbResponseCommon.MaxRecoveryTime = TimeSpan.FromSeconds(_options.MaxRecoveryTimeConnection);
            _esbResponseCommon.WaitOnExceptionRecoveryTime = _options.WaitOnExceptionRecoveryTime;
            _esbResponseCommon.AckMode = (AcknowledgementMode)_options.AcknowledgementMode;
            _esbResponseCommon.RequestInsertWaitTime = TimeSpan.FromSeconds(_options.InsertWaitTime);
            //_esbResponseCommon.IsUseMemoryCache = _options.IsUseMemoryCache;
            _esbResponseCommon.MemoryCache = _memoryCache;
            _esbResponseCommon.Initialize(connectionFactory);
        }

        public IDestination DestinationQueue(string queueName)
        {
            return SessionUtil.GetDestination(_esbResponseCommon.SessionResponse, queueName);
        }
    }
}
