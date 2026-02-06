using Apache.NMS;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Infra.Log;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Header = ServiceBus.ApiGateway.Core.Infra.MessageQueue.Header;
namespace ServiceBus.ApiGateway.Infra.Models
{
    public class IncomingQueueHandler
    {
        #region properties & constructors
        private readonly ILogger<IncomingQueueHandler> _logger;
        private readonly QueueRequestOption _queueRequestOption;
        private readonly NodeControlManager nodeControlManager;
        private readonly IInfraCacheService _backendCacheService;

        //private IMessageProducer Producer { get; set; }
        private ConcurrentDictionary<string, IMessageConsumer> Consumer { get; set; } = new ConcurrentDictionary<string, IMessageConsumer>();
        //private IDestination Destination { get; set; }
        private IActiveMqDynamicHandler ConsumerHandler { get; set; }
        private IActiveMqDynamicHandler DlqConsumerHandler { get; set; }
        private IActiveMqDynamicHandler ProducerHandler { get; set; }
        private EsbRequestDelegate requestDelegate;
        public string QueueId { get; set; }
        public string CoRelationName { get; set; }
        public string ConsumerPassword { get; set; }
        public string ConsumerUsername { get; set; }
        public string ProducerUsername { get; set; }
        public string ProducerPassword { get; set; }
        public string ConsumerConnection { get; set; }
        public string ProducerConnection { get; set; }
        public string ConsumerQueueName { get; set; }
        public string DLQConsumerQueueName { get; set; }
        public int ConsumerConcurrentCount { get; set; }
        public string ProducerQueueNameOrPrefix { get; set; }
        public bool IsActive { get; set; }
        public AcknowledgementMode Acknowledgement { get; set; }
        public MsgDeliveryMode MsgDelivery { get; set; }
        public int MaxIncomingRequestCount { get; set; }
        public int MaxIncomingRequestCheckingInterval { get; set; }
        public bool EnableCheckingDuplicateMsg { get; set; }
        public int DuplicateMsgCheckingInterval { get; set; }
        public AcknowledgementStrategy AckStrategy { get; set; }
        private ConcurrentDictionary<string, object> incomingRequests = new ConcurrentDictionary<string, object>();
        public bool IsBatch { get; set; }
        public int MaxCount { get; set; }
        private ConcurrentDictionary<string, Task> BatchConsumer { get; set; } = new ConcurrentDictionary<string, Task>();
        private ConcurrentDictionary<string, List<IMessage>> Batchmessages { get; set; } = new ConcurrentDictionary<string, List<IMessage>>();
        public int MaxTime { get; set; }
        private ConcurrentDictionary<string, bool> IsInProcess { get; set; } = new ConcurrentDictionary<string, bool>();
        private ConcurrentDictionary<string, bool> _isCanceled = new ConcurrentDictionary<string, bool>();

        Dictionary<string, ConcurrentStack<bool>> nodeRequestCounterConsumerConnections = new Dictionary<string, ConcurrentStack<bool>>();
        public IncomingQueueHandler(ILogger<IncomingQueueHandler> logger, QueueRequestOption queueRequestOption, NodeControlManager nodeControlManager, IInfraCacheService backendCacheService)
        {
            _logger = logger;
            _queueRequestOption = queueRequestOption;
            this.nodeControlManager = nodeControlManager;
            _backendCacheService = backendCacheService;
        }

        public static IncomingQueueHandler CreateObject(string queueId, EsbRequestDelegate requestDelegate, ILogger<IncomingQueueHandler> logger,
            string coRelationName, QueueRequestOption queueRequestOption, NodeControlManager nodeControlManager, IInfraCacheService backendCacheService)
        {
            return new IncomingQueueHandler(logger, queueRequestOption, nodeControlManager, backendCacheService)
            {
                QueueId = queueId,
                requestDelegate = requestDelegate,
                CoRelationName = coRelationName

            };
        }

        #endregion

        public bool CreateProducer(IActiveMqDynamicHandler handler, string connectionString, string username, string password, string queueName, AckMode ackMode, MessageDeliveryMode deliveryMode)
        {
            try
            {
                if (!String.IsNullOrEmpty(connectionString) && !String.IsNullOrEmpty(username) && !String.IsNullOrEmpty(password))
                {
                    ProducerHandler = handler;
                    ProducerHandler.ShareConnecionName = queueName;
                    ProducerConnection = connectionString;
                    ProducerUsername = username;
                    ProducerPassword = password;
                    ProducerQueueNameOrPrefix = queueName;
                    MsgDelivery = (MsgDeliveryMode)deliveryMode;
                    Acknowledgement = (AcknowledgementMode)ackMode;
                    try
                    {
                        ProducerHandler.CreateShareConnection(connectionString, username, password);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "can not connect to ative");
                        return false;
                    }

                    //var session = ProducerHandler.CreateSession(queueName, (AcknowledgementMode)ackMode);
                    //if (session == null)
                    //    return false;

                    // Destination = ProducerHandler.CreateDestination(queueName);
                    //Producer = ProducerHandler.CreateProducer(queueName, (MsgDeliveryMode)deliveryMode, false);
                }
                else
                    _logger.LogInformation($"No Producer Defined for Inpud Q : {queueName}");

                IsActive = true;
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"failed to create producer with name :{queueName} - ex : {ex.Message}");
                return false;
            }
        }

        public bool CreateConsumer(IActiveMqDynamicHandler handler, string connectionStrings, string password, string username
            , string queueName, AckMode ackMode, int maxIncomingRequest, int incommingCheckInterval, bool isBatch, int maxCount,
            int maxTime, AcknowledgementStrategy acknowledgementStrategy, int consumerConcurrentCount, string queueId, bool enableCheckingDuplicateMsg, int duplicateMsgCheckingInterval)
        {
            try
            {
                nodeRequestCounterConsumerConnections.Add(queueName, new ConcurrentStack<bool>());
                nodeControlManager.RegisterCounter(nodeRequestCounterConsumerConnections[queueName], RequestType.Queue, queueName);

                IsActive = true;
                ConsumerHandler = handler;
                ConsumerConnection = connectionStrings;
                ConsumerUsername = username;
                ConsumerPassword = password;
                ConsumerQueueName = queueName;
                ConsumerConcurrentCount = consumerConcurrentCount;
                IsBatch = isBatch;
                MaxCount = maxCount;
                MaxTime = maxTime;
                AckStrategy = acknowledgementStrategy;
                Acknowledgement = (AcknowledgementMode)ackMode;
                MaxIncomingRequestCount = maxIncomingRequest;
                MaxIncomingRequestCheckingInterval = incommingCheckInterval;
                EnableCheckingDuplicateMsg = enableCheckingDuplicateMsg;
                DuplicateMsgCheckingInterval = duplicateMsgCheckingInterval;

                for (int i = 0; i < consumerConcurrentCount; i++)
                {
                    var nameWithIndex = ConsumerHandler.GetNameWithIndex(queueName, queueId, i);
                    try
                    {
                        ConsumerHandler.CreateShareConnection(connectionStrings, username, password, true, nameWithIndex);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "can not connect to ative");
                        return false;
                    }

                    var session = ConsumerHandler.CreateSession(nameWithIndex, Acknowledgement, true);
                    if (session == null)
                        return false;

                    if (IsBatch)
                    {
                        var _consumer = ConsumerHandler.CreateConsumer(queueName, nameWithIndex, true);
                        Consumer.AddOrUpdate(nameWithIndex, _consumer, (x, y) => _consumer);
                        GenerateBatchConsumer(session, nameWithIndex);
                    }
                    else
                    {
                        ConsumerHandler.CreateConsumer(queueName, OnMessage, nameWithIndex, true);
                        var _consumer = ConsumerHandler.GetConsumer(nameWithIndex);
                        Consumer.AddOrUpdate(nameWithIndex, _consumer, (x, y) => _consumer);
                    }
                }


                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"failed to create consumer with name :{queueName} - ex : {ex.Message}");
                return false;
            }
        }


        public bool CreateDLQConsumer(IActiveMqDynamicHandler handler, string connectionStrings, string password, string username, string queueName, AcknowledgementMode ackmode)
        {
            try
            {
                DlqConsumerHandler = handler;
                DLQConsumerQueueName = queueName;
                DlqConsumerHandler.CreateShareConnection(connectionStrings, username, password);
                var session = DlqConsumerHandler.CreateSession(queueName, ackmode);
                if (session == null)
                    return false;

                DlqConsumer.Create(DlqConsumerHandler, _logger);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"failed to create dlq with name :{queueName} - ex : {ex.Message}");
                return false;
            }
        }


        public void Disable()
        {
            IsActive = false;
            if (ConsumerHandler != null)
            {
                var queueNames = ConsumerHandler.MessageConsumers.Keys;
                foreach (var queueName in queueNames)
                {
                    _isCanceled.AddOrUpdate(queueName, true, (x, y) => true);
                    if (IsBatch)
                    {
                        var tryBatchMessages = Batchmessages.TryRemove(queueName, out List<IMessage> _batchMessages);
                        if (tryBatchMessages && _batchMessages != null && _batchMessages.Any())
                        {
                            IsInProcess.AddOrUpdate(queueName, true, (x, y) => true);
                            Task.Run(async () =>
                            {
                                await ProcessMessages(_batchMessages);
                            }).GetAwaiter().GetResult();
                            _batchMessages.Clear();
                            IsInProcess.AddOrUpdate(queueName, false, (x, y) => false);
                        }
                    }
                    ConsumerHandler.MessageConsumers.TryRemove(queueName, out var cons);
                    cons?.Close();
                    cons?.Dispose();
                }

                ClearConcurrentDictionary();
                ConsumerHandler.ReleaseConsumerConnection();
            }

            ProducerHandler?.ReleaseProducerDlqConnection();

            if (DlqConsumerHandler == null)
                return;

            var dlqNames = DlqConsumerHandler.MessageConsumers.Keys;
            foreach (var queueName in dlqNames)
            {
                DlqConsumerHandler.MessageConsumers.TryRemove(queueName, out var cons);
                cons?.Close();
                cons?.Dispose();
            }

            DlqConsumerHandler.ReleaseConsumerConnection();

        }
        #region private methods
        private void GenerateBatchConsumer(ISession session, string queueName)
        {
            _isCanceled.AddOrUpdate(queueName, false, (x, y) => false);

            var task = new Task(async () =>
            {
                try
                {
                    Stopwatch watcher = Stopwatch.StartNew();
                    var tryConsumer = Consumer.TryGetValue(queueName, out IMessageConsumer _consumer);

                    while (IsConcurrentBooleanFalse(_isCanceled, queueName))
                    {


                        if (IsActive && ConsumerHandler.IsRunning(queueName))
                        {
                            while (IsConcurrentBooleanFalse(_isCanceled, queueName) && watcher.ElapsedMilliseconds < MaxTime && IsBatchMessagesCountLessMaxCount(queueName, MaxCount))
                            {
                                if (nodeControlManager.IsProcessingLocked())
                                {
                                    _logger.LogInformation($"{queueName} - Locked");
                                    await Task.Delay(10000);
                                    break;
                                }

                                try
                                {
                                    var message = (tryConsumer && _consumer != null) ? _consumer.Receive(TimeSpan.FromMilliseconds(_queueRequestOption.WaitForReciveMessage)) : null;

                                    if (message != null)
                                    {
										if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
										{
											message.Acknowledge();
											_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
											return;
										}

										_logger.LogInformation($"message Recived: {message.NMSCorrelationID}");

                                        if (EnableCheckingDuplicateMsg)
                                        {
                                            var duplicateMsg = _backendCacheService.TryAdd($"QReqCorelationID:{message.NMSCorrelationID}", DuplicateMsgCheckingInterval).Result;
                                            if (!duplicateMsg)
                                            {
                                                _logger.LogWarning($"CorelationId: {message.NMSCorrelationID} is duplicated!");
                                                continue;
                                            }
                                        }

                                        AddBatchMessage(queueName, message);
                                    }

                                }
                                catch (NMSException nms)
                                {
                                    _logger.LogWarning(nms, $"ErrInReceiveMessageFrom : {queueName}");
                                    await Task.Delay(_queueRequestOption.ReConnectionDelay);
                                    session = ConsumerHandler.GetSession(queueName);
                                    _consumer = ConsumerHandler.GetConsumer(queueName);
                                    Consumer.AddOrUpdate(queueName, _consumer, (x, y) => _consumer);

                                }
                            }
                            var tryBatchMessages = Batchmessages.TryRemove(queueName, out List<IMessage> _batchMessages);
                            if (tryBatchMessages && _batchMessages != null && _batchMessages.Any())
                            {
                                IsInProcess.AddOrUpdate(queueName, true, (x, y) => true);

                                await ProcessMessages(_batchMessages);
                                _batchMessages.Clear();
                                IsInProcess.AddOrUpdate(queueName, false, (x, y) => false);
                            }
                            watcher.Restart();
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "ExcInListenToQForReceiveMessages");

                }
            });
            BatchConsumer.AddOrUpdate(queueName, task, (x, y) => task);
            task.Start();

        }

        private bool IsBatchMessagesCountLessMaxCount(string queueName, int maxCount)
        {
            return !Batchmessages.TryGetValue(queueName, out List<IMessage> _result) || _result == null || _result.Count < maxCount;
        }

        private void AddBatchMessage(string queueName, IMessage message)
        {
            Batchmessages.TryGetValue(queueName, out List<IMessage> _batchMessages);
            if (_batchMessages == null)
                _batchMessages = new List<IMessage>();

            _batchMessages.Add(message);

            Batchmessages.AddOrUpdate(queueName, _batchMessages, (x, y) => _batchMessages);
        }

        private bool IsConcurrentBooleanFalse(ConcurrentDictionary<string, bool> boolConurrentDictionary, string queue)
        {
            var tryGetValue = boolConurrentDictionary.TryGetValue(queue, out bool _result);
            return !tryGetValue || (tryGetValue && !_result);
        }

        private void ClearConcurrentDictionary()
        {
            var oldMessageConsumersKeys = ConsumerHandler.MessageConsumers.Keys;
            foreach (var item in oldMessageConsumersKeys)
            {
                ConsumerHandler.MessageConsumers.TryRemove(item, out var cons);
                cons?.Close();
                cons?.Dispose();
            }
            foreach (var item in Consumer)
            {
                item.Value.Close();
                item.Value.Dispose();
            }
            Consumer.Clear();

            foreach (var item in BatchConsumer)
            {
                //item.Value.Dispose();
                item.Value.ContinueWith(x => x.Dispose());
            }
            BatchConsumer.Clear();

            //foreach (var batchMessage in Batchmessages.Values)
            //{
            //    batchMessage.Clear();
            //}
            Batchmessages.Clear();

            _isCanceled.Clear();
            IsInProcess.Clear();


        }

        private void OnMessage(IMessage message)
        {
            try
            {
                using (LogContext.PushProperty(Constants.RequestId, message.NMSCorrelationID))
                {
					if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
					{
						message.Acknowledge();
						_logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
						return;
					}

					if (nodeControlManager.IsProcessingLocked())
                    {
                        _logger.LogDebug($"Node incomming IncommingQueue request is locked: {message.NMSCorrelationID}");
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(message.NMSCorrelationID))
                        {
                            _logger.LogInformation("CorelationIdisNullorempty.generateNewCorlationId");
                            message.NMSCorrelationID = Guid.NewGuid().ToString("N");
                        }
                        _logger.LogDebug($"IncomingQueueMessageRecived: {message.NMSCorrelationID}");

                        if (EnableCheckingDuplicateMsg)
                        {
                            var duplicateMsg = _backendCacheService.TryAdd($"QReqCorelationID:{message.NMSCorrelationID}", DuplicateMsgCheckingInterval).Result;
                            if (!duplicateMsg)
                            {
                                _logger.LogWarning($"CorelationId: {message.NMSCorrelationID} is duplicated!");
                                return;
                            }
                        }

                        var watcher = new Stopwatch();
                        watcher.Start();
                        while (incomingRequests.Count >= MaxIncomingRequestCount)
                        {
                            if (!((Apache.NMS.ActiveMQ.Commands.ActiveMQMessage)message).Connection.IsStarted)
                            {
                                incomingRequests.Clear();
                                _logger.LogDebug($"QConnectionStoped. Qname: {message.NMSDestination.ToSafeString().Split('/').Last()}. Elapsed: {watcher.ElapsedMilliseconds}.");
                                return;
                            }

                            Thread.Sleep(MaxIncomingRequestCheckingInterval);
                            _logger.LogDebug($"QIncomeDelay: {message.NMSDestination.ToSafeString().Split('/').Last()}, {watcher.ElapsedMilliseconds}.");
                        }
                        _logger.LogDebug($"IncomingQueueMessageRecived. ActiveCount: {incomingRequests.Count}, Q: {message.NMSDestination.ToSafeString().Split('/').Last()}, Delay: {watcher.ElapsedMilliseconds}, MsgTStamp: {message.NMSTimestamp.ToSafeString()}. ");

                        watcher.Stop();

                        incomingRequests.TryAdd(message.NMSCorrelationID, null);
                        nodeControlManager.IncreaseRequestCount(nodeRequestCounterConsumerConnections[ConsumerQueueName], ConsumerQueueName);
                        Task.Run(async () =>
                        {

                            if (AckStrategy == AcknowledgementStrategy.Before)
                                message.Acknowledge();
                            await ProccessMessage(message);
                            if (AckStrategy == AcknowledgementStrategy.After)
                                message.Acknowledge();
                            incomingRequests.TryRemove(message.NMSCorrelationID, out var _);
                            nodeControlManager.DecreaseRequestCount(nodeRequestCounterConsumerConnections[ConsumerQueueName], ConsumerQueueName);
                        }).ConfigureAwait(false);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"QueueListenerException", ex);
            }

        }


        private async Task ProccessMessage(IMessage message)
        {
            try
            {
                _logger.LogInformation($"QueueRequestRecived: {message.NMSCorrelationID}");

                // Support other message types 
                var textMessage = message as ITextMessage;
                var requestModel = textMessage.Text.JsonDeserialize<QueueRequestMessageModel>();
                var inputOutputRelation = string.Empty;
                if (!string.IsNullOrEmpty(CoRelationName) && message.Properties.Contains(CoRelationName))
                    inputOutputRelation = message.Properties.GetString(CoRelationName);

                using var activity = ObservabilityHelper.AddToTrace($"Q: {requestModel.Method} {requestModel.Route}");
                activity.SetActivityTag("InQueue", message.NMSDestination);

                await ProcessRequest(message.NMSCorrelationID, requestModel, inputOutputRelation, message.NMSReplyTo);

            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "ProcessMessageExc");
            }
        }

        private async Task ProcessRequest(string coRelation, QueueRequestMessageModel requestModel, string inputOutputRelation, IDestination replyto = null)
        {
            var context = RequestContextFactory.CreateContextFromQueue(requestModel);
            if (!context.Request.Headers.Any(h => h.Key == "RequestGUID"))
                context.Request.Headers.Add("RequestGUID", coRelation);
            else if (context.Request.Headers.TryGetValue("RequestGUID", out var rid) && string.IsNullOrEmpty(rid.FirstOrDefault()))
            {
                context.Request.Headers.Remove("RequestGUID");
                context.Request.Headers.Add("RequestGUID", coRelation);
            }

            using (LogContext.PushProperty(Constants.RequestId, context.Request.Headers["RequestGUID"].ToSafeString()))
            {
                using (LogContext.Push(new AddOrUpdatePropertyEnricher("RequestPath", context.Request.Path)))
                {
                    _logger.LogInformation($"QueueRequestClaim: {requestModel.Claim}");
                    if (requestModel.Claim != null)
                        if (requestModel.Claim.ToJson().Trim(' ').StartsWith('['))
                        {
                            var newClaim = requestModel.Claim.ToJson().JsonDeserialize<List<AcceptableClaims>>();
                            if (requestModel.Headers.Any(a => a.Key.ToLower() == "accesstoken"))
                                newClaim.ForEach(cl => cl.AccessToken = requestModel.Headers.FirstOrDefault(a => a.Key.ToLower() == "accesstoken").Value);
                            context.UserClaim = newClaim.ToJson();
                        }
                        else
                        {
                            var newClaim = requestModel.Claim.ToJson().JsonDeserialize<AcceptableClaims>();
                            if (requestModel.Headers.Any(a => a.Key.ToLower() == "accesstoken"))
                                newClaim.AccessToken = requestModel.Headers.FirstOrDefault(a => a.Key.ToLower() == "accesstoken").Value;
                            context.UserClaim = newClaim.ToJson();

                        }


                    await requestDelegate.Invoke(context);

                    RequestResponseModel requestResponse = (RequestResponseModel)context.RequestResponse;
                    context.Response.Headers.TryAdd("RequestId", requestResponse.RequestId);
                    context.Response.Headers.TryAdd("EsbProgressTime", requestResponse.GetProgressedDateTime().ToSafeString());
                    context.Response.Headers.TryAdd("EsbResponseDate", DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss"));

                    var queueResponse = new QueueResponseMessageModel();
                    if (requestModel.Claim == null)
                    {
                        queueResponse = new QueueResponseMessageModel
                        {
                            Body = Encoding.UTF8.GetString(context.Response.Body),
                            ContentType = context.Response.ContentType,
                            StatusCode = context.Response.StatusCode,
                            Headers = context.Response.Headers.Select(x => new Header() { Key = x.Key, Value = x.Value }).ToList(),
                        };
                    }
                    else
                    {
                        _logger.LogInformation($"QueueRequestClaim: {requestModel.Claim} - UserClaim: {context.UserClaim}");

                        queueResponse = new QueueResponseMessageModelWithClaim
                        {
                            Body = Encoding.UTF8.GetString(context.Response.Body),
                            ContentType = context.Response.ContentType,
                            StatusCode = context.Response.StatusCode,
                            Headers = context.Response.Headers.Select(x => new Header() { Key = x.Key, Value = x.Value }).ToList(),
                            Claim = requestModel.Claim,
                            TransactionClaim =
                            requestModel.Claim != null && requestModel.Claim.ToJson().Trim(' ').StartsWith('[') ?
                            (
                                !string.IsNullOrWhiteSpace(context.UserClaim) &&
                                 requestModel.Claim.ToJson().JsonDeserialize<List<AcceptableClaims>>().ToJson() != context.UserClaim.JsonDeserialize<List<AcceptableClaims>>().ToJson() ?
                                 context.UserClaim.JsonDeserialize<object>() : null
                             ) :
                             (!string.IsNullOrWhiteSpace(context.UserClaim) && requestModel.Claim.ToJson().JsonDeserialize<AcceptableClaims>().ToJson() != context.UserClaim.JsonDeserialize<AcceptableClaims>().ToJson()
                              ? context.UserClaim.JsonDeserialize<object>() : null),
                        };
                    }

                    if (IsBatch)
                        return;

                    if (replyto == null)
                    {
                        if (string.IsNullOrWhiteSpace(ProducerQueueNameOrPrefix))
                            return;
                        else
                        {
                            var destination = ProducerHandler.CreateDestination(ProducerQueueNameOrPrefix);
                            await SendReply(queueResponse, coRelation, inputOutputRelation, destination);
                            return;
                        }
                    }

                    var calculatedDestination = GetDestination(replyto);
                    if (calculatedDestination != null)
                        await SendReply(queueResponse, coRelation, inputOutputRelation, calculatedDestination);
                }
            }
        }
        public class AcceptableClaims
        {
            public string TransactionId { get; set; }
            public string FileName { get; set; }
            public object OtherData { get; set; }
            public string AccessToken { get; set; }
        }

        private async Task SendReply(QueueResponseMessageModel responseMessage, string coRelationId, string inputOutputRelation, IDestination replyto)
        {
            var replyModel = new QueueReplyMessage
            {
                NMSCorrelationID = coRelationId,
                RequestId = coRelationId,
                ReplyMessage = responseMessage.ToJson(),
                DeliveryMode = MsgDelivery,
                NMSReplyTo = replyto
            };
            if (!string.IsNullOrEmpty(inputOutputRelation))
                replyModel.Properties = new List<ActiveMqProperty> { new ActiveMqProperty() { Name = CoRelationName, Type = ActiveMqPropertyType.String, Value = inputOutputRelation } };

            await ProducerHandler.ReplyToQueue(replyModel);
        }

        private IDestination GetDestination(IDestination replyto)
        {
            if (string.IsNullOrWhiteSpace(ProducerQueueNameOrPrefix))
                return replyto;

            var replytoStr = replyto.ToString().Trim().Replace("queue://", "");

            if (replytoStr.ToLower().StartsWith(ProducerQueueNameOrPrefix.ToLower()))
                return replyto;

            _logger.LogWarning($"Mismatch replyTo queuename : {replytoStr} with prefix: {ProducerQueueNameOrPrefix}");
            return null;
        }

        private async Task ProcessMessages(List<IMessage> messages)
        {
            try
            {
                if (messages == null || !messages.Any())
                {
                    _logger.LogDebug($"StartProcessOfBatchMessageFromQueue:{ConsumerQueueName},withCountOf 0");
                    return;
                }
                _logger.LogDebug($"StartProcessOfBatchMessageFromQueue:{ConsumerQueueName},withCountOf {messages.Count}");
                var requestModel = new QueueRequestMessageModel();
                var listBody = new List<JObject>();
                string corelationId = string.Empty;
                var allCorelationIdsBuilder = new StringBuilder();
                string inputOutputRelation = string.Empty;

                foreach (var message in messages)
                {
                    var textmessage = message as ITextMessage;
                    var currentBody = textmessage.Text.JsonDeserialize<QueueRequestMessageModel>();
                    allCorelationIdsBuilder.Append(!string.IsNullOrEmpty(message.NMSCorrelationID) ?
                            $"{message.NMSCorrelationID};" : "msg has not CoId;");

                    if (message == messages.First())
                    {
                        requestModel = currentBody;
                        corelationId = !string.IsNullOrEmpty(message.NMSCorrelationID) ?
                            message.NMSCorrelationID : Guid.NewGuid().ToString("N");

                        if (!string.IsNullOrEmpty(CoRelationName) && message.Properties.Contains(CoRelationName))
                            inputOutputRelation = message.Properties.GetString(CoRelationName);
                    }
                    listBody.Add(JObject.Parse(currentBody.Body.ToJson()));

                    if (AckStrategy == AcknowledgementStrategy.Before)
                        message.Acknowledge();
                }
                requestModel.Body = listBody;

                nodeControlManager.IncreaseRequestCount(nodeRequestCounterConsumerConnections[ConsumerQueueName], ConsumerQueueName, messages.Count);

                _logger.LogInformation($"All CoIds for Batch Messages WithFirstCoId: {corelationId} is: {allCorelationIdsBuilder.ToString()}");
                await ProcessRequest(corelationId, requestModel, inputOutputRelation);

                if (AckStrategy == AcknowledgementStrategy.After)
                    messages?.ForEach(message => message.Acknowledge());

                nodeControlManager.DecreaseRequestCount(nodeRequestCounterConsumerConnections[ConsumerQueueName], ConsumerQueueName, messages.Count);
            }
            catch (Exception ex)
            {
                if (AckStrategy == AcknowledgementStrategy.After)
                    messages?.ForEach(message => message.Acknowledge());
                _logger.LogError(ex, $"ExceptionInBatchingMessagesWithFirstCoId: {messages.FirstOrDefault()?.NMSCorrelationID}");
            }
        }
        #endregion
    }
}
