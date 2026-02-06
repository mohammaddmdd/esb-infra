using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels
{
    public class ModuleApiPostmanCreateModel
    {
        public long Id { get; set; }

        public int ModuleId { get; set; }

        public int ModuleApiId { get; set; }

        public string Title { get; set; }

        public List<ModuleApiPostmanItemCreateModel> Items { get; set; }
    }
}