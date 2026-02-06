using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.Dashboard.UI.Shared.Partials.Features.Module.Api.Step;

public class StepDto
{
    public List<Guid> SelectedSteps { get; set; }
    public int ModuleApiId { get; set; }
    public int ModuleId { get; set; }
    public string OperationId { get; set; }
    public string ApiUrl { get; set; }
}
