using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models
{
    public class ModuleApiCompareDTO
    {
        public int ModuleApiId { get; set; }
        public string OperationId { get; set; }
        public string ApiUrl { get; set; }
        public string SoapTargetNamespace { get; set; }
        public ModuleApiImportModel OldApi { get; set; }
        public ModuleApiImportModel NewApi { get; set; }
        public ImportActionState State { get; set; }
        public bool SoapItemsChanged { get; set; }
    }
}