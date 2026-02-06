using Apache.NMS;
using Apache.NMS.ActiveMQ;
using Apache.NMS.ActiveMQ.Commands;
using Apache.NMS.Util;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.QueueProvider.Exceptions;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using ServiceBus.QueueProvider.Observability;
using Spring.Messaging.Nms.Connections;
using Spring.Messaging.Nms.Support;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider
{
	public class ActiveMqDynamicHandler : NmsAccessor, IActiveMqDynamicHandler
	{
		#region properties & constructors

		private readonly QueueConfiguration _options;
		private readonly ILogger<ActiveMqDynamicHandler> _logger;
		readonly Mutex connectionMutex = new Mutex();
		readonly Mutex consumerMutex = new Mutex();
		readonly Mutex destinationMutex = new Mutex();
		readonly Mutex producerMutex = new Mutex();
		readonly Mutex sessionMutex = new Mutex();

		public ActiveMqDynamicHandler(ILogger<ActiveMqDynamicHandler> logger, QueueConfiguration options)
		{
			_logger = logger;
			ResponseBuffer = new ConcurrentDictionary<string, IAsyncMessageHelper>();
			_options = options;
		}
		private string clientId;
		private TimeSpan recoveryInterval = new TimeSpan(0, 0, 0, 1, 0);
		private TimeSpan maxRecoveryTime = new TimeSpan(0, 0, 2, 0);
		private AcknowledgementMode ackMode;
		private IMemoryCache memoryCache;
		private IConnection sharedConnection;
		private string shareConnecionSring = "";
		public string ShareConnecionName { get; set; } = "";
		private string multiConsumerQueueName;
		private int maxRetryOnExepion = 1;
		private int retryOnExepion = 0;
		private static CancellationTokenSource tokenSource = new CancellationTokenSource();
		private CancellationToken token = tokenSource.Token;

		public ConcurrentDictionary<string, int> concurrenRetriesOnExepion = new ConcurrentDictionary<string, int>();
		public ConcurrentDictionary<string, IMessageProducer> MessageProducers { get; set; } = new ConcurrentDictionary<string, IMessageProducer>();
		public ConcurrentDictionary<string, IMessageConsumer> MessageConsumers { get; set; } = new ConcurrentDictionary<string, IMessageConsumer>();
		public ConcurrentDictionary<string, MessageListener> MessageConsumerListener { get; set; } = new ConcurrentDictionary<string, MessageListener>();
		public ConcurrentDictionary<string, IDestination> MessageDestinations { get; set; } = new ConcurrentDictionary<string, IDestination>();
		public ConcurrentDictionary<string, ISession> Sessions { get; set; } = new ConcurrentDictionary<string, ISession>();
		public ConcurrentDictionary<string, IConnection> Connections { get; set; } = new ConcurrentDictionary<string, IConnection>();
		public ConcurrentDictionary<string, Task> ProducerHealthChecks { get; set; } = new ConcurrentDictionary<string, Task>();
		public ConcurrentDictionary<string, IAsyncMessageHelper> ResponseBuffer { get; set; }

		public IMemoryCache MemoryCache
		{
			set { memoryCache = value; }
		}

		public AcknowledgementMode AckMode
		{
			set { ackMode = value; }
		}

		public string ClientId
		{
			set { clientId = value; }
			get { return clientId; }
		}

		//public bool IsRunning => sharedConnection != null && sharedConnection.IsStarted;

		public TimeSpan RecoveryInterval
		{
			set { recoveryInterval = value; }
		}

		public TimeSpan MaxRecoveryTime
		{
			set { maxRecoveryTime = value; }
		}

		public int MaxRetryOnExepion
		{
			set { maxRetryOnExepion = value; }
		}

		#endregion

		#region NewFeature

		private Task CreateProducerHealthCheck(string name)
		{
			_logger.LogDebug($"Initializing CreateProducerHealthCheck. QName: {name}");
			var healthCheckTask = Task.Run(async () =>
			{
				bool isRunning = true;
				while (isRunning)
				{
					await Task.Delay((int)TimeSpan.FromSeconds(_options.ProducerHealthCheckInterval).TotalMilliseconds);
					if (sharedConnection?.IsStarted == true)
					{
						await SendAsync(new QueueMessage()
						{
							ClientId = 1,
							CoRelationId = $"HealthCheck@{name}",
							CreateDateTime = DateTime.Now,
							DataKind = 0,
							DataKindName = "HealthCheck",
							MsgPriority = MsgPriority.Highest,
							Properties = new List<ActiveMqProperty>() { new ActiveMqProperty() { Name = "IsHealthCheck", Type = ActiveMqPropertyType.Bool, Value = true } },
							QueueName = name,
							TimeOut = TimeSpan.FromSeconds(_options.ProducerHealthCheckInterval),
							TimeToLive = TimeSpan.FromSeconds(_options.ProducerHealthCheckInterval - 1)

						});
					}
					else
					{
						isRunning = false;
						_logger.LogWarning("SharedConnection is Not Started yet");
					}
				}
			}, token);
			ProducerHealthChecks.TryAdd(name, healthCheckTask);
			_logger.LogDebug($"CreateProducerHealthCheck finished. QName: {name}");

			return healthCheckTask;
		}

		public bool IsRunning(string nameWithIndex)
		{
			Connections.TryGetValue(nameWithIndex, out var connetion);
			if (connetion == null || !connetion.IsStarted)
				return false;

			return true;
		}

		public void CreateShareConnection(string connectionString, string username, string password, bool enableDistributionConsumers = false, string nameWithIndex = "")
		{
			shareConnecionSring = connectionString;
			ConnectionFactory = new ConnectionFactory(connectionString)
			{
				CopyMessageOnSend = false,
				AsyncSend = true,
				UserName = username,
				Password = password
			};

			var connection = CreateSharedConnection(enableDistributionConsumers, nameWithIndex);

			if (connection == null || !connection.IsStarted)
				throw new RecoveryTimeExceededException($"Could not recover active connection after MaxRetryTime, connectionString: {connectionString}");
		}

		//protected override IConnection CreateConnection()
		//{
		//    if (ConnectionFactory == null)
		//    {
		//        ConnectionFactory = new ConnectionFactory(_options.ConnectionUri)
		//        {
		//            CopyMessageOnSend = false,
		//            AsyncSend = true,
		//            UserName = _options.QueueUserName,
		//            Password = _options.QueuePassWord
		//        };
		//    }

		//    return base.CreateConnection();
		//}

		private IConnection CreateSharedConnection(bool enableDistributionConsumers = false, string nameWithIndex = "")
		{
			if (!enableDistributionConsumers)
			{
				var connecionName = string.IsNullOrWhiteSpace(ShareConnecionName) ? "" : $"connectionName : {ShareConnecionName} -";
				try
				{
					_logger.LogDebug($"Try to create Amq SharedConnection. {connecionName} connectionString: {shareConnecionSring}");

					connectionMutex.WaitOne();
					if (sharedConnection == null || sharedConnection?.IsStarted != true)
					{
						if (sharedConnection != null)
						{
							NmsUtils.CloseConnection(sharedConnection);
							sharedConnection.Close();
							sharedConnection.Dispose();
							sharedConnection = null;
						}

						sharedConnection = CreateConnection();

						if (ClientId != null)
							sharedConnection.ClientId = ClientId;

						sharedConnection.ExceptionListener += OnException;
						sharedConnection.Start();
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, $"CreateSharedConnection failed.{connecionName} connecionString: {shareConnecionSring}");
					NmsUtils.CloseConnection(sharedConnection);
				}
				finally
				{
					connectionMutex.ReleaseMutex();
				}
				_logger.LogDebug($"create Amq SharedConnection finished.{connecionName} connectionString: {shareConnecionSring}");

				return sharedConnection;
			}
			else
			{
				IConnection connection = null;
				try
				{
					_logger.LogDebug($"Try to create Amq connection - DistributionConsumers. connetionId:{nameWithIndex}");
					connectionMutex.WaitOne();

					var conn = Connections.FirstOrDefault(s => s.Key == nameWithIndex);
					if (conn.Value == null || conn.Value?.IsStarted != true)
					{
						if (conn.Value != null)
						{
							NmsUtils.CloseConnection(conn.Value);
							conn.Value.Close();
							conn.Value.Dispose();
							Connections.TryRemove(nameWithIndex, out IConnection connRemove);
						}

						connection = CreateConnection();

						if (ClientId != null)
							connection.ClientId = ClientId;

						var exceptionHandler = new ConnectionExceptionHandler() { ConnectionId = nameWithIndex, activeMqDynamicHandler = this };
						connection.ExceptionListener += exceptionHandler.OnExceptionDistributionConsumers;

						connection.Start();

						Connections.TryAdd(nameWithIndex, connection);
					}
					else
					{
						connection = conn.Value;
					}
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, $"CreateConnection failed - DistributionConsumers. connetionId:{nameWithIndex}");
					NmsUtils.CloseConnection(connection);
				}
				finally
				{
					connectionMutex.ReleaseMutex();
				}
				_logger.LogDebug($"create Amq connection finished - DistributionConsumers. connecionId:{nameWithIndex}");

				return connection;
			}
		}

		public void CreateConsumer(string name, MessageListener messageListener)
		{
			_logger.LogDebug($"Try to CreateConsumer. Name: {name}.");

			try
			{
				consumerMutex.WaitOne();
				Sessions.TryGetValue(name, out var session);
				if (session == null)
					session = CreateSession(name, ackMode);

				var consumer = session.CreateConsumer(SessionUtil.GetDestination(session, name));
				consumer.Listener += messageListener;
				MessageConsumerListener.TryAdd(name, messageListener);
				MessageConsumers.TryAdd(name, consumer);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "CreateConsumer failed.");
			}
			finally
			{
				consumerMutex.ReleaseMutex();
			}
			_logger.LogDebug($"CreateConsumer finished. Name: {name}.");

		}

		public void CreateConsumer(string name, MessageListener messageListener, string nameWithIndex, bool enableDistributionConsumers = false)
		{
			_logger.LogDebug($"Try to CreateConsumer. Name: {nameWithIndex}.");

			try
			{
				multiConsumerQueueName = name;
				consumerMutex.WaitOne();
				Sessions.TryGetValue(nameWithIndex, out var session);
				if (session == null)
					session = CreateSession(nameWithIndex, ackMode, enableDistributionConsumers);

				var consumer = session.CreateConsumer(SessionUtil.GetDestination(session, name));
				consumer.Listener += messageListener;
				MessageConsumerListener.TryAdd(nameWithIndex, messageListener);
				MessageConsumers.TryAdd(nameWithIndex, consumer);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "CreateConsumer failed.");
			}
			finally
			{
				consumerMutex.ReleaseMutex();
			}
			_logger.LogDebug($"CreateConsumer finished. Name: {nameWithIndex}.");

		}

		public IMessageConsumer CreateConsumer(string name)
		{
			_logger.LogDebug($"Try to CreateConsumer. Name: {name}.");
			IMessageConsumer consumer = null;
			try
			{
				consumerMutex.WaitOne();
				Sessions.TryGetValue(name, out var session);
				if (session == null)
					session = CreateSession(name, ackMode);

				consumer = session.CreateConsumer(SessionUtil.GetDestination(session, name));
				MessageConsumers.TryAdd(name, consumer);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "CreateConsumer failed.");
			}
			finally
			{
				consumerMutex.ReleaseMutex();
			}
			_logger.LogDebug($"CreateConsumer finished. Name: {name}.");
			return consumer;
		}

		public IMessageConsumer CreateConsumer(string name, string nameWithIndex, bool enableDistributionConsumers = false)
		{
			_logger.LogDebug($"Try to CreateConsumer. Name: {nameWithIndex}.");
			IMessageConsumer consumer = null;
			try
			{
				multiConsumerQueueName = name;
				consumerMutex.WaitOne();
				Sessions.TryGetValue(nameWithIndex, out var session);
				if (session == null)
					session = CreateSession(nameWithIndex, ackMode, enableDistributionConsumers);

				consumer = session.CreateConsumer(SessionUtil.GetDestination(session, name));
				MessageConsumers.TryAdd(nameWithIndex, consumer);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "CreateConsumer failed.");
			}
			finally
			{
				consumerMutex.ReleaseMutex();
			}
			_logger.LogDebug($"CreateConsumer finished. Name: {nameWithIndex}.");
			return consumer;
		}

		public IDestination CreateDestination(string name)
		{
			_logger.LogDebug($"Try to CreateDestination. Name: {name}.");
			IDestination destination = null;
			try
			{
				destinationMutex.WaitOne();
				Sessions.TryGetValue(name, out var session);
				if (session == null)
					session = CreateSession(name, ackMode);

				destination = SessionUtil.GetDestination(session, name);
				MessageDestinations.TryAdd(name, destination);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "CreateDestination failed.");
			}
			finally { destinationMutex.ReleaseMutex(); }

			_logger.LogDebug($"CreateDestination finished. Name: {name}.");
			return destination;

		}

		public IMessageProducer CreateProducer(string name, MsgDeliveryMode deliveryMode, bool EnableHealthCheck = false)
		{
			IMessageProducer producer = null;
			try
			{
				_logger.LogDebug($"Try to CreateProducer.");
				producerMutex.WaitOne();
				Sessions.TryGetValue(name, out var session);
				if (session == null)
					session = CreateSession(name, ackMode);

				MessageDestinations.TryGetValue(name, out var destination);
				if (destination == null)
					destination = CreateDestination(name);

				producer = session.CreateProducer(destination);
				producer.DeliveryMode = deliveryMode;
				MessageProducers.TryAdd(name, producer);

				if (EnableHealthCheck)
					CreateProducerHealthCheck(name);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"CreateProducer failed. Name: {name}");
			}
			finally { producerMutex.ReleaseMutex(); }

			_logger.LogDebug($"CreateProducer finished. Name: {name}");
			return producer;

		}

		public ISession CreateSession(string name, AcknowledgementMode acknowledgementMode, bool enableDistributionConsumers = false)
		{
			ISession session = null;
			_logger.LogDebug($"Try to CreateSession. Name: {name}.");

			try
			{
				sessionMutex.WaitOne();

				if (!enableDistributionConsumers)
				{
					if (sharedConnection?.IsStarted != true)
					{
						sharedConnection?.Stop();
						sharedConnection?.Dispose();

						sharedConnection = CreateSharedConnection();
					}
					session = sharedConnection.CreateSession(acknowledgementMode);
				}
				else
				{
					Connections.TryGetValue(name, out var connetion);
					if (connetion == null)
						connetion = CreateSharedConnection(enableDistributionConsumers, name);

					session = connetion.CreateSession(acknowledgementMode);
				}

				Sessions.TryAdd(name, session);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"CreateSession failed. Name: {name}.");
			}
			finally { sessionMutex.ReleaseMutex(); }

			_logger.LogDebug($"CreateSession finished. Name: {name}.");
			return session;
		}

		public async Task<bool> SendAsync(QueueMessage queueRequestModel, LogState? logState = LogState.Trace)
		{
			_logger.LogWithState($"Try to SendAsync to Q.", logState);
			bool responseObject = true;
			var producer = GetProducer(queueRequestModel.QueueName);
			var session = GetSession(queueRequestModel.QueueName);
			string cIdFirstPart = ExtensionMethods.GetCorrelationIdFirsPart();
			try
			{
				var request = session.CreateTextMessage(queueRequestModel.MessageBody);

				request.NMSType = queueRequestModel.DataKind.ToString();
				AddProperties(request, queueRequestModel);
				request.NMSCorrelationID = cIdFirstPart + ":" + Guid.NewGuid().ToString().Replace("-", "") + "-" + queueRequestModel.CoRelationId;
				request.NMSPriority = queueRequestModel.MsgPriority;
				request.NMSTimeToLive = queueRequestModel.TimeToLive;
				request.NMSReplyTo = SessionUtil.GetDestination(session, queueRequestModel.ReplyTo);
				var totalTimeOut = queueRequestModel.TimeOut + TimeSpan.FromMilliseconds(_options.SenderCareTime);
				_logger.LogWithState($@"Q: {queueRequestModel.QueueName}
                                           Kind: {queueRequestModel.DataKindName}  
                                           CId: {request.NMSCorrelationID}
                                           TimeOut: {totalTimeOut} ",
										   logState);


				var activity = ObservabilityHelper.GetCurrentActivity();
				activity?.WriteActivityTraceInfoOnQueueMessage(request);

				if (sharedConnection.IsStarted)
					producer.Send(request);
				else
					throw new Exception("ActiveMq connection not exist");
			}
			catch (Exception ex)
			{
				responseObject = false;
				_logger.LogWarning($@"Except Q: {queueRequestModel.QueueName} ** Body: {queueRequestModel.MessageBody} ** dataType: {queueRequestModel.DataKindName}");
				_logger.LogError(ex, $@"Except when call Send Async To Q ** {ex.Message}");
			}

			_logger.LogWithState($"RId-{queueRequestModel.RequestId} - End Send Sync To Q.", logState);

			return await Task.FromResult(responseObject);
		}

		public async Task<QueueResponse> SendSync(QueueMessage queueRequestModel, LogState? logState = LogState.Trace)
		{
			using var activity = ObservabilityHelper.AddToTrace("ActiveMqDynamicHandler. Sending To queue", ActivityKind.Internal);
			activity?.SetActivityTag("queue name", queueRequestModel.QueueName);

			_logger.LogWithState($"Try to SendSync to Q.", logState);
			var queueResult = new QueueResponse();
			var producer = GetProducer(queueRequestModel.QueueName);
			var session = GetSession(queueRequestModel.QueueName);
			//Sessions.TryGetValue(queueRequestModel.QueueName, out var session);
			var watcher = new Stopwatch();
			try
			{
				var request = session.CreateTextMessage(queueRequestModel.MessageBody);

				request.NMSType = queueRequestModel.DataKind.ToString();
				string cIdFirstPart = ExtensionMethods.GetCorrelationIdFirsPart();
				AddProperties(request, queueRequestModel);
				request.NMSCorrelationID = cIdFirstPart + ":" + Guid.NewGuid().ToString().Replace("-", "") + "-" + queueRequestModel.CoRelationId;
				request.NMSReplyTo = SessionUtil.GetDestination(session, queueRequestModel.ReplyTo);
				request.NMSPriority = queueRequestModel.MsgPriority;
				request.NMSType = queueRequestModel.DataKind.ToString();
				request.NMSTimeToLive = queueRequestModel.TimeToLive;
				var totalTimeOut = queueRequestModel.TimeOut > TimeSpan.FromMilliseconds(_options.SenderCareTime) ?
					queueRequestModel.TimeOut + TimeSpan.FromMilliseconds(_options.SenderCareTime) :
					queueRequestModel.TimeOut;
				_logger.LogWithState($@"Q: {queueRequestModel.QueueName}
                                           Kind: {queueRequestModel.DataKindName}
                                           CId: {request.NMSCorrelationID}
                                           TimeOut: {totalTimeOut}",
										   logState);

				IMessage responseMessage = await SendRequestSyncAndCalculateResponse(queueResult, producer, watcher, request, totalTimeOut);
			}
			catch (Exception ex)
			{
				watcher.Stop();
				_logger.LogWarning($@"Except Q Name: {queueRequestModel.QueueName} ** Body: {queueRequestModel.MessageBody} ** dataType: {queueRequestModel.DataKindName}");
				_logger.LogError(ex, $@"Except when call Send To Q Wait ResTime:{watcher.ElapsedMilliseconds}ms ** {ex.Message}");
			}
			queueResult.ResponseTime = watcher.ElapsedMilliseconds;

			_logger.LogWithState($"SendSync to Q finished.", logState);

			return queueResult;
		}

		public async Task<(QueueResponse, BatchTransaction)> SendRangeTrxToQueueWithBatchTransactionSync(IQueueSendRangeTrxMessage queueRequestModel, MsgPriority Priority = MsgPriority.Normal)
		{
			_logger.LogDebug($"Try to Send RangeTrxMessage Sync to Q.");
			var queueResult = new QueueResponse();
			var producer = GetProducer(queueRequestModel.QueueName.QueueName);
			var session = GetSession(queueRequestModel.QueueName.QueueName);
			var watcher = new Stopwatch();
			try
			{
				string cIdFirstPart = ExtensionMethods.GetCorrelationIdFirsPart();

				var sendSync = true;
				(var batchTransaction, ITextMessage request) = CreateRequest(queueRequestModel, producer, session, Priority, sendSync, $"{cIdFirstPart}:");

				request.Properties.SetBool("WaitForResponse", sendSync);
				request.NMSPriority = request.NMSPriority;
				var totalTimeOut = TimeSpan.FromMilliseconds(_options.SyncTransactonCareTime);
				//request.NMSTimeToLive = totalTimeOut;
				_logger.LogInformation($@"Q: {queueRequestModel.QueueName}
                                           CId: {request.NMSCorrelationID}
                                           TimeOut: {totalTimeOut}");


				IMessage responseMessage = await SendRequestSyncAndCalculateResponse(queueResult, producer, watcher, request, totalTimeOut);
				queueResult.ResponseTime = watcher.ElapsedMilliseconds;
				_logger.LogDebug($"Send RangeTrxMessage to Q sync finished.");
				return (queueResult, batchTransaction);
			}
			catch (Exception ex)
			{
				watcher.Stop();
				_logger.LogError(ex, $@"Except when call Send RangeTrxMessage To Q Wait ResTime:{watcher.ElapsedMilliseconds}ms ** {ex.Message}");
				_logger.LogDebug($"Send RangeTrxMessage to Q sync finished.");
				queueResult.ResponseTime = watcher.ElapsedMilliseconds;
				return (queueResult, null as BatchTransaction);
			}
		}

		public async Task<(bool, BatchTransaction)> SendRangeTrxToQueueAsync(IQueueSendRangeTrxMessage model, MsgPriority Priority = MsgPriority.Normal)
		{
			_logger.LogDebug($"Try to SendRangeTrxToQueue.");
			try
			{
				var producer = GetProducer(model.QueueName.QueueName);
				var session = GetSession(model.QueueName.QueueName);

				var sendSync = false;
				(var batchTransaction, var request) = CreateRequest(model, producer, session, Priority, sendSync);

				var activity = ObservabilityHelper.GetCurrentActivity();
				activity?.WriteActivityTraceInfoOnQueueMessage(request);


				producer.Send(request);
				_logger.LogDebug("SendRangeTrxToQueue finished.");
				return await Task.FromResult((true, batchTransaction));
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "SendRangeTrxToQueue finished.");
				return await Task.FromResult((false, null as BatchTransaction));
			}
		}

		#endregion

		public async Task<bool> ReplyToQueue(IQueueReplyMessage model)
		{
			_logger.LogInformation($"Try to ReplyToQueue. Cid: {model.NMSCorrelationID}. NMSReplyTo: {model.NMSReplyTo}");
			var res = true;
			ITextMessage responseMessage = null;
			try
			{
				var destination = MessageDestinations.Where(x => x.Value == model.NMSReplyTo).FirstOrDefault();
				if (destination.Equals(default(KeyValuePair<string, IDestination>)))
				{
					var newQueueName = model.NMSReplyTo.ToSafeString().Replace("queue://", "");
					_logger.LogDebug($"Try to create destination: {newQueueName}.");
					var newDest = GetDestination(newQueueName);
					model.NMSReplyTo = newDest;
					destination = new KeyValuePair<string, IDestination>(newQueueName, newDest);
				}
				_logger.LogDebug($"Destination determined. NMSReplyTo: {model.NMSReplyTo}");

				var sessionReply = GetSession(destination.Key);

				responseMessage = sessionReply.CreateTextMessage(model.ReplyMessage);

				responseMessage.NMSCorrelationID = model.NMSCorrelationID;
				if (model.TimeToLive != TimeSpan.Zero)

					responseMessage.NMSTimeToLive = model.TimeToLive;

				if (model.Properties != null && model.Properties.Any())
				{
					foreach (var prop in model.Properties)
					{
						switch (prop.Type)
						{

							case ActiveMqPropertyType.String:
								{
									responseMessage.Properties.SetString(prop.Name, (string)prop.Value);
									break;
								}
							case ActiveMqPropertyType.Bool:
								{
									responseMessage.Properties.SetBool(prop.Name, Convert.ToBoolean(prop.Value));
									break;
								}
							case ActiveMqPropertyType.Int:
								{
									responseMessage.Properties.SetInt(prop.Name, Convert.ToInt32(prop.Value));
									break;
								}
							case ActiveMqPropertyType.DateTime:
								{
									var dateTime = Convert.ToDateTime(prop);
									responseMessage.Properties.SetString(prop.Name, dateTime == DateTime.MinValue ? DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss.fff") : dateTime.ToString());
									break;
								}
							case ActiveMqPropertyType.Long:
								{
									responseMessage.Properties.SetLong(prop.Name, Convert.ToInt64(prop.Value));
									break;
								}
							default:
								break;
						}
					}
				}

				var producerReply = GetProducer(destination.Key);
				producerReply.Send(model.NMSReplyTo, responseMessage);

			}
			catch (Exception ex)
			{
				try
				{
					await SendAsync(new QueueMessage
					{
						CoRelationId = model.RequestId,
						ClientId = 0,
						CreateDateTime = DateTime.Now,
						DataKind = 0,
						RequestId = model.RequestId,
						MsgPriority = MsgPriority.Normal,
						MessageBody = model.ReplyMessage,
						QueueName = model.NMSReplyTo.ToSafeString() + "Exception",
						DataKindName = "0",
					});
				}
				catch (Exception ex2)
				{
					_logger.LogError(ex2, $@"Exception2 when call ReplyToQueue -- msg:{ex.Message}");
				}
				res = false;
				_logger.LogError(ex, $@"Exception when call ReplyToQueue -- msg:{ex.Message}");
			}

			_logger.LogDebug($@"ReplyToQueue finished.");

			return res;
		}

		public IDestination GetDestination(string name)
		{
			if (!MessageDestinations.TryGetValue(name, out var destination))
				return CreateDestination(name);

			return destination;
		}

		public ISession GetSession(string name)
		{
			if (!Sessions.TryGetValue(name, out var session))
				return CreateSession(name, ackMode);

			return session;
		}

		public IMessageConsumer GetConsumer(string name)
		{
			if (!MessageConsumers.TryGetValue(name, out var consumer))
				_logger.LogError($"No consumer found with name: {name}.");

			return consumer;
		}

		public IMessageProducer GetProducer(string name)
		{
			if (!MessageProducers.TryGetValue(name, out var producer))
				return CreateProducer(name, MsgDeliveryMode.NonPersistent);

			return producer;
		}

		public void OnException(Exception exception)
		{

			if (exception.Message.Contains("Unmatched acknowledge") || exception.Message.Contains("Could not correlate expiration acknowledgment"))
			{
				_logger.LogWarning($"Msg doesn't exists for ACK, Msg: {exception.Message}");
				return;
			}

			_logger.LogError(exception, "Trying to recover from NMS Connection exception: " + exception.Message);

			if (retryOnExepion > maxRetryOnExepion)
			{
				_logger.LogError(exception, $"Failed to recover NMS Connection - retryCount:{retryOnExepion}");
				return;
			}

			try
			{
				retryOnExepion++;
				sharedConnection?.Stop();
				if (RefreshConnecion())
				{
					ReCreateAmqObjects();
					_logger.LogDebug("Successfully refreshed NMS Connection");
				}
				else
					throw new RecoveryTimeExceededException($"Could not recover after MaxRetryTime. connecionString : {shareConnecionSring}");

			}
			catch (Exception recoverEx)
			{
				_logger.LogError(recoverEx, "Failed to recover NMS Connection");
				throw;
			}
		}

		public void OnExceptionDistributionConsumers(Exception exception, string connectionId)
		{

			if (exception.Message.Contains("Unmatched acknowledge") || exception.Message.Contains("Could not correlate expiration acknowledgment"))
			{
				_logger.LogWarning($"Msg doesn't exists for ACK, connectionId:{connectionId}, Msg: {exception.Message}");
				return;
			}

			_logger.LogError(exception, "Trying to recover from NMS Connection exception - DistributionConsumers: " + connectionId);

			var retry = 0;
			if (concurrenRetriesOnExepion.ContainsKey(connectionId))
				retry = concurrenRetriesOnExepion[connectionId];

			retry++;
			if (retry > maxRetryOnExepion)
			{
				_logger.LogError(exception, $"Failed to recover NMS Connection - retryCount:{retryOnExepion}");
				return;
			}

			try
			{
				if (concurrenRetriesOnExepion.ContainsKey(connectionId))
					concurrenRetriesOnExepion[connectionId] = retry;
				else
					concurrenRetriesOnExepion[connectionId] = 1;


				Connections.FirstOrDefault(s => s.Key == connectionId).Value?.Stop();

				if (RefreshConnecion(true, connectionId))
				{
					ReCreateAmqObjects(connectionId);
					_logger.LogDebug("Successfully refreshed NMS Connection - DistributionConsumers");
				}
				else
					throw new RecoveryTimeExceededException($"Could not recover after MaxReryTime. conneccionId :{connectionId}");

			}
			//catch (RecoveryTimeExceededException ex)
			//{
			//    _logger.LogError(ex, "Failed to recover NMS Connection - DistributionConsumers");
			//    throw;
			//}
			catch (Exception recoverEx)
			{
				_logger.LogError(recoverEx, "Failed to recover NMS Connection - DistributionConsumers");
				throw;
			}
		}

		public void ReleaseConsumerConnection()
		{
			try
			{
				if (Connections == null || Connections.Count == 0)
					return;

				foreach (var conn in Connections)
				{
					try
					{
						conn.Value?.Stop();
						conn.Value?.Close();
						ConnectionFactoryUtils.ReleaseConnection(conn.Value, ConnectionFactory, false);
						conn.Value?.Dispose();
					}
					catch (Exception ex)
					{
						_logger.LogError(ex, $"ReleaseConsumerConnection failed - key:{conn.Key}.");
					}
				}

				Connections.Clear();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"ReleaseConsumerConnection failed.");
			}
		}

		public void ReleaseProducerDlqConnection()
		{
			try
			{
				sharedConnection?.Stop();
				sharedConnection?.Close();
				ConnectionFactoryUtils.ReleaseConnection(this.sharedConnection, ConnectionFactory, false);
				sharedConnection?.Dispose();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "ReleaseProducerConnection failed.");
			}
		}

		#region private & protected methods

		protected void ReCreateAmqObjects(string connectionId)
		{
			try
			{
				_logger.LogDebug("Try to ReCreateAmqObjects.");

				ISession session = null;
				if (Sessions.Keys.Contains(connectionId))
					session = Sessions[connectionId];

				if (session != null)
				{
					session.Close();
					session.Dispose();
					Sessions.TryRemove(connectionId, out var _);
				}

				var connection = Connections.FirstOrDefault(s => s.Key == connectionId).Value;
				var newSession = connection.CreateSession(ackMode);
				Sessions.TryAdd(connectionId, newSession);


				IDestination destinaion = null;
				if (MessageDestinations.Keys.Contains(connectionId))
					destinaion = MessageDestinations[connectionId];

				if (destinaion != null)
				{
					destinaion.Dispose();
					MessageDestinations.TryRemove(connectionId, out var _);
				}

				var newDestination = SessionUtil.GetDestination(session, multiConsumerQueueName);

				IMessageConsumer consumer = null;
				if (MessageConsumers.Keys.Contains(connectionId))
					consumer = MessageConsumers[connectionId];

				if (consumer != null)
				{
					consumer.Close();
					consumer.Dispose();
					MessageConsumers.TryRemove(connectionId, out var _);
				}

				var newConsumer = newSession.CreateConsumer(newDestination);
				MessageConsumerListener.TryGetValue(connectionId, out var listener);

				if (listener != null)
					newConsumer.Listener += listener;

				MessageConsumers.TryAdd(connectionId, newConsumer);

			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"ReCreateAmqObjects failed. queueId :{connectionId}");
			}
			_logger.LogDebug($"ReCreateAmqObjects finished. {connectionId}");
		}

		public void ReleaseAmqObjects(List<string> excludedKeys = null)
		{
			try
			{
				_logger.LogDebug("Try to ReleaseAmqObjects.");

				if (excludedKeys == null)
					excludedKeys = new List<string>();

				foreach (var item in MessageConsumers.Where(m => !excludedKeys.Any(x => x == m.Key)))
				{
					item.Value.Close();
					item.Value.Dispose();

					Sessions[item.Key].Close();
					Sessions[item.Key].Dispose();
					Sessions.TryRemove(item.Key, out _);

					//MessageDestinations[item.Key].Dispose();
					//MessageDestinations.TryRemove(item.Key, out _);

					Connections[item.Key].Dispose();
					Connections.TryRemove(item.Key, out _);
				}

				MessageConsumers = new ConcurrentDictionary<string, IMessageConsumer>(MessageConsumers.Where(a => excludedKeys.Contains(a.Key)).ToDictionary(k => k.Key, v => v.Value));

				//foreach (var item in Sessions.Where(m => !excludedKeys.Any(x => x == m.Key)))
				//{
				//    item.Value.Close();
				//    item.Value.Dispose();
				//}
				//Sessions = new ConcurrentDictionary<string, ISession>();

				//foreach (var item in MessageDestinations.Where(m => !excludedKeys.Any(x => x == m.Key)))
				//{

				//    item.Value.Dispose();
				//}
				//MessageDestinations = new ConcurrentDictionary<string, IDestination>();

				//foreach (var item in Connections.Where(m => !excludedKeys.Any(x => x == m.Key)))
				//    item.Value.Dispose();

				//Connections = new ConcurrentDictionary<string, IConnection>();

			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"ReleaseAmqObjects failed.");
			}

			_logger.LogDebug($"ReleaseAmqObjects finished.");
		}

		protected void ReCreateAmqObjects()
		{
			try
			{
				_logger.LogDebug("Try to ReCreateAmqObjects.");
				foreach (var session in Sessions)
				{
					session.Value?.Close();
					session.Value?.Dispose();

					Sessions.TryRemove(session.Key, out var _);
					Sessions.TryAdd(session.Key, sharedConnection.CreateSession(ackMode));
				}

				foreach (var destination in MessageDestinations)
				{
					destination.Value?.Dispose();
					MessageDestinations.TryRemove(destination.Key, out var _);
					CreateDestination(destination.Key);
				}

				foreach (var producer in MessageProducers)
				{
					producer.Value?.Close();
					producer.Value?.Dispose();
					MessageProducers.TryRemove(producer.Key, out var _);
					Sessions.TryGetValue(producer.Key, out var currentSession);
					var destination = GetDestination(producer.Key);
					MessageProducers.TryAdd(producer.Key, currentSession.CreateProducer(destination));
				}


				foreach (var consumer in MessageConsumers)
				{
					consumer.Value?.Close();
					consumer.Value?.Dispose();

					MessageConsumers.TryRemove(consumer.Key, out var _);
					Sessions.TryGetValue(consumer.Key, out var currentSession);
					var destination = GetDestination(consumer.Key);
					var cons = currentSession.CreateConsumer(destination);
					MessageConsumerListener.TryGetValue(consumer.Key, out var listener);

					if (listener != null)
						cons.Listener += listener;

					MessageConsumers.TryAdd(consumer.Key, cons);
				}

				foreach (var healthCheck in ProducerHealthChecks)
					if (healthCheck.Value != null)
					{
						tokenSource?.Cancel();
						healthCheck.Value?.Dispose();

						tokenSource = new CancellationTokenSource();
						token = tokenSource.Token;
						ProducerHealthChecks.TryRemove(healthCheck.Key, out var _);
						ProducerHealthChecks.TryAdd(healthCheck.Key, CreateProducerHealthCheck(healthCheck.Key));
					}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "ReCreateAmqObjects failed.");
			}
			_logger.LogDebug("ReCreateAmqObjects finished.");
		}

		protected bool RefreshConnecion(bool enableDistributionConsumers = false, string connectionId = "")
		{
			var totalTryTime = new TimeSpan();

            while (true)
            {
                try
                {
                    if (enableDistributionConsumers)
                    {
                        if (CreateSharedConnection(enableDistributionConsumers, connectionId)?.IsStarted == true)
                            return true;
                    }
                    else
                        if (CreateSharedConnection()?.IsStarted == true)
                        return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Could not refresh Connection - retrying in " + recoveryInterval);
                }

				if (totalTryTime >= maxRecoveryTime)
				{
					_logger.LogError($"Could not refresh Connection after {totalTryTime} Stopping reconnection attempts.");
					return false;
				}

				Thread.Sleep(recoveryInterval);
				totalTryTime += recoveryInterval;
			}
		}

		//ToDo

		protected void StopSharedConnection()
		{
			if (sharedConnection != null)
			{
				try
				{
					sharedConnection.Stop();
				}
				catch (InvalidOperationException ex)
				{
					_logger.LogError(ex, "Ignoring Connection stop exception - assuming already stopped");
				}
			}
		}

		private (BatchTransaction batchTransaction, ITextMessage request) CreateRequest(IQueueSendRangeTrxMessage model, IMessageProducer producer,
			ISession session, MsgPriority priority, bool sendSync, string CorrelationIDPrepend = "")
		{
			var batchTransaction = CreateBatchTransaction(model, CorrelationIDPrepend, sendSync);
			ITextMessage request = CreateRequest(batchTransaction, producer, session, priority);
			return (batchTransaction, request);
		}

		private ITextMessage CreateRequest(BatchTransaction batchTransaction, IMessageProducer producer, ISession session, MsgPriority priority)
		{
			ITextMessage request = session.CreateTextMessage(batchTransaction.ToSafeJson());
			request.Properties.SetString("RequestId", batchTransaction.RequestId);
			request.Properties.SetInt("RetryCount", batchTransaction.RetryCount);
			request.Properties.SetInt("ClientId", batchTransaction.ClientId);
			request.Properties.SetInt("Zone", batchTransaction.Zone);

			if (batchTransaction.Delay != 0)
				request.Properties.SetLong("AMQ_SCHEDULED_DELAY", batchTransaction.Delay);

			request.NMSPriority = priority;
			request.NMSCorrelationID = batchTransaction.NMSCorrelationID;

			return request;
		}

		private static string GenerateCollerationId(string requestId)
		{
			return $"BatchTransaction -{requestId}";
		}

		private static BatchTransaction CreateBatchTransaction(IQueueSendRangeTrxMessage model, string CorrelationIDPrepend, bool sendSync)
		{
			var firstMessage = model.QueueMessages.FirstOrDefault();
			var correlationId = $"{CorrelationIDPrepend}{GenerateCollerationId(firstMessage.RequestId)}";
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
						IssueDate = model.QueueMessages[i].IssueDate,
						State = model.QueueMessages[i].State == null || model.QueueMessages[i].State == -1 ?
							null : (TransactionState?)model.QueueMessages[i].State,

						CreateDateTime = model.QueueMessages[i].CreateDateTime == DateTime.MinValue ?
							DateTime.Parse(DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss.fff")) :
							model.QueueMessages[i].CreateDateTime
					}
				});
			}

			return new BatchTransaction
			{
				NMSCorrelationID = correlationId,
				RequestId = firstMessage.RequestId,
				ToProcess = transactions,
				IsSync = sendSync
			};

		}

		private async Task<IMessage> SendRequestSyncAndCalculateResponse(QueueResponse queueResult, IMessageProducer producer, Stopwatch watcher, ITextMessage request, TimeSpan totalTimeOut)
		{
			var currentActivity = ObservabilityHelper.GetCurrentActivity();
			currentActivity?.WriteQueueMessageInfoOnActivity(request);

			IMessage responseMessage = null;
			using (var asyncMessageHelper = new AsyncMessageHelper())
			{
				currentActivity?.WriteActivityTraceInfoOnQueueMessage(request);

				await SetMemoryCache<IAsyncMessageHelper>(request.NMSCorrelationID, asyncMessageHelper, totalTimeOut);
				watcher.Start();
				if (sharedConnection.IsStarted)
					producer.Send(request);
				else
				{
					currentActivity?.AddActivityEvent("ActiveMq connection not exist.");

					throw new Exception("ActiveMq connection not exist");
				}

				await asyncMessageHelper.Trigger.LockAsync(totalTimeOut);
				watcher.Stop();
				if (asyncMessageHelper.Message != null)
				{
					responseMessage = asyncMessageHelper.Message;
					currentActivity?.AddActivityEvent("queue response received.");
				}
				else
				{
					_logger.LogWarning("Timeout while waiting Res Q");
					currentActivity?.AddActivityEvent("Timeout while waiting for queue response.");
				}
			}

			currentActivity?.SetActivityTag("queue ElapsedMilliseconds", watcher.ElapsedMilliseconds);

			switch (responseMessage)
			{
				case ITextMessage _model:
					{
						_logger.LogTrace($@"IText ResTime: {watcher.ElapsedMilliseconds}ms");
						var queueObj = _model.Text;
						queueResult.Response = queueObj;
						break;
					}
				case IObjectMessage _model:
					{
						_logger.LogTrace($@"IObject ResTime: {watcher.ElapsedMilliseconds}ms");
						var queueObj = _model.Body.ToString();
						queueResult.Response = queueObj;

						break;
					}
				default:
					_logger.LogWarning($@"NotFind Message Q ResTime: {watcher.ElapsedMilliseconds}ms");
					break;
			}

			return responseMessage;
		}

		private Task<bool> SetMemoryCache<T>(string key, T value, TimeSpan expire)
		{
			bool res = true;
			try
			{
				memoryCache.Set(key, value, expire);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"ActiveMqDynamicHandler_SetMemoryCache failed : {ex.Message}");
				res = false;
			}

			return Task.FromResult(res);
		}

		private void AddProperties(ITextMessage message, QueueMessage messageModel)
		{
			if (messageModel.Properties != null && messageModel.Properties.Any())
			{
				foreach (var prop in messageModel.Properties)
				{
					switch (prop.Type)
					{

						case ActiveMqPropertyType.String:
							{
								message.Properties.SetString(prop.Name, (string)prop.Value);
								break;
							}
						case ActiveMqPropertyType.Bool:
							{
								message.Properties.SetBool(prop.Name, Convert.ToBoolean(prop.Value));
								break;
							}
						case ActiveMqPropertyType.Int:
							{
								message.Properties.SetInt(prop.Name, Convert.ToInt32(prop.Value));
								break;
							}
						case ActiveMqPropertyType.DateTime:
							{
								var dateTime = Convert.ToDateTime(prop);
								message.Properties.SetString(prop.Name, dateTime == DateTime.MinValue ? DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss.fff") : dateTime.ToString());
								break;
							}
						case ActiveMqPropertyType.Long:
							{
								message.Properties.SetLong(prop.Name, Convert.ToInt64(prop.Value));
								break;
							}
						default:
							break;
					}
				}
			}
		}

		public string GetNameWithIndex(string name, string queueId, int index)
		{
			if (string.IsNullOrEmpty(name))
				return name;
			else
				return name + "/" + queueId + "/" + index.ToString();
		}

		public class ConnectionExceptionHandler
		{
			public string ConnectionId { get; set; }
			public ActiveMqDynamicHandler activeMqDynamicHandler { get; set; }
			public void OnExceptionDistributionConsumers(Exception exception)
			{
				activeMqDynamicHandler.OnExceptionDistributionConsumers(exception, this.ConnectionId);
			}
		}

		#endregion
	}
}