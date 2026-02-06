using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Commands
{
    public class ResetPasswordCommand
    {
        [Required(ErrorMessage = "رمز فعلی")]
        public string oldPass { get; set; }
        [Required(ErrorMessage = "رمز جدید")]
        [StringLength(20, MinimumLength = 6, ErrorMessage = "حداقل طول")]
        [DataType(DataType.Password)]
        public string newPass { get; set; }
        [Required(ErrorMessage = "تکرار رمز جدید")]
        [Compare(nameof(newPass), ErrorMessage = "عدم تطابق رمز و تکرار")]
        [DataType(DataType.Password)]
        public string confirmPass { get; set; }
    }
}
