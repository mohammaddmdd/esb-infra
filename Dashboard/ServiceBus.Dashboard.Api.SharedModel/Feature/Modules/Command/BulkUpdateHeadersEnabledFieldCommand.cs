using ServiceBus.ApiGateway.Core.Business.DashboardModels;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command;

public class BulkUpdateHeadersEnabledFieldCommand
{
    public bool Enabled { get; set; }
    public IEnumerable<int> StaticHeadersIds { get; set; }
    public IEnumerable<int> TransformHeadersIds { get; set; }
    public IEnumerable<int> SystemHeadersIds { get; set; }
    public HeaderIdsModel OwnerIds { get; set; }
}