using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Entities
{
    public class RoleAccess
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public IEnumerable<ControllerInfo> Controllers { get; set; }
        public IEnumerable<ActionInfo> Actions { get; set; }
        public IEnumerable<string> RoleAccessList { get; set; }
    }
}
