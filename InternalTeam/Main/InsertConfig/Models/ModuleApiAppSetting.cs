using System.ComponentModel.DataAnnotations;

namespace InsertConfig.Models
{
    public class ModuleApiAppSetting
    {
        public ModuleApiAppSetting()
        {
        }

        [Key]
        public Guid AppSettingId { get; set; } 
        public int ModuleApiId { get; set; }
    }
}
