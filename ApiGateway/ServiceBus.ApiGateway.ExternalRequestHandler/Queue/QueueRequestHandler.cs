using Apache.NMS;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.QueueProvider.Models;
using System;
using System.Diagnostics;
using System.Net;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Queue
{
    public class QueueRequestHandler : IQueueRequestHandler
    {
        private readonly ILogger<QueueRequestHandler> _logger;
        private readonly IActiveMqHandler _activeMqHandler;
        private readonly QueueConfiguration _queueOption;
        private IMemoryCache _memCache;

        public QueueRequestHandler(ILogger<QueueRequestHandler> logger,
            IActiveMqHandler activeMqHandler,
            QueueConfiguration queueOption,
            IMemoryCache memCache)
        {
            _logger = logger;
            _activeMqHandler = activeMqHandler;
            _queueOption = queueOption;
            _memCache = memCache;
        }

        public async Task<ResponseMessage> ProcessQueueRequest(ExternalRequestModel model)
        {
            _logger.LogDebug($@"Start Proc QReq.");
            ResponseMessage responseMessage = null;
            try
            {
                _logger.LogDebug($"MessagIs: {model.QueueRequest.ToJson()}");

                if (!model.IsDirectCall)
                    model.QueueRequest.CorrelationId = model.NMSCorrelationID;
                else
                {
                    model.NMSCorrelationID = ExtensionMethods.GetCorrelationIdFirsPart(_queueOption.EnableMultiWorkerProcess) + ":" + Guid.NewGuid().ToString().Replace("-", "") + "-" + (model.QueueRequest.CorrelationId ?? model.RequestId);
                    model.QueueRequest.CorrelationId = model.NMSCorrelationID;
                }

                if (model.QueueRequest.IsAsync)
                {
                    if (_activeMqHandler.SendToExternalQueueAsync(model.QueueRequest))
                    {
                        responseMessage = new ResponseMessage
                        {
                            IsSuccessStatusCode = true,
                            HttpStatusCode = (int)HttpStatusCode.OK,
                            RequestUrl = model.QueueRequest.ConnectionUriString,
                            RequestId = model.RequestId
                        };
                    }
                    else
                    {
                        responseMessage = new ResponseMessage
                        {
                            IsSuccessStatusCode = false,
                            HttpStatusCode = (int)HttpStatusCode.ServiceUnavailable,
                            RequestUrl = model.QueueRequest.ConnectionUriString,
                            RequestId = model.RequestId
                        };
                    }

                    _logger.LogInformation($@"Sender Set Config NoReply Res {responseMessage.ToSafeJson()}.");
                }
                else
                {
                    if (!model.IsDirectCall)
                    {
                        var result = await _activeMqHandler.SendToExternalQueueSync(model.QueueRequest);
                        _logger.LogInformation($@"Sender Set Config Reply Res {result}.");
                    }
                    else
                    {
                        var watcher = new Stopwatch();
                        IMessage resMessage = null;
                        string queueResponse = string.Empty;
                        using (var asyncMessageHelper = new AsyncMessageHelper())
                        {
                            await SetMemoryCache<IAsyncMessageHelper>(_memCache, model.NMSCorrelationID, asyncMessageHelper, model.QueueRequest.RequestTimeout);
                            watcher.Start();

                            var result = await _activeMqHandler.SendToExternalQueueSync(model.QueueRequest, new SmallExternalRequestModel { UseDirectCall = true, EnableMultiWorkerProcess = _queueOption.EnableMultiWorkerProcess});
                            _logger.LogInformation($@"Sender Set Config Reply Res {result}.");

                            await asyncMessageHelper.Trigger.LockAsync(model.QueueRequest.RequestTimeout);
                           
                            watcher.Stop();
                            if (asyncMessageHelper.Message != null)
                                resMessage = asyncMessageHelper.Message;
                            else
                                _logger.LogInformation("Timeout while waiting Res Q");
                        }
                        switch (resMessage)
                        {
                            case ITextMessage _model:
                                {
                                    _logger.LogTrace($@"IText ResTime: {watcher.ElapsedMilliseconds}ms");
                                    var queueObj = _model.Text;
                                    queueResponse = queueObj;
                                    break;
                                }
                            case IObjectMessage _model:
                                {
                                    _logger.LogTrace($@"IObject ResTime: {watcher.ElapsedMilliseconds}ms");
                                    var queueObj = _model.Body.ToString();
                                    queueResponse = queueObj;

                                    break;
                                }
                            default:
                                _logger.LogDebug($@"NotFind Message Q ResTime: {watcher.ElapsedMilliseconds}ms");
                                break;
                        }

                        responseMessage = !string.IsNullOrWhiteSpace(queueResponse) ?
                          queueResponse.JsonDeserialize<ResponseMessage>()
                          : new ResponseMessage
                          {
                              IsSuccessStatusCode = false,
                              HttpStatusCode = (int)HttpStatusCode.RequestTimeout
                          };
                    }
                }
                return responseMessage;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return responseMessage;
            }
        }

        private Task<bool> SetMemoryCache<T>(IMemoryCache memCache, string key, T value, TimeSpan expire)
        {
            bool res = true;
            try
            {
                memCache.Set(key, value, expire);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ActiveMqDynamicHandler_SetMemoryCache failed : {ex.Message}");
                res = false;
            }

            return Task.FromResult(res);
        }
    }
}
