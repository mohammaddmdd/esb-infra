using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class EventBusTopicModuleApiCreateModel
    {
        public Guid EventBusTopicId { get; set; }
        public int ModuleApiId { get; set; }
        public Guid WrapperMediatorId { get; set; }

        public bool IsActive { get; set; }
        public int AcknowledgementStrategy { get; set; }
        public int ProcessStrategy { get; set; }
        public int MaxConcurrentRequest { get; set; }
        public bool IsBatch { get; set; }
        public int MaxBatchTime { get; set; }
        public int MaxBatchCount { get; set; }
        public string GroupId { get; set; }


    }
}
