using IBM.XMS;
using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.Contract.IBM;
using static ServiceBus.QueueProvider.IBM.ConnectionHandler.Env;

namespace ServiceBus.QueueProvider.IBM.ConnectionHandler
{
    internal class IBMConnectionAbstractFactory
    {
        //XMSC just support CT_WMQ = 1 =>  WMQ Indicates that the provider is IBM MQ.
        //ibm enums : CT_WMQ = 1; CT_RTT = 2; CT_WPM = 3;
        private const int connectionType = XMSC.CT_WMQ;

        public static IConnectionFactory Create(IBMConnectionConfig config, ILogger logger)
        {
            var connVariables = CreateConnVariables(config);
            var factoryFactory = XMSFactoryFactory.GetInstance(connectionType);
            var connectionFactory = factoryFactory.CreateConnectionFactory();
            ConnectionPropertyBuilder.SetConnectionProperties(connectionFactory, connVariables, logger);
            return connectionFactory;
        }
        private static ConnVariables CreateConnVariables(IBMConnectionConfig config)
        {
            return new ConnVariables()
            {
                ConnectionString = config.ConnectionStringWithFailover,
                GroupManager = config.QueueManagername,
                Username = config.Username,
                Password = config.Password,
                Channel = config.ChannelName,
                CipherSpec = config.CipherSpec,
                KeyRepository = config.KeyRepository,
                ClientReconnectTimeout = config.ClientReconnectTimeout,
                AsyncExceptions = config.AsyncExceptions,
                ClientReconnect = config.ClientReconnect
			};
        }
    }
}
