using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Entities
{
    public class ActionInfo
    {
        public string Id;
        public string DisplayName { get; set; }
        public string ControllerId { get; set; }
    }
}
