using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Throttle;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Throttle
{
    public class SubscriptionThrottleService : ThrottleService<SubscriptionApiModel>, ISubscriptionThrottleService
    {
        public SubscriptionThrottleService(IThrottleHandler throttleHandler, ILogger<SubscriptionThrottleService> logger)
            : base(throttleHandler, logger)
        {

        }

        protected override List<SubscriptionApiRuleModel> IncludedRules(SubscriptionApiModel entity)
        {
            return entity.SubscriptionApiRules.ToList();
        }

        protected override int GetId(SubscriptionApiModel entity)
        {
            return entity.Id;
        }
    }
}