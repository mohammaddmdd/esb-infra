
using ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
	public interface IGridRequestQueryMaker
    {
        IQueryable<TEntity> ApplySingleFilter<TEntity>(IQueryable<TEntity> currentQuery, GridRequestFilterModel filter);
        IQueryable<TEntity> ApplyAllFilters<TEntity>(IQueryable<TEntity> currentQuery, List<GridRequestFilterModel> Filters);
        IQueryable<TEntity> ApplySort<TEntity>(IQueryable<TEntity> currentQuery, GridRequestSortModel sortModel);
        IQueryable<TEntity> ApplyPagination<TEntity>(IQueryable<TEntity> currentQuery, uint page, uint pageSize);
        IQueryable<TEntity> ApplyAll<TEntity>(IQueryable<TEntity> currentQuery, GridRequestModel request);
    }
}