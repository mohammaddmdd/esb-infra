using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Commands
{
    public class UpdateAccountCommand
    {
        [Required(ErrorMessage = "اجباری")]
        [StringLength(100, ErrorMessage = "طول")]
        public string UserName { get; set; }

        [RegularExpression(@"^(?("")("".+?(?<!\\)""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-zA-Z])@))" +
                    @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-0-9a-zA-Z]*[0-9a-zA-Z]*\.)+[A-Za-z0-9][\-A-Za-z0-9]{0,22}[A-Za-z0-9]))$", ErrorMessage = "فرمت ایمیل صحیح نیست")]
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Password { get; set; }
        public List<int> Roles { get; set; }
        public bool Enable { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsAccessToConfigOperation { get; set; }
    }
}
