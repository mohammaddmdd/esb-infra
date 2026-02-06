using ServiceBus.QueueProvider.Contract.IBM;
using IBM.XMS;
using IBMProxy.Queues;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using System.Collections.Concurrent;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business;
using IBMProxy.Queues.HelperHandlers;
using IBMProxy.Queues.CBModels;
using ServiceBus.ApiGateway.Core.Business.Options;
using IBMProxy.Configs;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Data;
using IBMProxy.Jobs.ESB;
using ServiceBus.ORMProvider.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace IBMProxy
{
    public abstract class ProxyQueueHandler : IDisposable
    {
		#region propertis & constructors
		private readonly NodeControlManager _nodeControlManager;
		private readonly ESBAcceptedCodes _esbAcceptedCodes;

		private readonly IIBMMessagingSterategyFactory _IBMMessagingSterategyFactory;
        private readonly IHandlerFinder _handlerFinder;

        protected IIBMMessagingSterategy _sourceProducer;
        protected IIBMMessagingSterategy _sourceconsumer;
        protected int _sourceDeliveryMode;
        protected string _sourceProducerQueueName;
        protected string _sourceConsumerQueueName;
        protected string _sourceCorelationName;

        private IIBMMessagingSterategy _centralBankProducer;
        private IIBMMessagingSterategy _centralBankConsumer;
        private int _centralBankDeliveryMode;
        private string _centralBankProducerQueueName;
        private string _centralBankCorelationName;
        private string _centralBankConsumerQueueName;

        protected SourceType _sourceType;
        protected string _serviceName;
        protected ILogger Logger;

		protected DbConnectionOptions _dbConnectionOptions;
		private readonly ESBJobOptions _ESBJobOptions;
		private readonly IDataBaseEngineHandler _dataBaseEngineHandler;


		protected ProxyQueueHandler(IIBMMessagingSterategyFactory iBMMessagingSterategyFactory, 
			IHandlerFinder handlerFinder, ILogger logger, NodeControlManager nodeControlManager,
			DbConnectionOptions dbConnectionOptions, ESBAcceptedCodes esbAcceptedCodes, IDataBaseEngineHandler dataBaseEngineHandler, ESBJobOptions eSBJobOptions)
		{
			_IBMMessagingSterategyFactory = iBMMessagingSterategyFactory;
			_handlerFinder = handlerFinder;
			Logger = logger;
			_nodeControlManager = nodeControlManager;
			_dbConnectionOptions = dbConnectionOptions;
			_esbAcceptedCodes = esbAcceptedCodes;
			_dataBaseEngineHandler = dataBaseEngineHandler;
			_ESBJobOptions = eSBJobOptions;
		}
		#endregion

		public bool CreateProxyQueue(ProxyQueue proxyQueue)
		{
			_serviceName = proxyQueue.ServiceName;
			if (CreateCentralBankProducer(proxyQueue))
				if (CreateCentralBankConsumer(proxyQueue))
					return true;

			return false;

			//CreateSourceProducer(proxyQueue);
			//CreateSourceConsumer(proxyQueue);
		}

		#region OnMessages
		private void OnCBMessage(object messageObj)
		{
			try
			{
				var message = (IMessage)messageObj;
				using (LogContext.PushProperty(Constants.RequestId, message.JMSCorrelationID))
				{
					var requestKey = $"{_serviceName}_{_centralBankConsumerQueueName}";
					ConcurrentStack<bool> nodeRequestCounter = new();
					_nodeControlManager.RegisterCounter(nodeRequestCounter, RequestType.Queue, requestKey);

					if (_nodeControlManager.IsProcessingLocked())
					{
						Logger.LogInformation($"ProxyQueueHandler - OnCBMessage. Locked");
						return;
					}
					
					_nodeControlManager.IncreaseRequestCount(nodeRequestCounter, requestKey);
					
					var content = ExtractMsgContent(message, nodeRequestCounter, requestKey);
					if (string.IsNullOrEmpty(content))
						return;
					

					try 
					{
                        DbRequestModel request = null;
						if (MQMsgHelper.IsInESBCodes(content, Logger, _esbAcceptedCodes.codes))
                            request = SaveMsgInESBDbWithDapper(content, message.JMSCorrelationID);
						else
                            request = SaveMsgInCoreDbWithDapper(content, message.JMSCorrelationID);

                        if (request == null)
                        {
                            Logger.LogError($"failed to create dapper command. coId :{message.JMSMessageID}, content : {content}");
                            _nodeControlManager.DecreaseRequestCount(nodeRequestCounter, requestKey);
                            return;
                        }

                        var result = _dataBaseEngineHandler.ComputeAsync(request).GetAwaiter().GetResult(); 
                        if (result.IsSuccess && result.State == QueueResponseState.Success)
                            message.Acknowledge();
                        else
                            Logger.LogError($"failed to save msg in db. coId :{message.JMSMessageID}, content : {content}");

					}
					
					catch (Exception ex)
					{
						//todo: retry
						Logger.LogError(ex, $"can NOT process cb msg. srvName:{_serviceName}, q:{_sourceConsumerQueueName}. coId :{message.JMSCorrelationID}, msg : {content}. ex.msg : {ex.Message}");
					}
					finally
					{
                        _nodeControlManager.DecreaseRequestCount(nodeRequestCounter, requestKey);
                    }
				}
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $"ex on process cb msg. src: {this.GetTypeAsString()}. srvName:{_serviceName}, q:{_centralBankConsumerQueueName}. ex.msg : {ex.Message}");
			}
		}

		#endregion

		#region Private, abstract & protected methods

		public bool Send(string content, string coId)
		{
			Logger.LogInformation($"try to send {GetTypeAsString()} msg");
			var result = _centralBankProducer.SendToProducerQueueName(CreateMessage(coId, content, _centralBankDeliveryMode,_centralBankProducerQueueName));
			Logger.LogInformation($"sending {GetTypeAsString()} msg finished");
			return result;
		}

		private string ExtractMsgContent(IMessage message, ConcurrentStack<bool> nodeRequestCounter, string requestKey)
		{
			var content = "";
			try
			{
				content = GetMessageContent(message);
				if (string.IsNullOrEmpty(content))
				{
					Logger.LogError($"Invalid Content from cb. srvName:{_serviceName}, q:{_centralBankConsumerQueueName}. coId :{message.JMSCorrelationID}");
					message.Acknowledge();
					_nodeControlManager.DecreaseRequestCount(nodeRequestCounter, requestKey);
				}
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $"can NOT deserialize message Content from cb. srvName:{_serviceName}, q:{_centralBankConsumerQueueName}. coId :{message.JMSCorrelationID}, msg : {content}. ex.msg : {ex.Message}");
				message.Acknowledge();
				_nodeControlManager.DecreaseRequestCount(nodeRequestCounter, requestKey);
			}
			return content;
		}

		private DbRequestModel SaveMsgInESBDbWithDapper(string content, string correlationID)
		{
			return BuildInserStateRecord(correlationID, content, "ESBDB");
			
		}


		private DbRequestModel SaveMsgInCoreDbWithDapper(string content, string correlationID)
		{
			//BuildInserStateRecord(content, correlationID, "ESBDB");
			return null;
		}


		public DbRequestModel BuildInserStateRecord(string CoId, string msg, string connectionName)
		{
			var command = $@"INSERT INTO CB_TO_PROXY (ID, CORRELATION_ID, MESSAGE, INSERT_DATE) 
								VALUES (CB_TO_PROXY_SEQ.NEXTVAL,'{CoId}', '{msg}' , SYSDATE)";

			return new DbRequestModel(
				"",
				"oracle",
				"dapper",
				connectionName,
				CommandType.Text,
				DbCommandOperator.ExecuteAsync.ToString(),
				command,
				_ESBJobOptions.DbCallTimeOut,
				null,
				null,
				null,
				_ESBJobOptions.DbCallMaxRetryCount,
				false,
				null
			);
		}

		private bool CreateCentralBankConsumer(ProxyQueue proxyQueue)
		{
			var cbConsumerCreationResult = CreateConsumer(proxyQueue.ProxyCentralBank, OnCBMessage);
			if (!cbConsumerCreationResult.isCreated || cbConsumerCreationResult.handler == null)
			{
				Logger.LogError($"failed to create cb consumer. srvName:{_serviceName}, q:{proxyQueue.ProxyCentralBank.InBondQueueName}");
				return false;
			}

			_centralBankConsumer = cbConsumerCreationResult.handler;
			_centralBankConsumerQueueName = proxyQueue.ProxyCentralBank.InBondQueueName;
			_sourceType = proxyQueue.SourceType;
			return true;
		}

		private bool CreateCentralBankProducer(ProxyQueue proxyQueue)
		{
			var cbProducerCreationResult = CreateProducer(proxyQueue.ProxyCentralBank);
			if (!cbProducerCreationResult.isCreated || cbProducerCreationResult.handler == null)
			{
				Logger.LogError($"failed to create cb producer. srvName:{_serviceName}, q:{proxyQueue.ProxyCentralBank.OutBondQueueName}");
				return false;
			}
			_centralBankProducer = cbProducerCreationResult.handler;
			_centralBankDeliveryMode = (int)proxyQueue.ProxyCentralBank.In_MQIA_DEF_PERSISTENCE;
			_centralBankProducerQueueName = proxyQueue.ProxyCentralBank.OutBondQueueName;
			_centralBankCorelationName = proxyQueue.ProxyCentralBank.CorrellationName;
			return true;
		}

		protected abstract string GetTypeAsString();
        private IBMReplyMessage CreateMessage(string correlationID, string messageContent, int deliveryMode, string qname)
        {
            var replyModel = new IBMReplyMessage
            {
                CorrelationID = correlationID,
                RequestId = correlationID,
                Message = messageContent,
                DeliveryMode = deliveryMode,
                ReplyToStr = qname
            };

            return replyModel;
        }

        private (bool isCreated, IIBMMessagingSterategy handler) CreateProducer(IBMQueue queue) 
        {
            var config = CreateProducerConfig(queue);
            var handler = _IBMMessagingSterategyFactory.Create(config.ConnectionConfig);
            var isCreated = handler.CreateProducer(
                new IBMConfig
                {
                    QueueName = config.Queuename,
                    AckMode = (int)config.AckMode,
                    CorrellationName = queue.CorrellationName,
                });

            return (isCreated, handler);
        }

        private (bool isCreated, IIBMMessagingSterategy handler) CreateConsumer(IBMQueue queue, Action<object> OnMessage)
        {
            var config = CreateConsumerIbmConfig(queue);
            var handler = _IBMMessagingSterategyFactory.Create(CreateConsumerConnectionConfig(queue));
            return (handler.CreateConsumer(config, OnMessage), handler);
        }

        private string GetInputOutputRelation(string corelationName, IMessage message)
        {
            var inputOutputRelation = string.Empty;

            if (!string.IsNullOrEmpty(corelationName) && message.PropertyExists(corelationName))
                inputOutputRelation = message.GetStringProperty(corelationName);

            return inputOutputRelation;
        }

        private string GetMessageContent(IMessage message)
        {
            try
            {
                var textMessage = message as ITextMessage;
                return textMessage.Text;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"can not extract msg. ex.msg:{ex.Message}");
                return string.Empty;
            }
        }

        #region Creation Configs
        private IncomingProducer_IBMConfig CreateProducerConfig(IBMQueue queue)
        {
            return new IncomingProducer_IBMConfig()
            {
                Queuename = queue.OutBondQueueName,
                AckMode = queue.AcknowledgementMode,
                DeliveryMode = (int)queue.Out_MQIA_DEF_PERSISTENCE,
                ConnectionConfig = new IBMConnectionConfig
                {
                    Queuename = queue.OutBondQueueName,
                    ConnectionString = queue.OutEndPointAddress,
                    Username = queue.OutUserName,
                    Password = queue.OutPassword,
                    ChannelName = queue.OutChannel,
                    QueueManagername = queue.OutQueueManager,
                    ConnectOptionsProperty = (int)queue.Out_CONNECT_OPTIONS_PROPERTY,
                    MQIA_DEF_PERSISTENCE = (int)queue.Out_MQIA_DEF_PERSISTENCE,
                    MQIA_Q_Type = (int)queue.Out_MQIA_Q_Type,
                    TransportProperty = queue.OutTransportProperty,
                    CipherSpec = queue.OutCipherSuite,
                    KeyRepository = queue.OutKeyRepository,
                    ClientReconnectTimeout = queue.OutClientReconnectTimeout,
                    AsyncExceptions = (int)queue.OutAsyncExceptions,
                    MaxReconnectionRetryCount = queue.OutMaxReconnectionRetryCount,
                    ClientReconnect = queue.OutClientReconnect
                },
            };
        }

        private IBMConfig CreateConsumerIbmConfig(IBMQueue queue)
        {
            return new IBMConfig
            {
                AckMode = (int)queue.AcknowledgementMode,
                QueueName = queue.InBondQueueName,
                MaxIncomingRequest = queue.MaxIncomingRequestCount,
                IncommingCheckInterval = queue.MaxIncomingRequestCheckingInterval,
                IsBatch = queue.IsBatch,
                MaxCount = queue.MaxCount,
                MaxTime = queue.MaxTime,
                ConsumerConcurrentCount = queue.ConcurrentConsumerCount,
                QueueId = queue.Id.ToString(),
                AcknowledgementStrategy = queue.AcknowledgementStrategy,
                CorrellationName = queue.CorrellationName,
                MaxReconnectionRetryCount = queue.InMaxReconnectionRetryCount,
            };
        }

        private IBMConnectionConfig CreateConsumerConnectionConfig(IBMQueue queue)
        {
            return new IBMConnectionConfig
            {
                Queuename = queue.InBondQueueName,
                ConnectionString = queue.InEndPointAddress,
                Username = queue.InUserName,
                Password = queue.InPassword,
                QueueManagername = queue.InQueueManager,
                ChannelName = queue.InChannel,
                ConnectOptionsProperty = (int)queue.In_CONNECT_OPTIONS_PROPERTY,
                MQIA_DEF_PERSISTENCE = (int)queue.In_MQIA_DEF_PERSISTENCE,
                MQIA_Q_Type = (int)queue.In_MQIA_Q_Type,
                TransportProperty = queue.InTransportProperty,
                CipherSpec = queue.InCipherSuite,
                KeyRepository = queue.InKeyRepository,
                ClientReconnectTimeout = queue.InClientReconnectTimeout,
                AsyncExceptions = (int)queue.InAsyncExceptions,
                MaxReconnectionRetryCount = queue.InMaxReconnectionRetryCount,
                ClientReconnect = queue.InClientReconnect,
            };
        }
		#endregion

		#endregion

		public void Dispose()
		{

			_sourceProducer?.Dispose();
			_sourceconsumer?.Dispose();

			_centralBankProducer?.Dispose();
			_centralBankConsumer?.Dispose();
		}

		#region commented Section

		//private void SaveMsgInESBDbWithEF(string content, string correlationID)
		//{
		//	var connectionString = _dbConnectionOptions.OracleConnections["ESBDB"].ConnectionString;

		//	using (var context = new ESB_SatnaContext(connectionString))
		//	{
		//		context.CBToProxies.Add(new CBToProxy
		//		{
		//			Id = Guid.NewGuid().ToString(),
		//			CorellationId = correlationID,
		//			Message = content,
		//			InsertDate = DateTime.Now
		//		});

		//		context.SaveChanges();
		//	}
		//}

		//private void SaveMsgInCoreDbWithEF(string content, string correlationID)
		//{
		//	var connectionString = _dbConnectionOptions.OracleConnections["CoreDB"].ConnectionString;

		//	using (var context = new Core_SatnaContext(connectionString))
		//	{
		//		context.CBToProxies.Add(new EF.Core.Models.CBToProxy
		//		{
		//			Id = Guid.NewGuid().ToString(),
		//			CorellationId = correlationID,
		//			Message = content,
		//			InsertDate = DateTime.Now
		//		});

		//		context.SaveChanges();
		//	}
		//}


		//public async Task Save(string msgContent, string corellationId)
		//{
		//	try
		//	{
		//		var @params = new List<object>
		//		{
		//			new
		//			{
		//				Id = Guid.NewGuid().ToString(),
		//				CorellationId = corellationId,
		//				InsertDate = DateTime.Now,
		//				Message = msgContent
		//			}
		//		};

		//		var command = BuildHistoryCommand(@params);
		//		_ = await _dataBaseEngineHandler.ComputeAsync(command);
		//	}
		//	catch (Exception ex)
		//	{

		//		Logger.LogError(ex, $"Can NOT add msg to db - corellationId :{corellationId} - msgContent: {msgContent} -{ex.Message}.");
		//	}

		//}

		//private DbRequestModel BuildHistoryCommand(List<object> paramList)
		//{
		//	return new DbRequestModel(
		//		null,//todo: req or corelationId
		//		"oracle",
		//		OrmType.Dapper.ToString(),
		//		"ESBDB",
		//		CommandType.Text,
		//		DbCommandOperator.ExecuteAsyncList.ToString(),
		//		GetCommandText(),
		//		120,
		//		null,
		//		null,
		//		null,
		//		2,
		//		useSingletonConnection: true,
		//		paramList
		//	  )
		//	{ UseInternalConnectionPool = false };
		//}

		//private string GetCommandText()
		//{

		//	return
		//	$@"INSERT INTO dbo.CBTOPROXY
		//          (Id,CorellationId,InsertDate,Message)
		//          VALUES
		//          (:Id, :CorellationId, :InsertDate, :Message)";

		//}


		//private void OnSourceMessage(object messageObj)
		//{
		//	if (_centralBankProducer == null) return;

		//	try
		//	{
		//		var message = (IMessage)messageObj;
		//		using (LogContext.PushProperty(Constants.RequestId, message.JMSCorrelationID))
		//		{
		//			var requestKey = $"{_serviceName}_{_sourceConsumerQueueName}";

		//			ConcurrentStack<bool> nodeRequestCounter = new();
		//			_nodeControlManager.RegisterCounter(nodeRequestCounter, RequestType.Queue, requestKey);

		//			if (_nodeControlManager.IsProcessingLocked())
		//			{
		//				Logger.LogInformation($"ProxyQueueHandler - OnSourceMessage. Locked");
		//				return;

		//			}


		//			var refrenceId = "";
		//			var content = "";
		//			_nodeControlManager.IncreaseRequestCount(nodeRequestCounter, requestKey);
		//			try
		//			{
		//				content = GetMessageContent(message);
		//				if (string.IsNullOrEmpty(content))
		//				{
		//					Logger.LogError($"Invalid Content. error on reciving msg from {this.GetTypeAsString()}. srvName:{_serviceName}, q:{_sourceConsumerQueueName}. coId :{message.JMSCorrelationID}");
		//					message.Acknowledge();
		//					_nodeControlManager.DecreaseRequestCount(nodeRequestCounter, requestKey);
		//					return;
		//				}

		//				refrenceId = MQMsgHelper.GetRefId(content, Logger);
		//				if (string.IsNullOrWhiteSpace(refrenceId))
		//				{
		//					Logger.LogError($"failed to extract refId from msg. content: {content}");
		//					message.Acknowledge();
		//					_nodeControlManager.DecreaseRequestCount(nodeRequestCounter, requestKey);
		//					return;
		//				}
		//			}
		//			catch (Exception ex)
		//			{
		//				Logger.LogError(ex, $"can NOT deserialize message Content. src: {this.GetTypeAsString()}. srvName:{_serviceName}, q:{_sourceConsumerQueueName}. coId :{message.JMSCorrelationID}, msg : {content}. ex.msg : {ex.Message}");
		//				message.Acknowledge();
		//				_nodeControlManager.DecreaseRequestCount(nodeRequestCounter, requestKey);
		//				return;
		//			}

		//			try
		//			{
		//				_BackendCacheService.AddOrUpdateIBMProxyReference($"{_serviceName}_{refrenceId}", GetTypeAsString(), GetExpiration()).GetAwaiter().GetResult();
		//				_centralBankProducer.SendToProducerQueueName(CreateMessage(message, content, _centralBankDeliveryMode, _centralBankProducerQueueName, _centralBankCorelationName));
		//				_nodeControlManager.DecreaseRequestCount(nodeRequestCounter, requestKey);
		//				message.Acknowledge();
		//			}
		//			catch (Exception ex)
		//			{
		//				//todo: retry?
		//				_nodeControlManager.DecreaseRequestCount(nodeRequestCounter, requestKey);
		//				Logger.LogError(ex, $"can NOT process msg. src: {this.GetTypeAsString()}. srvName:{_serviceName}, q:{_sourceConsumerQueueName}. coId :{message.JMSCorrelationID}, msg : {content}. ex.msg : {ex.Message}");
		//			}
		//		}
		//	}
		//	catch(Exception ex)
		//	{
		//		Logger.LogError(ex, $"ex on process src msg. src: {this.GetTypeAsString()}. srvName:{_serviceName}, q:{_sourceConsumerQueueName}. ex.msg : {ex.Message}");
		//	}

		//}


		//private void CreateSourceConsumer(ProxyQueue proxyQueue)
		//{
		//	var sourceConsumerCreationResult = CreateConsumer(proxyQueue.SourceQueue, OnSourceMessage);
		//	if (!sourceConsumerCreationResult.isCreated || sourceConsumerCreationResult.handler == null)
		//	{
		//		Logger.LogError($"failed to create {this.GetTypeAsString()} consumer. srvName:{_serviceName}, q:{proxyQueue.SourceQueue.InBondQueueName}");
		//		return;
		//	}
		//	_sourceconsumer = sourceConsumerCreationResult.handler;
		//	_sourceConsumerQueueName = proxyQueue.SourceQueue.InBondQueueName;
		//}

		//private void CreateSourceProducer(ProxyQueue proxyQueue)
		//{
		//	var sourceProducerCreationResult = CreateProducer(proxyQueue.SourceQueue);
		//	if (!sourceProducerCreationResult.isCreated || sourceProducerCreationResult.handler == null)
		//	{
		//		Logger.LogError($"failed to create {this.GetTypeAsString()} producer. srvName:{_serviceName}, q:{proxyQueue.SourceQueue.OutBondQueueName}");
		//		return;
		//	}
		//	_sourceProducer = sourceProducerCreationResult.handler;
		//	_sourceDeliveryMode = (int)proxyQueue.SourceQueue.In_MQIA_DEF_PERSISTENCE;
		//	_sourceProducerQueueName = proxyQueue.SourceQueue.OutBondQueueName;
		//	_sourceCorelationName = proxyQueue.SourceQueue.CorrellationName;
		//}

		//private void SendMsg(ProxyQueueHandler handler, IMessage message, string content, string refId)
		//      {
		//          handler.Send(message, content);
		//          _BackendCacheService.RemoveIBMProxyReference(refId).GetAwaiter().GetResult();
		//          message.Acknowledge();
		//          return;
		//      }



		//private TimeSpan GetExpiration()
		//{
		//    return new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1, 0, 1, 0).Subtract(DateTime.Now);
		//}

		#endregion
	}
}
