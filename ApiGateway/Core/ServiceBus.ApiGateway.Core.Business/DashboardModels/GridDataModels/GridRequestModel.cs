namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;

public record GridRequestModel
{
	public uint Page { get; set; }
	public uint PageSize { get; set; }
    public GridRequestSortModel SortModel { get; set; }
    public List<GridRequestFilterModel> Filters { get; set; } = new();
}