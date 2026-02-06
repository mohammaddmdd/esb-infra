using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
{
    public class ImportFileCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "file")]
        public IFormFile file { get; set; }
        public string apiModules { get; set; }
        public bool isClone { get; set; } = false;
    }

    public class ImportTextCommand
    {
        public string? fileContent { get; set; }
        public string? apiModules { get; set; }
        public bool isClone { get; set; } = false;
    }

    public class ImportFileCommandLogin : CommandLogin
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "file")]
        public IFormFile file { get; set; }
        public string apiModules { get; set; }
        public bool isClone { get; set; } = false;
    }

    public class CommandLogin
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        public string Password { get; set; }
    }


}