using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Feature.Scopes.Models
{
    public class ScopeModuleApiDTO
    {
        public int Id { get; set; }
        public int ScopeId { get; set; }
        public int ModuleApiId { get; set; }
        public string ScopeName { get; set; }
        public string ModuleName { get; set; }
        public string ApiName { get; set; }
        public string OperationId { get; set; }

    }
}