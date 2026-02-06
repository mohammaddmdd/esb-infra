using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum MediatorType
    {
        [Description("سرویس")]
        Service = 0,
        [Description("قوانین")]
        BusinessRule = 1
    }
}
