using ServiceBus.ApiGateway.Core.Business.Enums;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.AMQueues.Command
{
    public class CreateAMQueueCommand
    {
        [Required(ErrorMessage = "وارد کردن صف ورودی اجباری است")]
        [StringLength(250, ErrorMessage = "حداقل تعداد کاراکتر 250 میباشد")]
        public string InBondQueueName { get; set; }

        [StringLength(250, ErrorMessage = "حداقل تعداد کاراکتر 250 میباشد")]
        public string OutBondQueueName { get; set; }

        [StringLength(250, ErrorMessage = "حداقل تعداد کاراکتر 250 میباشد")]
        public string CorrellationName { get; set; }

        [Required(ErrorMessage = "وارد کردن آدرس ورودی اجباری است")]
        [StringLength(800, ErrorMessage = "حداقل تعداد کاراکتر 800 میباشد")]
        public string InEndPointAddress { get; set; }

        [StringLength(800, ErrorMessage = "حداقل تعداد کاراکتر 800 میباشد")]
        public string OutEndPointAddress { get; set; }

        [Required(ErrorMessage = "وارد کردن تعداد کانسیومر های صف اجباری است")]
        public int ConcurrentConsumerCount { get; set; } = 1;

        public bool Enabled { get; set; }
        //[Required(ErrorMessage = "وارد کردن کاربر ورودی اجباری است")]
        [StringLength(250, ErrorMessage = "حداقل تعداد کاراکتر 250 میباشد")]
        public string InUserName { get; set; }
        //[Required(ErrorMessage = "وارد کردن رمز ورودی اجباری است")]
        [StringLength(250, ErrorMessage = "حداقل تعداد کاراکتر 250 میباشد")]
        public string InPassword { get; set; }

        [StringLength(250, ErrorMessage = "حداقل تعداد کاراکتر 250 میباشد")]
        public string OutUserName { get; set; }

        [StringLength(250, ErrorMessage = "حداقل تعداد کاراکتر 250 میباشد")]
        public string OutPassword { get; set; }

        [Required(ErrorMessage = "وارد کردن نوع تایید اجباری است")]
        public AckMode AcknowledgementMode { get; set; }
        [Required(ErrorMessage = "وارد کردن استراتژی تایید اجباری است")]
        public AcknowledgementStrategy AcknowledgementStrategy { get; set; }
        [Required(ErrorMessage = "وارد کردن بازه چک ورودی اجباری است")]
        public int MaxIncomingRequestCheckingInterval { get; set; } = 100;
        [Required(ErrorMessage = "وارد کردن حداکثر تعداد درخواست اجباری است")]
        public int MaxIncomingRequestCount { get; set; } = 100;
        [Required(ErrorMessage = "وارد کردن نوع تحویل پیام اجباری است")]
        public MessageDeliveryMode MsgDeliveryMode { get; set; }
        [Required(ErrorMessage = "وارد کردن نوع گروهی اجباری است")]
        public bool IsBatch { get; set; }
        [Required(ErrorMessage = "وارد کردن حداکثر تعداداجباری است")]
        public int MaxCount { get; set; } = 1;
        [Required(ErrorMessage = "وارد کردن حداکثر مدت اجباری است")]
        public int MaxTime { get; set; } = 1;
        public bool EnableDlqConsumer { get; set; }
        public string NodeIds { get; set; }
        public bool EnableCheckingDuplicateMsg { get; set; }
        public int DuplicateMsgCheckingInterval { get; set; }
		[Required(ErrorMessage = "وارد کردن زون اجرا اجباری است")]
		public string ExecutorZone { get; set; }
	}
}