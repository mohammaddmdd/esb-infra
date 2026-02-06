using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
{
    public class ConfirmActionCompareCommand
    {
        //ToDo:باید جابجا شود
        public string SoapTargetNamespace { get; set; }
        public int ModuleApiId { get; set; }
        public string OperationId { get; set; }
        public ModuleApiImportModel NewApi { get; set; }
        public ImportActionState State { get; set; }
        public bool SoapItemsChanged { get; set; }
    }
}
