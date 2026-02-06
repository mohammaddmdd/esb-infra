using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public enum EntityStatus
    {
        Unchanged = 1,
        Modified = 2,
        Added = 3,
        Deleted = 4
    }
}