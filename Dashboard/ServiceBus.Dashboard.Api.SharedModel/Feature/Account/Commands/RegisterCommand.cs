using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Commands
{
    public class RegisterCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(100, ErrorMessage = "MaxLength")]
        [Display(Name = "UserName")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(20,MinimumLength =6,ErrorMessage = "StringLength")]
        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool Enable { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsAccessToConfigOperation { get; set; }
    }
}
