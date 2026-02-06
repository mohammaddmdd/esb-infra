using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Auth.Commands
{
    public class LoginCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [MinLength(3)]
        [Display(Name = "UserName")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "Password")]
        [MinLength(3)]
        public string Password { get; set; }
    }
}
