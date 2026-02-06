namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;
public record GridPageResult<TDto>
{
    public int TotalCount { get; set; }
    public IList<TDto> Items { get; set; }
}