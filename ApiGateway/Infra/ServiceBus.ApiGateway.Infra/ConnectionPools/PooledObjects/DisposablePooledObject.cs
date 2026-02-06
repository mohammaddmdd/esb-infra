//using System;

//namespace Infrastructures.ConnectionPools
//{
//    public abstract class DisposablePooledObject<T> : IDisposable
//    {
//        protected T Connection;
//        protected IConnectionPool<T> ConnectionPool;
//        protected DisposablePooledObject(IConnectionPool<T> connectionPool)
//        {
//            ConnectionPool = connectionPool;
//        }

//        public void Dispose()
//        {
//            if(Connection != null)
//                ConnectionPool.Return(Connection);
//        }
//        public T GetConnection()
//        {
//            Connection = ConnectionPool.Get();
//            return Connection;
//        }
//    }

//}