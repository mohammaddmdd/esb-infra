using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.UI.Shared.Partials.Features.Deployment.VersionManagement.Models
{
    public class RequiredInput
    {
        [Required(ErrorMessage = "وارد کردن فیلد اجباری است")]
        public string Text { get; set; }
    }
}
