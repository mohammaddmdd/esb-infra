using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class BrtPropTypeMapModel
    {
        public Guid Id { get; set; }
        public Guid BrtId { get; set; }
        public Guid PropTypeId { get; set; }
    }
}
