using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class AMQueueNode
    {
        public AMQueueNode()
        {
        }
        public Guid AMQueueId { get; set; }
        public int NodeId { get; set; }

        public AMQueue AMQueue { get; set; }
        public Node Node { get; set; }
    }
}