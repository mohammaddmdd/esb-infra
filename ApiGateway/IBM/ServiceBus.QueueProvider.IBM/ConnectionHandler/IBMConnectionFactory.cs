using Microsoft.Extensions.Logging;
using IBM.XMS;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBM.ConnectionHandler
{
    internal class IBMConnectionFactory
    {
        public static IConnection Create(IBMConnectionConfig config, ILogger logger)
        {
            try
            {
                var connectionFactory = IBMConnectionAbstractFactory.Create(config, logger);
                return connectionFactory.CreateConnection();
            }
            catch (XMSException ex)
            {
                logger.LogError(ex, $"error connectiong to ibmmq. endpoint: {config.ConnectionString}, msg : {ex.Message}. Eextracted exception : {ex.ToString()}");
                return null;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"error connectiong to ibmmq. endpoint: {config.ConnectionString}, msg : {ex.Message}");
                return null;
            }
        }
    }
}
