using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ModuleApiCacheItemUpdateModel
    {
        public Guid Id { get; set; }
        public string InputSelectorString { get; set; }

    }
}