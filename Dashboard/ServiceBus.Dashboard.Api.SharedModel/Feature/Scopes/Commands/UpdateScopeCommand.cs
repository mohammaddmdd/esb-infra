using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Scopes.Commands
{
    public class UpdateScopeCommand
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(100, ErrorMessage = "MaxLength")]
        [Display(Name = "Name")]
        public string Name { get; set; }
        [StringLength(200, ErrorMessage = "MaxLength")]
        [Display(Name = "Description")]
        public string Description { get; set; }
    }
}