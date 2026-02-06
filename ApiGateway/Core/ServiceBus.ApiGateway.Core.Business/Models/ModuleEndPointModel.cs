using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ModuleEndPointModel: ICloneable
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public CommunicationType CommunicationType { get; set; }
        public string QueueUsername { get; set; }
        public string QueuePassword { get; set; }
        public DateTime? UpdateAt { get; set; }

        public object Clone()
        {
            return new ModuleEndPointModel
            {
                Id = Id,
                Url = Url,
                CommunicationType = CommunicationType,
                QueuePassword = QueuePassword,
                QueueUsername = QueueUsername,
                UpdateAt = UpdateAt
            };
        }
    }
}
