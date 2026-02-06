using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class BrtMediatorModel
    {
        public Guid Id { get; set; }
        public Guid BrtId { get; set; }
        public Guid MediatorId { get; set; }
        public int Step { get; set; }
    }
}
