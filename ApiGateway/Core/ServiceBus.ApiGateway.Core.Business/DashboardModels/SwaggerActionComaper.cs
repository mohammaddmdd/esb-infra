using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class SwaggerActionComaper
    {
        public int ModuleApiId { get; set; }
        public string OperationId { get; set; }
        public string ApiUrl { get; set; }

        public ImportActionState State
        {
            get
            {
                if (NewAction == null)
                {
                    return ImportActionState.Deactivated;
                }
                if (OldAction == null)
                {
                    return ImportActionState.Added;
                }
                if (NewAction.Name != OldAction.Name || NewAction.Path != OldAction.Path || NewAction.Method != OldAction.Method)
                {
                    return ImportActionState.Changed;
                }
                else
                {
                    return ImportActionState.Unchanged;
                }
            }
        }

        public string StateString
        {
            get
            {
                switch (State)
                {
                    case ImportActionState.Deactivated:
                        return "غیرفعال شده";
                    case ImportActionState.Added:
                        return "افزوده شده";
                    case ImportActionState.Changed:
                        return "تغییر یافته";
                    case ImportActionState.Unchanged:
                        return "بدون تغییر";
                    default:
                        return "نامشخص";
                }
            }
        }

        public ModuleApiImportModel OldAction { get; set; }
        public ModuleApiImportModel NewAction { get; set; }
    }
}
