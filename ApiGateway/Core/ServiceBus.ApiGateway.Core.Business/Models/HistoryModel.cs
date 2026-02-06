namespace ServiceBus.ApiGateway.Core.Business.Models;
public record HistoryModel
{
	public Guid Id { get; set; }
	public string EntityType { get; set; }
	public string EntityId { get; set; }
	public int? UserId { get; set; }
	//public string UserName { get; set; }
	public string AuditDetail { get; set; }
	//public string UserNameDisplayName { get; set; }
	public string Action { get; set; }
	public string OldData { get; set; }
	public string NewData { get; set; }
	public DateTime? Date { get; set; }
	public string DatePersian { get; set; }
}