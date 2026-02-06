using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Postman.Command
{
    public class UpdateModuleApiPostmanItemCommand : CreateModuleApiPostmanItemCommand
    {
        public long Id { get; set; }
    }
}
