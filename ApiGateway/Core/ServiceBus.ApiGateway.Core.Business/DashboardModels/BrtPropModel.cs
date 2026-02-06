using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class BrtPropModel
    {
        public Guid Id { get; set; }
        public Guid BrtId { get; set; }
        public Guid PropTypeId { get; set; }
        public string PropName { get; set; }
        public string PropTitle { get; set; }
    }
}
