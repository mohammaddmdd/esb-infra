using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class SubscriptionEndPointModel
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
        public int ModuleEndPointId { get; set; }
    }
}
