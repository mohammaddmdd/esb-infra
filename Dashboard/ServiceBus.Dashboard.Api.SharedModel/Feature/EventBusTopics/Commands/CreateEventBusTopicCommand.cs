using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.EventBusTopics.Commands
{
    public class CreateEventBusTopicCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "Address")]
        public string Address { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        public string Password { get; set; }

    }
}