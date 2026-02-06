//using Microsoft.Extensions.Logging;
//using System;

//namespace Infrastructures.ConnectionPools
//{
//    public class ConnectionPoolWithInitAtStartup<T> : ConnectionPool<T> where T : IDisposable
//    {
//        public ConnectionPoolWithInitAtStartup(ConnectionPoolConfig config, IConnectionFactory<T> connectionFactory, ILogger<ConnectionPoolWithInitAtStartup<T>> logger) 
//            : base(config, connectionFactory, logger)  { }

//        protected override void InitPool()
//        {
//            Logger.LogInformation($"try to Init pool at startup - type: { TypeName }");

//            for (int i = 0; i < Config.PoolMaxSize; i++)
//            {
//                Pool.Enqueue(ConnectionFactory.Create());
//                CreatedConnectionCounter++;
//            }

//            Logger.LogInformation($"Init pool at startup finished - type: { TypeName }");

//        }
//    }
//}