using ServiceBus.ApiGateway.Core.Business;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF
{
    public class CustomConfigurationRoot
    {
        public string DbType { get; set; }
        public string ConnectionString { get; set; }
        public int CommandTimeout { get; set; }
        public HistoryOptions HistoryOptions { get; set; }
    }
}
