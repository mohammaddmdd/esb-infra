using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class WsdlActionComaper
    {
        public int ModuleApiId { get; set; }
        public string OperationId { get; set; }
        public string ApiUrl { get; set; }

        public string SoapTargetNamespace { get; set; }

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
                if (NewAction.Name != OldAction.Name || NewAction.Path != OldAction.Path || NewAction.Method != OldAction.Method || NewAction.SoapAction != OldAction.SoapAction || SoapItemsChanged)
                {
                    return ImportActionState.Changed;
                }
                else
                {
                    return ImportActionState.Unchanged;
                }
            }
        }


        public bool SoapItemsChanged
        {
            get
            {
                if (NewAction == null || OldAction == null)
                {
                    return false;
                }

                if (NewAction.SoapElementReplaces?.Count != OldAction.SoapElementReplaces?.Count)
                {
                    return true;
                }

                var newElements = NewAction.SoapElementReplaces.OrderBy(a => a.ItemRoute).ToList();
                var oldElements = OldAction.SoapElementReplaces.OrderBy(a => a.ItemRoute).ToList();


                for (int i = 0; i < newElements.Count; i++)
                {
                    if (newElements[i].ItemRoute != oldElements[i].ItemRoute || newElements[i].ReplaceName != oldElements[i].ReplaceName)
                    {
                        return true;
                    }
                }

                return false;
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
