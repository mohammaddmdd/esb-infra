namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;

public class GridRequestSortModel
{
	public string Field { get; set; }
	public GridSortDirection Direction { get; set; }

	/// <summary>
	/// By default is true.
	/// Definite sorting will perform a subsequent sort using ThenBy(x => x.Id) method by the unique field i.e Id to make the
	/// result ordering the consistent, otherwise everytime when the sort is applired the ordering of the result could be different
	/// in case there are multiple records with the same value based on original sort field.
	/// </summary>
	public bool IsDefinite { get; set; } = true;
}