using ServiceBus.Dashboard.Api.SharedModel.CustomValidations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApiPrices.Commands
{
    public class CreateSubscriptionApiPriceCommand
    {
        [MinValue(1,ErrorMessage = "InvalidValue")]
        public int SubscriptionApiId { get; set; }
        public DateTime FromDate { get; set; }
        public int Price { get; set; }
    }
}
