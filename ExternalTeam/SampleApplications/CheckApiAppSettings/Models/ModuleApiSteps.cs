using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CheckApiAppSettings.Models
{
    public class ModuleApiStep
    {
        public Guid Id { get; set; }
        public string NameSpace { get; set; }
        [Column("ModuleApi_Id")]
        public int ModuleApiId { get; set; }
    }
    public class ModuleApiAppSetting
    {
        public ModuleApiAppSetting()
        {
        }

        [Key]
        public Guid AppSettingId { get; set; }
        public int ModuleApiId { get; set; }


    }
    public class ModuleApi
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public string ApiName { get; set; }
    }
}
