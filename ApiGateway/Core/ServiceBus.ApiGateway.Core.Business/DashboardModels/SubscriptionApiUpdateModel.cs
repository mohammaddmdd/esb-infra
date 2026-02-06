using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class SubscriptionApiUpdateModel
    {
        public int SubscriptionApiId { get; set; }
        public int? Port { get; set; }
        public bool IsResponseSignMandatory { get; set; }
        public bool IsRequestEncryptionMandatory { get; set; }
        public bool IsResponseEncryptionMandatory { get; set; }
        public bool IsActive { get; set; }
    }
}