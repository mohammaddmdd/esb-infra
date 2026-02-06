namespace ServiceBus.ApiGateway.Business.DashboardException;

public interface IBulkUpdateEnabledFieldExceptionFactory
{
	Exception RequestIdsEmptyError(Exception innerException = null);
	Exception BulkUpdateError<TId>(IEnumerable<TId> ids, Exception innerException = null);
}