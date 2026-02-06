using ServiceBus.Dashboard.Api.SharedModel.Feature.AMQueues.Command;
using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.AMQueues.Command
{
    public class UpdateAMQueueCommand : CreateAMQueueCommand
    {
        public Guid Guid { get; set; }
    }
}
