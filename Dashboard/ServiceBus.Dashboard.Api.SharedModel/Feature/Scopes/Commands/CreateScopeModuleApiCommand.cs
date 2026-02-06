using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Scopes.Commands
{
    public class CreateScopeModuleApiCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "ScopeId")]
        public int ScopeId { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "ModuleApiId")]
        public int ModuleApiId { get; set; }

    }
}