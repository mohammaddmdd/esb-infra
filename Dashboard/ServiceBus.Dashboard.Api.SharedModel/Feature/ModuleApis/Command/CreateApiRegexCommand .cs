using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Command
{
    public class CreateApiRegexCommand
    {

        [Display(Name = "RegexRollId")]
        public Guid RegexRollId { get; set; }
        public int ApiId { get; set; }

        [EnumDataType(typeof(ModuleApiLogPort), ErrorMessage = "LogPortTypeIsNotValid")]
        public ModuleApiLogPort ModuleApiLogPort { get; set; }

        [StringLength(500, ErrorMessage = "MaxLength")]
        [Display(Name = "RegexInput")]
        public string RegexInput { get; set; }


        [StringLength(200, ErrorMessage = "MaxLength")]
        [Display(Name = "ReplacePattern")]
        public string ReplacePattern { get; set; }
        public bool IsActive { get; set; }

    }
}
