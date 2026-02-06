using ServiceBus.ApiGateway.Core.Business.Entities;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Postman.Command
{
    public class CreateModuleApiPostmanCommand
    {
        public int ModuleId { get; set; }

        public int ModuleApiId { get; set; }

        public string Title { get; set; }

        public List<CreateModuleApiPostmanItemCommand> Items { get; set; }
    }
}
