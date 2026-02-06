using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Commands
{
    public class ChangeRoleCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "UserId")]
        public string UserId{ get; set; }

        [Display(Name = "Role")]
        public List<string> Roles { get; set; }
    }
}
