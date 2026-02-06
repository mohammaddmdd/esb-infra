using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    [Serializable]
    public record HeaderModel
    {
        public string OutgoingName { get; set; }
        public int? ModuleId { get; set; }
        public int? ModuleApiId { get; set; }
        public Guid? ModuleApiStepId { get; set; }
    }
}