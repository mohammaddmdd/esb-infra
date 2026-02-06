using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System.Linq.Expressions;

namespace ServiceBus.ApiGateway.Business.Service;

public interface IBulkUpdateFieldService
{
    Task<bool> UpdateAsync<TEntity, TId, TUpdateField>(
                                    BaseContext dbContext,
                                    IEnumerable<TId> ids,
                                    TUpdateField newValue,
                                    Expression<Func<TEntity, TId>> IdSelector,
                                    Expression<Func<TEntity, TUpdateField>> updateFieldSelector,
                                    bool saveChanges = true,
                                    bool persistHistory = true,
                                    CancellationToken cancellationToken = default
                                                            )
                                    where TEntity : class;
}