using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Command
{
    public class UpdateSoapModuleApiReplaceItemCommand
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(400, ErrorMessage = "MaxLength")]
        [Display(Name = "ItemRoute")]
        public string ItemRoute { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(50, ErrorMessage = "MaxLength")]
        [Display(Name = "ReplaceName")]
        public string ReplaceName { get; set; }

        public EntityStatus EntityStatus { get; set; }
    }
}
