using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Configs
{
    public class JsonConvertConfigs
    {
        public bool NormalizeDatetimeOnJson { get; set; }
        public string DatetimeFormat { get; set; }

        public void Set(JsonConvertConfigs jsonConvertConfigs)
        {
            DatetimeFormat = jsonConvertConfigs.DatetimeFormat;
            NormalizeDatetimeOnJson = jsonConvertConfigs.NormalizeDatetimeOnJson;
        }
    }
    public class RRMConfiguration
    {
        public int HttpClientTimeOut { get; set; }
        public bool AutomaticDecompression { get; set; }
        public bool TestModeEnable { get; set; }
        public int TestModeTimeOutMilliSec { get; set; }
        public string TestModeResponseJson { get; set; }
        public string TestModeContentType { get; set; }
        public int DnsRefreshTimeout { get; set; }
        public int DefaultConnectionLimit { get; set; }
        public int ConnectionLeaseTimeout { get; set; }
        public int ConnectionIdleTime { get; set; }
        public int MaxConnectionPerUri { get; set; }
        public string CurrentZone { get; set; }      
        public int AcknowledgementMode { get; set; }
        public bool UseFormUrlEncodedContent { get; set; }
        public int MaxIncomingRequestCount { get; set; }
        public int MaxIncomingRequestCheckingInterval { get; set; }
        public bool EnableNewHeaderStrategy { get; set; }
        public string AcceptableFileTypes { get; set; }
        public bool LoadCertificateFromDB { get; set; }
        public string DbType { get; set; }

        public void Set(RRMConfiguration rRMConfiguration)
        {
            HttpClientTimeOut = rRMConfiguration.HttpClientTimeOut;
            AutomaticDecompression = rRMConfiguration.AutomaticDecompression;
            TestModeEnable = rRMConfiguration.TestModeEnable;
            TestModeTimeOutMilliSec = rRMConfiguration.TestModeTimeOutMilliSec;
            TestModeResponseJson = rRMConfiguration.TestModeResponseJson;
            TestModeContentType = rRMConfiguration.TestModeContentType;
            DnsRefreshTimeout = rRMConfiguration.DnsRefreshTimeout;
            DefaultConnectionLimit = rRMConfiguration.DefaultConnectionLimit;
            ConnectionLeaseTimeout = rRMConfiguration.ConnectionLeaseTimeout;
            ConnectionIdleTime = rRMConfiguration.ConnectionIdleTime;
            MaxConnectionPerUri = rRMConfiguration.MaxConnectionPerUri;
            CurrentZone = rRMConfiguration.CurrentZone;
            AcknowledgementMode = rRMConfiguration.AcknowledgementMode;
            UseFormUrlEncodedContent = rRMConfiguration.UseFormUrlEncodedContent;
            MaxIncomingRequestCount = rRMConfiguration.MaxIncomingRequestCount;
            MaxIncomingRequestCheckingInterval = rRMConfiguration.MaxIncomingRequestCheckingInterval;
            EnableNewHeaderStrategy = rRMConfiguration.EnableNewHeaderStrategy;
            AcceptableFileTypes = rRMConfiguration.AcceptableFileTypes;
            LoadCertificateFromDB = rRMConfiguration.LoadCertificateFromDB;
            DbType = rRMConfiguration.DbType;
        }
    }
}
