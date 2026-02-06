namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;

public record GridRequestFilterModel
{
	public string Field { get; set; }
	public GridFilterOperator Operator { get; set; }
	public string Value { get; set; }
}