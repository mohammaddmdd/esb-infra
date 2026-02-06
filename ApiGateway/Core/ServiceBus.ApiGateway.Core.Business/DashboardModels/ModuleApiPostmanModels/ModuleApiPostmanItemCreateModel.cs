using System;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels
{
    public class ModuleApiPostmanItemCreateModel
    {
        public long Id { get; set; }

        public int ModuleApiPostmanId { get; set; }

        public ModuleApiPostmanCreateModel ModuleApiPostman { get; set; }

        public string ItemBody { get; set; }

        public string Title { get; set; }

        public int? AcceptVersion { get; set; }

        public string Description { get; set; }

        public int UpdatedBy { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}