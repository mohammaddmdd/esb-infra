using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.EventBusTopics.Commands
{
    public class UpdateEventBusTopicCommand
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "نام را وارد نمایید")]
        public string Name { get; set; }
        [Required(ErrorMessage = "آدرس را وارد نمایید")]
        public string Address { get; set; }
        [Required(ErrorMessage = "نام کاربری را وارد نمایید")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "رمز عبور را وارد نمایید")]
        public string Password { get; set; }

    }
}