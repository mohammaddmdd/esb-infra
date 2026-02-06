using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule
{
    public class ImportBrtFileCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "file")]
        public IFormFile file { get; set; }
        public bool dublicate { get; set; }
    }
}
