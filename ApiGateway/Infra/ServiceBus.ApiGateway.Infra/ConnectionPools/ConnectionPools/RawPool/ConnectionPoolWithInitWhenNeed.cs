//using Microsoft.Extensions.Logging;
//using System;

//namespace Infrastructures.ConnectionPools
//{
//    public class ConnectionPoolWithInitWhenNeed<T> : ConnectionPool<T> where T : IDisposable
//    {
//        public ConnectionPoolWithInitWhenNeed(ConnectionPoolConfig config, IConnectionFactory<T> connectionFactory, ILogger<ConnectionPoolWithInitWhenNeed<T>> logger)
//            : base(config, connectionFactory, logger) { }

//    }
//}