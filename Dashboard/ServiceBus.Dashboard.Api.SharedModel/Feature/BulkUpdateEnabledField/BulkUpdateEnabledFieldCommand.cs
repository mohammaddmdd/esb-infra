namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BulkUpdateEnabledField;

public class BulkUpdateEnabledFieldCommand<TId>
{
    public bool Enabled { get; set; }
    public IEnumerable<TId> Ids { get; set; }
}