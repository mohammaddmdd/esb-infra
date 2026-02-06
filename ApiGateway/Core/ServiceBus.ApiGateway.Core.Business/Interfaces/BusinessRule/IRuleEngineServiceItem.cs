using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule
{
    public interface IRuleEngineServiceItem: IRuleEngineItem
    {
        string PropName { get; set; }
        string PropTypeName { get; set; }
    }
}
