using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.UI.Shared.Partials.Features.Deployment.VersionManagement.Models
{
    public class BuildOption
    {
        public int CpuCount { get; set; } = 2;
        public bool IsExcluded { get; set; } = true;
        public bool IsRestore { get; set; } = true;
        public bool IsBuild { get; set; }
        public bool IsVersion { get; set; }
        public bool IsSetting { get; set; }

    }


}
