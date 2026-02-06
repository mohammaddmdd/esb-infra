using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ConfirmActionCompare
    {
        public string SoapTargetNamespace { get; set; }
        public int ModuleApiId { get; set; }
        public string OperationId { get; set; }
        public ModuleApiImportModel NewAction { get; set; }
        public ImportActionState State { get; set; }
        public bool SoapItemsChanged { get; set; }
    }
}
