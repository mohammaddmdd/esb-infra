using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ExecutorZone
    {
        [Key]
        public int Id { get; set; }
        public string QueueName { get; set; }
        public bool IsProxyZone { get; set; }

        //public static implicit operator QueueExecutorZone(ExecutorZone executorZone) => new QueueExecutorZone { Id = executorZone.Id, QueueName = executorZone.QueueName, IsProxyZone = executorZone.IsProxyZone };
    }
}

