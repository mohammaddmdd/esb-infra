namespace ServiceBus.ApiGateway.Core.Business
{
    public class DispatcherOptions
    {
        public int BtmTimeout { get; set; }
        public int BtsAsyncTimeout { get; set; }
        public int RequestTimeout { get; set; }
        public int ClientRequestTimeout { get; set; }
        public bool AutomaticDecompression { get; set; }
        public int DnsRefreshTimeout { get; set; }
        public int DefaultConnectionLimit { get; set; }
        public int ConnectionLeaseTimeout { get; set; }
        public int ConnectionIdleTime { get; set; }
        public int MaxConnectionPerUri { get; set; }
        public string CurrentZone { get; set; }
        public bool AllowMock { get; set; }
        public string SimulatorUrl { get; set; }
        public string MediatorFileDirectory { get; set; }
        public string ESBApiKey { get; set; }

        public void Set(DispatcherOptions dispatcherOptions)
        {
            BtmTimeout = dispatcherOptions.BtmTimeout;
            BtsAsyncTimeout = dispatcherOptions.BtsAsyncTimeout;
            RequestTimeout = dispatcherOptions.RequestTimeout;
            ClientRequestTimeout = dispatcherOptions.ClientRequestTimeout;
            AutomaticDecompression = dispatcherOptions.AutomaticDecompression;
            DnsRefreshTimeout = dispatcherOptions.DnsRefreshTimeout;
            DefaultConnectionLimit = dispatcherOptions.DefaultConnectionLimit;
            ConnectionLeaseTimeout = dispatcherOptions.ConnectionLeaseTimeout;
            ConnectionIdleTime = dispatcherOptions.ConnectionIdleTime;
            MaxConnectionPerUri = dispatcherOptions.MaxConnectionPerUri;
            CurrentZone = dispatcherOptions.CurrentZone;
            AllowMock = dispatcherOptions.AllowMock;
            SimulatorUrl = dispatcherOptions.SimulatorUrl;
            MediatorFileDirectory = dispatcherOptions.MediatorFileDirectory;
            ESBApiKey = dispatcherOptions.ESBApiKey;
        }

    }
}
