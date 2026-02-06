using ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IHistoryService
    {
        Task<GridPageResult<HistoryModel>> GetHistoryListAsync(GridRequestModel request, CancellationToken cancellationToken = default);
    }
}