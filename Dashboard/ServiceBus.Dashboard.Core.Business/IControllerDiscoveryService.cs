using ServiceBus.Dashboard.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business
{
    public interface IControllerDiscoveryService
    {
        IEnumerable<ControllerInfo> GetControllers();
        IEnumerable<ActionInfo> GetActions(List<string> controllersId);
    }
}
