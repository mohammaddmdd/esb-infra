using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApiPrices.Model
{
    public class SubscriptionApiPriceDTO
    {
        public int Id { get; set; }
        public DateTime FromDate { get; set; }
        public int Price { get; set; }
    }
}
