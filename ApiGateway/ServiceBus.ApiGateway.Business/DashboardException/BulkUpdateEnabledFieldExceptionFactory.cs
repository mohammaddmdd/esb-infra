
namespace ServiceBus.ApiGateway.Business.DashboardException;

public class BulkUpdateEnabledFieldExceptionFactory : IBulkUpdateEnabledFieldExceptionFactory
{
	public Exception BulkUpdateError<TId>(IEnumerable<TId> ids, Exception innerException = null)
	{
		return new Exception($"There was a problem while bulk-updating the items. the ids:{string.Join(',', ids)}");
	}

	public Exception RequestIdsEmptyError(Exception innerException = null)
	{
		return new Exception("The requested ids to bulk update is empty.", innerException);
	}
}