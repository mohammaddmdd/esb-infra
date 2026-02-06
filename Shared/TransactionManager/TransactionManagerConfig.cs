namespace TransactionManager
{
    public class TransactionManagerConfig
    {
        public string OracleConnectionName { get; set; }
        public string DbSchema { get; set; }
        public int QueryTimeout { get; set; }
        public int ExecuteQueryMaxRetryCount { get; set; }
        public bool UseSingletonDbConnection { get; set; }
        public int RedisTimeout { get; set; }
    }
}
