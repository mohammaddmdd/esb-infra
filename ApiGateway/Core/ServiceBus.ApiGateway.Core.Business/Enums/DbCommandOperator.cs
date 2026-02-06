namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum DbCommandOperator
    {
        ExecuteAsync,
        ExecuteScalarAsync,
        QueryAsync,
        ExecuteAsyncList,
        ExecuteScalarAsyncDynamicParams,
        ExecuteAsyncTransaction
    }
}
