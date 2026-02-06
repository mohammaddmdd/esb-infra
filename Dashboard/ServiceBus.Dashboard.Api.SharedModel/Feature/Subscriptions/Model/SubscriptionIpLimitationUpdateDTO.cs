using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model
{
    public class SubscriptionIpLimitationUpdateDTO
    {
        public int SubscriptionIpLimitationId { get; set; }

        [RegularExpression(@"((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)", ErrorMessage = "InvalidValue")]
        public string FromIpAddress { get; set; }

        [RegularExpression(@"((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)", ErrorMessage = "InvalidValue")]
        public string ToIpAddress { get; set; }
    }
}