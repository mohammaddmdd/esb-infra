using System;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels
{
    public class ModuleApiPostmanItemUpdateModel
    {
        public int ModuleApiPostmanId { get; set; }

        public string ItemBody { get; set; }

        public string Title { get; set; }

        public int? AcceptVersion { get; set; }

        public string Description { get; set; }

        public int UpdatedBy { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}