using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.Dashboard.Feature.EventBusTopics.Models
{
	public class EventBusTopicModuleApiDTO
	{
		public Guid Id { get; set; }
		public bool IsActive { get; set; }
		public string ModuleName { get; set; }
		public string ApiName { get; set; }
		public int ApiId { get; set; }
		public string OperationId { get; set; }
		public string MediatorName { get; set; }
		public string MediatorNameSpace { get; set; }
		public Guid MediatorId { get; set; }
		public AcknowledgementStrategy AcknowledgementStrategy { get; set; }
		public ProcessStrategy ProcessStrategy { get; set; }
		public int MaxConcurrentRequest { get; set; }
		public bool IsBatch { get; set; }
		public int MaxBatchTime { get; set; }
		public int MaxBatchCount { get; set; }
		public string GroupId { get; set; }


	}
}