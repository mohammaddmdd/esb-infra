using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System.Linq.Expressions;
using System.Reflection;

namespace ServiceBus.ApiGateway.Business.Service;

public class BulkUpdateFieldService : IBulkUpdateFieldService
{
    private readonly IBulkUpdateEnabledFieldExceptionFactory _bulkUpdateEnabledFieldExceptionFactory;

    public BulkUpdateFieldService(IBulkUpdateEnabledFieldExceptionFactory bulkUpdateEnabledFieldExceptionFactory)
    {
        _bulkUpdateEnabledFieldExceptionFactory = bulkUpdateEnabledFieldExceptionFactory;
    }

    public async Task<bool> UpdateAsync<TEntity, TId, TUpdateField>(
									BaseContext dbContext,
                                    IEnumerable<TId> ids,
                                    TUpdateField newValue,
                                    Expression<Func<TEntity, TId>> keySelector,
                                    Expression<Func<TEntity, TUpdateField>> updateFieldSelector,
                                    bool saveChanges = true,
                                    bool persistHistory = true,
                                    CancellationToken cancellationToken = default)
                                    where TEntity : class
    {
        if (dbContext == null)
            throw new ArgumentNullException(nameof(dbContext));

        if (ids == null || !ids.Any())
            _bulkUpdateEnabledFieldExceptionFactory.RequestIdsEmptyError();

        try
        {
            // Get the property to be updated
            var fieldProperty = (updateFieldSelector.Body as MemberExpression)?.Member as PropertyInfo;
            if (fieldProperty == null)
                throw new ArgumentException("The field selector must point to a property.", nameof(updateFieldSelector));

            var itemsToBeUpdated = await dbContext
                .Set<TEntity>()
                .Where(BuildContainsExpression(keySelector, ids))
                .ToListAsync(cancellationToken);

            if (!itemsToBeUpdated.Any())
                return false;

            // Update the field value
            foreach (var item in itemsToBeUpdated)
                fieldProperty.SetValue(item, newValue);

            if (saveChanges)
                await dbContext.SaveChangesAsync(persistHistory);
        }
        catch (Exception ex)
        {
            throw _bulkUpdateEnabledFieldExceptionFactory.BulkUpdateError(ids, ex);
        }

        return true;
    }

    private static Expression<Func<TEntity, bool>> BuildContainsExpression<TEntity, TId>(
        Expression<Func<TEntity, TId>> IdSelector,
        IEnumerable<TId> ids)
    {
        var parameter = IdSelector.Parameters[0];
        var body = Expression.Call(
            Expression.Constant(ids),
            nameof(Enumerable.Contains),
            null,
            IdSelector.Body);

        return Expression.Lambda<Func<TEntity, bool>>(body, parameter);
    }
}