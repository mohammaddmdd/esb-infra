using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model
{
    public class SubscriptionIpLimitationAddDTO
    {
        [RegularExpression(@"((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)", ErrorMessage = "InvalidValue")]
        [Display(Name = "FromIpAddress")]
        public string FromIpAddress { get; set; }

        [RegularExpression(@"((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)", ErrorMessage = "InvalidValue")]
        [Display(Name = "ToIpAddress")]

        public string ToIpAddress { get; set; }
    }
}