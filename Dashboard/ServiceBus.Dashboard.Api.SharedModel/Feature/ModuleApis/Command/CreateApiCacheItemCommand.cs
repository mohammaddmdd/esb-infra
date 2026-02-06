using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Command
{
    public class CreateApiCacheItemCommand
    {
        [StringLength(500, ErrorMessage = "حداکثر طول")]
        [Required(ErrorMessage ="پر کردن این فیلد اجباری است")]
        public string InputSelectorString { get; set; }
    }
}