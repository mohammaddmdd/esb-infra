using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.EventBusTopics.Commands
{
    public class UpdateEventBusTopicModuleApiCommand : CreateEventBusTopicModuleApiCommand
	{

        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "Id")]
        public Guid Id { get; set; }

        //public bool IsActive { get; set; }

        //[Required(ErrorMessage = "ValueIsRequied")]
        //public AcknowledgementStrategy AcknowledgementStrategy { get; set; }

        //[Required(ErrorMessage = "ValueIsRequied")]
        //public ProcessStrategy ProcessStrategy { get; set; }
        //public int MaxConcurrentRequest { get; set; }
        //public bool IsBatch { get; set; }
        //public int MaxBatchTime { get; set; }
        //public int MaxBatchCount { get; set; }
        //[Required(ErrorMessage = "ValueIsRequied")]
        //public string GroupId { get; set; }


    }
}