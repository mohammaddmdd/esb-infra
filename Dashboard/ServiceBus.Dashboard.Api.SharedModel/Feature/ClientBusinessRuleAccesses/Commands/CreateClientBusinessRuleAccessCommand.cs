using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ClientBusinessRuleAccesses.Commands
{
    public class CreateClientBusinessRuleAccessCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        public int ParentId { get; set; }

        [Required(ErrorMessage = "ValueIsRequied")]
        public int ChildId { get; set; }

        [Required(ErrorMessage = "ValueIsRequied")]
        public bool CanCreate { get; set; } = false;

        [Required(ErrorMessage = "ValueIsRequied")]
        public bool CanRead { get; set; } = false;

        [Required(ErrorMessage = "ValueIsRequied")]
        public bool CanUpdate { get; set; } = false;

        [Required(ErrorMessage = "ValueIsRequied")]
        public bool CanUpdateMetaData { get; set; } = false;
        [Required(ErrorMessage = "ValueIsRequied")]
        public bool CanDelete { get; set; } = false;


    }
}
