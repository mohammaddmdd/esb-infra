//using System;
//using System.Collections.Concurrent;
//using System.Threading.Tasks;
//using Microsoft.Extensions.Logging;

//namespace Infrastructures.ConnectionPools
//{
//    public abstract class ConnectionPool<T>: ConnectionPoolBase<T> where T : IDisposable
//    {
//        #region properties & constructors
//        protected object CreationLockObj = new object();
//        protected int CreatedConnectionCounter = 0;
//        protected ConcurrentQueue<T> Pool;

//        protected ConnectionPool(ConnectionPoolConfig config, IConnectionFactory<T> connectionFactory, ILogger logger)
//            : base(config, connectionFactory, logger) { }
//        #endregion

//        public override T Get()
//        {
//            Logger.LogInformation($"try to get connection from pool- type: { TypeName }");
//            if (Pool.TryDequeue(out var connection))
//            {
//                Logger.LogInformation($"a connection dequeued from pool- type: { TypeName }");
//                return connection; 
//            }

//            if (CreatedConnectionCounter >= Config.PoolMaxSize)
//            {
//                Logger.LogInformation($"can not find any free connection - pool reached max Size - can not create new one - type: { TypeName }");
//                return default;
//            }

//            lock (CreationLockObj)
//            {
//                if (CreatedConnectionCounter >= Config.PoolMaxSize)
//                {
//                    Logger.LogInformation($"can not find any free connection - pool reached max Size - can not create new one - type: { TypeName }");
//                    return default;
//                }

//                CreatedConnectionCounter++;
//            }

//            Logger.LogInformation($"can not find any free connection - pool NOT reached max Size - a new connection created - type: { TypeName }");
//            return ConnectionFactory.Create();

//        }

//        public override void Return(T connection)
//        {
//            Task.Run(()=>
//            {
//                TryToReturnConnectionToPool(connection);
//            });
//        }

//        private void TryToReturnConnectionToPool(T connection)
//        {
//            try
//            {
//                Logger.LogInformation($"try to get connection from pool- type: { TypeName }");
//                var checkedConnection = ConnectionFactory.RenewIfNotInValidState(connection);
//                Pool.Enqueue(checkedConnection);//todo: try catch??
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, $"failed to return connection to queue - type: { TypeName }- {ex.Message}");//todo: check logger and _typename refrence in another thread
//            }
//        }

//        public override void Dispose()
//        {
//            Logger.LogInformation($"try to dispose queue based connection pool- type: { TypeName }");
//            try
//            {
//                Timer.Dispose();

//                while (Pool.TryDequeue(out var connection))
//                    connection.Dispose();//todo: check all connections to close first 

//                Pool.Clear();
//                Logger.LogInformation($"queue based connection pool disposed successfully - type: { TypeName }");

//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, $"failed to dispose queue based connection pool - type: { TypeName }- {ex.Message}");
//            }
//        }

//        #region protected & private methods

//        protected override void CreatePool()
//        {
//            Logger.LogInformation($"try to create queue based connection pool- type: { TypeName }");
//            Pool = new ConcurrentQueue<T>();
//            Logger.LogInformation($"queue based connection pool created successfully- type: { TypeName }");
//        }
//        protected override void ConnectionHealthCheck(object state)
//        {
//            Logger.LogInformation($"try to check Connections health in queue based connection pool- type: { TypeName }");

//            for (int i = 0; i < Pool.Count; i++)//todo: test
//                if (Pool.TryDequeue(out var connection))
//                    Pool.Enqueue(ConnectionFactory.RenewIfNotInValidState(connection));

//            Logger.LogInformation($"Connections health checked in queue based connection pool- type: { TypeName }");

//        }
//        #endregion
//    }
//}