using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Postman.Command
{
    public class CreateModuleApiPostmanItemCommand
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
