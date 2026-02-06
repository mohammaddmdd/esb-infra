using Spring.Validation;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.UI.Shared.Partials.Features.Deployment.VersionManagement.Models
{
    public class SelectedBranches
    {
        public string Source { get; set; }
        [Required(ErrorMessage = "وارد کردن برنچ مقصد اجباری است")]
        public string Dest { get; set; }

        public bool HasSource { get; set; } = false;
        public List<KeyValuePair<string, string>> BranchList = new();

    }

}
