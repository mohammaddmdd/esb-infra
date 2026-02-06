using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class StaticHeaderUpdateModel
    {
        public int Id { get; set; }
        public string OutgoingName { get; set; }
        public string Value { get; set; }
        public EntityStatus EntityStatus { get; set; }
        public bool IsActive { get; set; }
    }

    public class TransformHeaderUpdateModel
    {
        public int Id { get; set; }
        public string OutgoingName { get; set; }
        public string IncomingName { get; set; }
        public EntityStatus EntityStatus { get; set; }
        public HeaderType HeaderType { get; set; }
        public bool IsActive { get; set; }
    }

    public class SystemHeaderUpdateModel
    {
        public int Id { get; set; }
        public string OutgoingName { get; set; }
        public SystemHeaderType SystemHeaderType { get; set; }
        public EntityStatus EntityStatus { get; set; }
        public bool IsActive { get; set; }
    }

    public class HeaderIdsModel
    {
        public int ModuleId { get; set; }
        public int ModuleApiId { get; set; }
        public Guid ModuleApiStepId { get; set; }
    }
}