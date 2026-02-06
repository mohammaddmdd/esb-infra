using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Entities
{
    public class ControllerInfo
    {
        public string Id { get; set; }

        public string DisplayName { get; set; }

        public IEnumerable<ActionInfo> Actions { get; set; }
    }
}
