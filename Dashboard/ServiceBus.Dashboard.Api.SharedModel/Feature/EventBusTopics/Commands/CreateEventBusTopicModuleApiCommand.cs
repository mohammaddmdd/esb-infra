using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.EventBusTopics.Commands
{
    public class CreateEventBusTopicModuleApiCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "EventBusTopicId")]
        public Guid EventBusTopicId { get; set; }

        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "ModuleApiId")]
        public int ModuleApiId { get; set; }

		public Guid WrapperMediatorId { get; set; }

        public bool IsActive { get; set; }
        [Required(ErrorMessage = "استراتژی تایید را وارد نمایید")]
        public AcknowledgementStrategy AcknowledgementStrategy { get; set; }

        [Required(ErrorMessage = "استراتژی پردازش را وارد نمایید")]
        public ProcessStrategy ProcessStrategy { get; set; }

		[Required(ErrorMessage = "حداکثر تعداد همزمان را وارد نمایید")]
		public int MaxConcurrentRequest { get; set; }
        public bool IsBatch { get; set; }
        public int MaxBatchTime { get; set; }
        public int MaxBatchCount { get; set; }
        [Required(ErrorMessage = "groupId را وارد نمایید")]
        public string GroupId { get; set; }

    }
}