using System.ComponentModel.DataAnnotations;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Customers.Commands;
namespace ServiceBus.Dashboard.UI.Shared.Partials.Features.Deployment.VersionManagement.Models
{
    public class SelectedList
    {
        public List<TextCommand> DeploymentList = new();
        public IEnumerable<TextCommand> SelectedMediators = Enumerable.Empty<TextCommand>();
    }
}
