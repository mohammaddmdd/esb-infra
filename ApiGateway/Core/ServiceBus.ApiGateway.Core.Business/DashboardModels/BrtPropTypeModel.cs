using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class BrtPropTypeModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
    }
}
