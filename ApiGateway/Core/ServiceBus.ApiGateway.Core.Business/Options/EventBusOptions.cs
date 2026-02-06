using System;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class EventBusOptions
    {
        public bool Enabled { get; set; }
        public bool EnableAutoCommit { get; set; }
        public int StatisticsInterval { get; set; }
        public int ConsumeWaitTime { get; set; }
        public int AutoOfsetReset { get; set; }
        public bool EnablePartionsEof { get; set; }
        public string EventBusApiKey { get; set; }
        public int WatcherInterval { get; set; }
        public DateTime WatcherStartTime { get; set; }
        public bool ManagerServiceEnabled { get; set; }
        public string CertificateStores { get; set; }
        public int SaslMechanism { get; set; }
        public int SecurityProtocol { get; set; }
        public string ServerIpPort { get; set; }
        public int Ack { get; set; }
        public int MessageMaxBytes { get; set; }
        public int ConnectionsMaxIdleMs { get; set; }
        public string ServiceName { get; set; }
        public string Debug { get; set; }

        public void Set(EventBusOptions eventBusOptions)
        {
            Enabled = eventBusOptions.Enabled;
            EnableAutoCommit = eventBusOptions.EnableAutoCommit;
            StatisticsInterval = eventBusOptions.StatisticsInterval;
            ConsumeWaitTime = eventBusOptions.ConsumeWaitTime;
            AutoOfsetReset = eventBusOptions.AutoOfsetReset;
            EnablePartionsEof = eventBusOptions.EnablePartionsEof;
            EventBusApiKey = eventBusOptions.EventBusApiKey;
            WatcherInterval = eventBusOptions.WatcherInterval;
            WatcherStartTime = eventBusOptions.WatcherStartTime;
            ManagerServiceEnabled = eventBusOptions.ManagerServiceEnabled;
            CertificateStores = eventBusOptions.CertificateStores;
            SaslMechanism = eventBusOptions.SaslMechanism;
            SecurityProtocol = eventBusOptions.SecurityProtocol;
            ServerIpPort = eventBusOptions.ServerIpPort;
            Ack = eventBusOptions.Ack;
            MessageMaxBytes = eventBusOptions.MessageMaxBytes;
            ConnectionsMaxIdleMs = eventBusOptions.ConnectionsMaxIdleMs;
            Debug = eventBusOptions.Debug;
            ServiceName = eventBusOptions.ServiceName;
        }
    }

    public class SchemaRegistryOptions  
    {
        public bool Enabled { get; set; }
        public int? BufferBytes { get; set; }
        public int SubjectNameStrategy { get; set; }
        public bool? NormalizeSchemas { get; set; }
        public bool? AutoRegisterSchemas { get; set; }
        public string Url { get; set; }
        public bool? EnableSslCertificateVerification { get; set; }
        public int? MaxCachedSchemas { get; set; }
        public int? RequestTimeoutMs { get; set; }
        public string SslCaLocation { get; set; }
        public string SslKeystoreLocation { get; set; }
        public string SslKeystorePassword { get; set; }
        public int? BasicAuthCredentialsSource { get; set; }
        public string BasicAuthUserInfo { get; set; }  // username:password

        public void Set(SchemaRegistryOptions schemaRegistryOptions)
        {
            Enabled = schemaRegistryOptions.Enabled;
            BufferBytes = schemaRegistryOptions.BufferBytes;
            SubjectNameStrategy = schemaRegistryOptions.SubjectNameStrategy;
            NormalizeSchemas = schemaRegistryOptions.NormalizeSchemas;
            AutoRegisterSchemas = schemaRegistryOptions.AutoRegisterSchemas;
            Url = schemaRegistryOptions.Url;
            EnableSslCertificateVerification = schemaRegistryOptions.EnableSslCertificateVerification;
            MaxCachedSchemas = schemaRegistryOptions.MaxCachedSchemas;
            RequestTimeoutMs = schemaRegistryOptions.RequestTimeoutMs;
            SslCaLocation = schemaRegistryOptions.SslCaLocation;
            SslKeystoreLocation = schemaRegistryOptions.SslKeystoreLocation;
            SslKeystorePassword = schemaRegistryOptions.SslKeystorePassword;
            BasicAuthCredentialsSource = schemaRegistryOptions.BasicAuthCredentialsSource;
            BasicAuthUserInfo = schemaRegistryOptions.BasicAuthUserInfo;
        }
    }
    public class ZipkinOptions
    {
        public bool Enabled { get; set; }
        public string BootstrapServers { get; set; }
        public string SaslPassword { get; set; }
        public string SaslUsername { get; set; }
        public string ClientId { get; set; }
        public bool EnableDeliveryReports { get; set; }
        public bool ClieLogConnectionClosentId { get; set; }
        public bool LogConnectionClose { get; set; }
        public string Debug { get; set; }
        public string TopicName { get; set; }
        public int Timeout { get; set; }

        public void Set(ZipkinOptions zipkinOptions)
        {
            Enabled = zipkinOptions.Enabled;
            BootstrapServers = zipkinOptions.BootstrapServers;
            SaslPassword = zipkinOptions.SaslPassword;
            SaslUsername = zipkinOptions.SaslUsername;
            ClientId = zipkinOptions.ClientId;
            EnableDeliveryReports = zipkinOptions.EnableDeliveryReports;
            ClieLogConnectionClosentId = zipkinOptions.ClieLogConnectionClosentId;
            LogConnectionClose = zipkinOptions.LogConnectionClose;
            Debug = zipkinOptions.Debug;
            TopicName = zipkinOptions.TopicName;
            Timeout = zipkinOptions.Timeout;
        }
    }
}