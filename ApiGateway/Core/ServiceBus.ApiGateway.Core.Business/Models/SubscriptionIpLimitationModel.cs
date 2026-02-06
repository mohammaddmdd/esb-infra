using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record SubscriptionIpLimitationModel
    {
        public string FromIpAddress { get; set; }
        public string ToIpAddress { get; set; }

        public static SubscriptionIpLimitationModel Set(SubscriptionIpLimitation model)
        {
            if (model == null)
                return null;
            return new SubscriptionIpLimitationModel
            {
                FromIpAddress = model.FromIpAddress,
                ToIpAddress = model.ToIpAddress
            };
        }
    }
}
