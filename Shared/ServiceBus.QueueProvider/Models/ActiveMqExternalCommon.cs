using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Threading;
using Apache.NMS;
using Apache.NMS.ActiveMQ;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.QueueProvider.Interfaces;

namespace ServiceBus.QueueProvider.Models
{
    public class ActiveMqExternalCommon : IActiveMqExternalCommon
    {
        private readonly IActiveMqDynamicHandler _activeMqDynamicHandler;

        public ActiveMqExternalCommon(ILogger<ActiveMqExternalCommon> logger, QueueConfiguration options, IActiveMqDynamicHandler activeMqHandler)
        {
            _logger = logger;
            _options = options;
            _connections = new ConcurrentDictionary<string, Lazy<ExternalNmsConnection>>();
            _activeMqDynamicHandler = activeMqHandler;
        }

        #region Fields
        private readonly ILogger<ActiveMqExternalCommon> _logger;
        private readonly QueueConfiguration _options;
        private ConcurrentDictionary<string, Lazy<ExternalNmsConnection>> _connections;
        #endregion

        public ConcurrentDictionary<string, Lazy<ExternalNmsConnection>> Connections
        {
            get => _connections;
            set => _connections = value;
        }

        public (ExternalNmsConnection Connection, IExternalNmsFactory nmsFactory) GetFactory(IQueueSendExternalMessage model, IMemoryCache memoryCache, SmallExternalRequestModel smallModel = null)
        {
            try
            {
                using (LogContext.Push(new InProcessRequestIdAmqEnricher("JobId", model?.RequestId + "_QReq")))
                {
                    _logger.LogInformation($@"Create Connection Q. uri: {model.ConnectionName} - {model.ConnectionUriString} - QW: {model.WriteQueue} - QR: {model.ReadQueue}");

                    var nmsConnection = GetOrAddConnections(model, memoryCache, smallModel);
                    return (nmsConnection, nmsConnection.GetFactory());
                }
            }
            catch (ExternalException ex)
            {
                _logger.LogError(ex, ex.Message);
                _connections.TryRemove(model.ConnectionName, out var _);
                throw;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                RemoveAndDisposeConnection(model);
                throw;
            }
        }

        public void RemoveAndDisposeConnection(IQueueSendExternalMessage model)
        {
            if (_connections.TryRemove(model.ConnectionName, out var connectionToRemove))
                connectionToRemove.Value?.Dispose();
        }

        private ExternalNmsConnection GetOrAddConnections(IQueueSendExternalMessage model, IMemoryCache memoryCache, SmallExternalRequestModel smallModel = null)
        {
            _logger.LogInformation($@"GetOrAdd ProducerNmsFactory QW: {model.ConnectionName}.");

            var nmsFactory = _connections.GetOrAdd(model.ConnectionName,
                con => new Lazy<ExternalNmsConnection>(() =>
                {

                    ExternalNmsConnection connection = null;
                    try
                    {
                        var connectionFactory = CreateConnectionFactory(model);
                        connection = new ExternalNmsConnection
                        {
                            ConnectionFactory = connectionFactory,
                        };

                        if (string.IsNullOrEmpty(model.ReadQueue))
                            _logger.LogWarning($"ReadQueue is Empty! ConnectionName: {model.ConnectionName}.");
                        else
                            for (int i = 0; i < model.ConsumerConcurrentCount; i++)
                                connection.ConsumerConnections.TryAdd($"{model.ConnectionName}-consumer-{i}", Initialize(model.RequestId, connectionFactory));

                        connection.ProduerConnection = Initialize(model.RequestId, connectionFactory);
                        connection.InitFactory(model, _activeMqDynamicHandler, _logger, memoryCache, smallModel);
                        return connection;
                    }
                    catch (Exception ex)
                    {
                        connection?.Dispose();
                        _logger.LogError(ex, $"failed to stablish connection queueName:{model.ConnectionName}-ex :{ex.Message}");
                        throw new ExternalException(ex.Message, ex);
                    }
                },
                LazyThreadSafetyMode.ExecutionAndPublication)).Value;

            return nmsFactory;
        }

        private IConnection Initialize(string reqId, IConnectionFactory connectionFactory)
        {
            try
            {
                var connection = connectionFactory.CreateConnection();
                connection.Start();
                _logger.LogInformation($"Established shared NMS Connection. reqId : {reqId}");
                return connection;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"failed to stablish connection reqId: {reqId} - ex : {ex.Message}");
                throw;
            }
        }


        private IConnectionFactory CreateConnectionFactory(IQueueSendExternalMessage model)
        {
            var connectionString = model.ConnectionUriString.ToLower().TrimEnd('/').Contains("failover")
                ? model.ConnectionUriString + _options.ExternalQueueFailOverUri
                : model.ConnectionUriString + _options.ExternalQueueDefaultUri;

            return new ConnectionFactory(connectionString)
            {
                AsyncSend = true,
                UserName = model.UserName,
                Password = model.Password
            };
        }

    }
}
