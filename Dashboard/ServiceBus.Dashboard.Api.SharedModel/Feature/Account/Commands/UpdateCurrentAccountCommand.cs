using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Commands
{
    public class UpdateCurrentAccountCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(100, ErrorMessage = "MaxLength")]
        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [RegularExpression(@"^(?("")("".+?(?<!\\)""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-zA-Z])@))" +
                    @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-0-9a-zA-Z]*[0-9a-zA-Z]*\.)+[A-Za-z0-9][\-A-Za-z0-9]{0,22}[A-Za-z0-9]))$", ErrorMessage = "InvalidValue")]
        [Display(Name = "Email")]
        public string Email { get; set; }
        public string Mobile { get; set; }
    }
}
