using Confluent.Kafka;
using Confluent.Kafka.SyncOverAsync;
using Confluent.SchemaRegistry;
using Confluent.SchemaRegistry.Serdes;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using ServiceBus.QueueProvider.Zipkin;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.QueueProvider
{
    public class KafkaHandler<T> : IEventBusHandler<T> where T : class
    {
        private readonly EventBusOptions _eventBusOptions;
        private readonly ZipkinOptions _zipkinOptions;
        private readonly SchemaRegistryOptions _schemaRegistryOptions;
        private readonly ILogger<KafkaHandler<T>> _logger;
        private bool _isRunning = true;
        public ConcurrentDictionary<string, IConsumer<Null, T>> consumerList;
        public ConcurrentDictionary<string, Lazy<IProducer<Null, T>>> producerList;
        public IProducer<Null, string> ZipkinProducer { get; set; }

        public KafkaHandler(EventBusOptions eventBusOptions, ZipkinOptions zipkinOptions, SchemaRegistryOptions schemaRegistryOptions, ILogger<KafkaHandler<T>> logger)
        {
            _eventBusOptions = eventBusOptions;
            _zipkinOptions = zipkinOptions;
            _schemaRegistryOptions = schemaRegistryOptions;
            _logger = logger;
            consumerList = new ConcurrentDictionary<string, IConsumer<Null, T>>();
            producerList = new ConcurrentDictionary<string, Lazy<IProducer<Null, T>>>();
        }

        public async Task CreateConsumer(string serverAddress, string topicName, string groupId, string username, string password, EventBusMessageListener<T> messageRecived, string clientId, bool UseSchemaRegistry = true)
        {
            try
            {
                var _consumerConfig = new ConsumerConfig()
                {
                    BootstrapServers = serverAddress,
                    EnableAutoCommit = _eventBusOptions.EnableAutoCommit,
                    StatisticsIntervalMs = _eventBusOptions.StatisticsInterval,
                    AutoOffsetReset = (AutoOffsetReset)_eventBusOptions.AutoOfsetReset,
                    EnablePartitionEof = _eventBusOptions.EnablePartionsEof,
                    GroupId = groupId,
                    SaslMechanism = (SaslMechanism)_eventBusOptions.SaslMechanism,
                    SecurityProtocol = (SecurityProtocol)_eventBusOptions.SecurityProtocol,
                    SaslPassword = password,
                    SaslUsername = username,
                    LogConnectionClose = true,
                    SslCaCertificateStores = _eventBusOptions.CertificateStores,
                    SocketKeepaliveEnable = true,
                    Acks = (Acks)_eventBusOptions.Ack,
                    MessageMaxBytes = _eventBusOptions.MessageMaxBytes,
                    ConnectionsMaxIdleMs = _eventBusOptions.ConnectionsMaxIdleMs,
                    ClientId = clientId
                };
                if (!string.IsNullOrEmpty(_eventBusOptions.Debug))
                    _consumerConfig.Debug = _eventBusOptions.Debug;

                IConsumer<Null, T> consumer;
                if (_schemaRegistryOptions.Enabled && UseSchemaRegistry)
                {


                    consumer = new ConsumerBuilder<Null, T>(_consumerConfig)
                        .SetValueDeserializer(CreateJsonDeSerializer<T>(_schemaRegistryOptions, topicName))
                        .SetErrorHandler((_, ex) => OnError(ex))
                        .Build();
                }
                else
                    consumer = new ConsumerBuilder<Null, T>(_consumerConfig)
                       .SetErrorHandler((_, ex) => OnError(ex))
                       .Build();

                Task.Run(async () =>
                {
                    try
                    {
                        consumer.Subscribe(topicName);
                        while (_isRunning)
                        {
                            try
                            {
                                var result = consumer.Consume(_eventBusOptions.ConsumeWaitTime);

                                var watcher = new Stopwatch();
                                watcher.Start();
                                await messageRecived(result, consumer);
                                watcher.Stop();
                                if (result != null)
                                {
                                    if (_zipkinOptions.Enabled)
                                    {
                                        var isExistZipkinHeader = result.Message.Headers.TryGetLastBytes("zipkin", out byte[] lastHeader);

                                        string zipkinHeaderValueString = null;
                                        if (isExistZipkinHeader)
                                        {
                                            zipkinHeaderValueString = Encoding.UTF8.GetString(lastHeader);
                                            var zipkinSpans = zipkinHeaderValueString.JsonDeserialize<List<ZipkinSpan>>();
                                            IKafkaAbstractMessage messageBaseProps;
                                            if (typeof(T) == typeof(string))
                                            {
                                                messageBaseProps = result.Message.Value.ToJson().JsonDeserialize<string>().JsonDeserialize<IKafkaAbstractMessage>();
                                            }
                                            else
                                                messageBaseProps = result.Message.Value.ToJson().JsonDeserialize<IKafkaAbstractMessage>();
                                            var firstSpan = zipkinSpans.First();
                                            var span = Helpers.CreateSpan(watcher.ElapsedMilliseconds, _eventBusOptions, firstSpan.LocalEndpoint.Ipv4,
                                                                          topicName, firstSpan.TraceId, messageBaseProps.EventUid, messageBaseProps.ProducerCode, firstSpan.TraceId, false, firstSpan.Id);
                                            zipkinSpans.Add(span);
                                            var value = zipkinSpans.ToJson();
                                            await AddTraceToZipkin(_logger, value, _zipkinOptions);
                                        }
                                        else
                                        {
                                            var zipkinSpans = new List<ZipkinSpan>();
                                            var messageBaseProps = result.Message.Value.ToJson().JsonDeserialize<IKafkaAbstractMessage>();

                                            var span = Helpers.CreateSpan(watcher.ElapsedMilliseconds, _eventBusOptions, _eventBusOptions.ServerIpPort
                                                , topicName, clientId, messageBaseProps.EventUid, messageBaseProps.ProducerCode, null, false, null);
                                            zipkinSpans.Add(span);
                                            var value = zipkinSpans.ToJson();
                                            await AddTraceToZipkin(_logger, value, _zipkinOptions);
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "ExcInConsumeMessageFromEventBus");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "EventConsumerError");

                    }
                });
                consumerList.TryAdd($"{topicName}-{groupId}", consumer);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "EventBusCreateConsumerExc");
            }
        }

        public IProducer<Null, T> CreatePublisher(string serverAddress, string topicName)
        {



            var _producerConfig = new ProducerConfig() { BootstrapServers = serverAddress };

            var producer = producerList.GetOrAdd(topicName,
                con =>
                new Lazy<IProducer<Null, T>>(() =>
                {
                    try
                    {
                        return new ProducerBuilder<Null, T>(_producerConfig).Build();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "ErrInCreatePublisher");
                        throw;
                    }
                }, LazyThreadSafetyMode.ExecutionAndPublication));
            return producer.Value;

        }



        public async Task<bool> PublishMessage(Headers MessageHeader, T MessageValue, string topicName, string serverAddress, string username, string password, string clientId, bool UseSchemaRegistry = true)
        {
            try
            {
                var produceResult = false;
                var watcher = Stopwatch.StartNew();
                var producer = producerList.GetOrAdd($"{topicName}-{clientId}",
                               con =>
                               new Lazy<IProducer<Null, T>>(() =>
                               {
                                   return PublisherConstruction<T>(topicName, serverAddress, username, password, clientId, UseSchemaRegistry);
                               }, LazyThreadSafetyMode.ExecutionAndPublication)).Value;

                watcher.Stop();

                Headers headers = null;
                string zipkinHeaderValueJson = string.Empty;
                if (_zipkinOptions.Enabled)
                {
                    var isExistZipkinHeader = MessageHeader.AnyNotNull(h => h.Key.ToLowerInvariant() == "zipkin");
                    if (isExistZipkinHeader.ToSafeBool())
                    {
                        MessageHeader.TryGetLastBytes("zipkin", out byte[] lastHeader);
                        var zipkinSpans = Encoding.UTF8.GetString(lastHeader).JsonDeserialize<List<ZipkinSpan>>();
                        var messageBaseProps = MessageValue.ToJson().JsonDeserialize<IKafkaAbstractMessage>();

                        var firstSpan = zipkinSpans.First();
                        var span = Helpers.CreateSpan(watcher.ElapsedMilliseconds, _eventBusOptions, firstSpan.LocalEndpoint.Ipv4,
                                                      topicName, clientId, messageBaseProps.EventUid, messageBaseProps.ProducerCode, firstSpan.TraceId, false, firstSpan.Id);
                        zipkinSpans.Add(span);
                        zipkinHeaderValueJson = zipkinSpans.ToJson();
                    }
                    else
                    {
                        IKafkaAbstractMessage messageBaseProps;
                        if (typeof(T) == typeof(string))
                            messageBaseProps = MessageValue.ToJson().JsonDeserialize<string>().JsonDeserialize<IKafkaAbstractMessage>();
                        else
                            messageBaseProps = MessageValue.ToJson().JsonDeserialize<IKafkaAbstractMessage>();

                        zipkinHeaderValueJson = Helpers.CreateHeader((watcher.ElapsedMilliseconds), _eventBusOptions, topicName, clientId, messageBaseProps.EventUid, messageBaseProps.ProducerCode);
                    }
                    headers = new Headers
                        {
                            { "zipkin", Encoding.UTF8.GetBytes(zipkinHeaderValueJson) }
                        };
                }

                var prdResult = await producer.ProduceAsync(topicName, new Message<Null, T> { Value = MessageValue, Headers = headers });
                _logger.LogTrace($"ProduceResult: {prdResult.ToJson()}");

                if (prdResult.Status == PersistenceStatus.Persisted)
                    produceResult = true;

                if (_zipkinOptions.Enabled)
                    await AddTraceToZipkin(_logger, zipkinHeaderValueJson, _zipkinOptions);

                return produceResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ErrorInPulishEventOnBus");
                return false;
            }
        }


        private IProducer<Null, T> PublisherConstruction<T>(string topicName, string serverAddress, string username, string password, string clientId, bool UseSchemaRegistry = true) where T : class
        {
            try
            {
                _logger.LogWarning($"No Producer found with name of {topicName}.Try To Create");
                var _producerConfig = new ProducerConfig()
                {
                    BootstrapServers = serverAddress,
                    SaslMechanism = (SaslMechanism)_eventBusOptions.SaslMechanism,
                    SecurityProtocol = (SecurityProtocol)_eventBusOptions.SecurityProtocol,
                    SaslPassword = password,
                    SaslUsername = username,
                    EnableDeliveryReports = true,
                    LogConnectionClose = true,
                    SslCaCertificateStores = _eventBusOptions.CertificateStores,
                    SslEndpointIdentificationAlgorithm = SslEndpointIdentificationAlgorithm.None,
                    SocketKeepaliveEnable = true,
                    Acks = (Acks)_eventBusOptions.Ack,
                    MessageMaxBytes = _eventBusOptions.MessageMaxBytes,
                    ConnectionsMaxIdleMs = _eventBusOptions.ConnectionsMaxIdleMs,

                    ClientId = clientId
                };

                if (!string.IsNullOrEmpty(_eventBusOptions.Debug))
                    _producerConfig.Debug = _eventBusOptions.Debug;

                if (_schemaRegistryOptions.Enabled && UseSchemaRegistry)
                    return new ProducerBuilder<Null, T>(_producerConfig)
                       .SetValueSerializer(CreateJsonSerializer<T>(_schemaRegistryOptions))
                       .SetErrorHandler((_, ex) => OnError(ex))
                       .Build();
                else
                    return new ProducerBuilder<Null, T>(_producerConfig)
                      .SetErrorHandler((_, ex) => OnError(ex))
                      .Build();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ErrrInCreatingProducer {topicName}");
                throw;
            }
        }

        public bool GetConsumer(string topicName, string groupId, out object consumer)
        {
            var getResult = consumerList.TryGetValue(groupId, out var cons);
            consumer = cons;
            return getResult;
        }

        public bool RemoveConsumer(string groupId)
        {
            var getResult = consumerList.TryGetValue(groupId, out var consumer);
            if (!getResult)
            {
                _logger.LogWarning($"No consumer find for GroupId: {groupId}.");
                return getResult;
            }
            _isRunning = false;
            Task.Delay(_eventBusOptions.ConsumeWaitTime).GetAwaiter().GetResult();
            consumer.Unsubscribe();
            consumer.Close();
            consumer.Dispose();
            var removeResult = consumerList.TryRemove(groupId, out var _);
            _isRunning = true;
            return removeResult;
        }


        private void OnError(Error error)
        {
            _logger.LogError($"KafkaObjectBuildError,Err:{error.ToJson()}");
        }

        private async Task CreateZipkinProducer()
        {
            var producerConfig = new ProducerConfig
            {
                BootstrapServers = _zipkinOptions.BootstrapServers,
                SaslMechanism = (SaslMechanism)_eventBusOptions.SaslMechanism,
                SecurityProtocol = (SecurityProtocol)_eventBusOptions.SecurityProtocol,
                SaslPassword = _zipkinOptions.SaslPassword,
                SaslUsername = _zipkinOptions.SaslUsername,
                EnableDeliveryReports = _zipkinOptions.EnableDeliveryReports,
                LogConnectionClose = _zipkinOptions.LogConnectionClose,

                ClientId = _zipkinOptions.ClientId
            };

            if (string.IsNullOrEmpty(_zipkinOptions.Debug))
                producerConfig.Debug = _zipkinOptions.Debug;

            ZipkinProducer = new ProducerBuilder<Null, string>(producerConfig).Build();
        }

        private async Task AddTraceToZipkin(ILogger<KafkaHandler<T>> logger, string value, ZipkinOptions options)
        {
            try
            {
                if (ZipkinProducer == null)
                    await CreateZipkinProducer();
                var message = new Message<Null, string> { Value = value };
                var cancellationTokenSource = new CancellationTokenSource(options.Timeout);
                var result = await ZipkinProducer.ProduceAsync(options.TopicName, message, cancellationTokenSource.Token);
                logger.LogTrace($"zipkinProduceResult: {result.ToJson()}");

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "ErrorInZipkin");

            }
        }

        private static JsonSerializer<T> CreateJsonSerializer<T>(SchemaRegistryOptions options) where T : class
        {
            var jsonSerializerConfig = new JsonSerializerConfig();
            jsonSerializerConfig.BufferBytes = options.BufferBytes;
            jsonSerializerConfig.SubjectNameStrategy = (SubjectNameStrategy)options.SubjectNameStrategy;
            jsonSerializerConfig.NormalizeSchemas = options.NormalizeSchemas;
            jsonSerializerConfig.AutoRegisterSchemas = false;
            jsonSerializerConfig.UseLatestVersion = true;


            var registryConfig = new SchemaRegistryConfig();
            registryConfig.Url = options.Url;
            registryConfig.EnableSslCertificateVerification = options.EnableSslCertificateVerification;
            registryConfig.MaxCachedSchemas = options.MaxCachedSchemas;
            registryConfig.RequestTimeoutMs = options.RequestTimeoutMs;

            registryConfig.SslCaLocation = options.SslCaLocation;
            registryConfig.SslKeystoreLocation = options.SslKeystoreLocation;
            registryConfig.SslKeystorePassword = options.SslKeystorePassword;

            if (options.BasicAuthCredentialsSource != null)
            {
                registryConfig.BasicAuthCredentialsSource = (AuthCredentialsSource)options.BasicAuthCredentialsSource;
                registryConfig.BasicAuthUserInfo = options.BasicAuthUserInfo;

            }

            var cachedSchemaRegistry = new CachedSchemaRegistryClient(registryConfig);


            return new JsonSerializer<T>(cachedSchemaRegistry, jsonSerializerConfig);

        }

        private IDeserializer<T> CreateJsonDeSerializer<T>(SchemaRegistryOptions options, string topicName) where T : class
        {
            var registryConfig = new SchemaRegistryConfig();
            registryConfig.Url = options.Url;
            registryConfig.EnableSslCertificateVerification = options.EnableSslCertificateVerification;
            registryConfig.MaxCachedSchemas = options.MaxCachedSchemas;
            registryConfig.RequestTimeoutMs = options.RequestTimeoutMs;
            registryConfig.SslCaLocation = options.SslCaLocation;
            registryConfig.SslKeystoreLocation = options.SslKeystoreLocation;
            registryConfig.SslKeystorePassword = options.SslKeystorePassword;

            if (options.BasicAuthCredentialsSource != null)
            {
                registryConfig.BasicAuthCredentialsSource = (AuthCredentialsSource)options.BasicAuthCredentialsSource;
                registryConfig.BasicAuthUserInfo = options.BasicAuthUserInfo;

            }


            var cachedSchemaRegistry = new CachedSchemaRegistryClient(registryConfig);
            return new JsonDeserializer<T>(cachedSchemaRegistry, new Schema(topicName, SchemaType.Json), null).AsSyncOverAsync();

        }


    }
}
