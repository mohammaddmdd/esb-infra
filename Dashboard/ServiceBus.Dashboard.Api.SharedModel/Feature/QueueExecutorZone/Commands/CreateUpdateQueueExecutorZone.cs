using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.QueueExecutorZone.Commands
{
    public class CreateQueueExecutorZone
    {
        [Required(ErrorMessage ="وارد کردن نام صف اجباری است")]
        [MinLength(1,ErrorMessage ="حداقل تعداد کاراکتر 1 میباشد")]
        public string QueueName { get; set; }
    }

    public class UpdateQueueExecutorZone
    {
        public int Id { get; set; }
        public string QueueName { get; set; }
    }
}
