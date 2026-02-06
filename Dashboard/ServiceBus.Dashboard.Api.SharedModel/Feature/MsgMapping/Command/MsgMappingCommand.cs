using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.MsgMapping.Command
{
    public class MsgMappingCommand
    {
        [Display(Name = "SourceName")]
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(50, ErrorMessage = "MaxLength")]
        public string SourceName { get; set; }

        [Display(Name = "SourceRsCode")]
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(50, ErrorMessage = "MaxLength")]
        public string SourceRsCode { get; set; }

        [Display(Name = "IPGRsCode")]
        [Required(ErrorMessage = "ValueIsRequied")]
        public int IPGRsCode { get; set; }
        
    }
}
